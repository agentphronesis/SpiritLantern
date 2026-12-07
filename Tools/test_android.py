#!/usr/bin/env python3
"""Pipeline de test Spirit Lantern sur téléphone Android.
Usage: python3 test_android.py [install|test|screenshot|input]
"""
import subprocess, sys, os, time, shutil

PACKAGE = "com.spiritlantern.game"
APK = "/home/phronesis/spirit-build-android/SpiritLantern.apk"
SHOT_DIR = "/tmp/spirit_test"
os.makedirs(SHOT_DIR, exist_ok=True)

def run(cmd, timeout=30):
    r = subprocess.run(cmd, capture_output=True, text=True, timeout=timeout)
    return r.returncode, r.stdout.strip(), r.stderr.strip()

def install():
    print("📦 Installation APK...")
    # Désinstalle l'ancienne version si présente
    code, out, _ = run(["adb", "shell", "pm", "list", "packages", PACKAGE])
    if PACKAGE in out:
        print("  Désinstallation ancienne version...")
        run(["adb", "uninstall", PACKAGE])
    
    code, out, err = run(["adb", "install", "-r", APK], timeout=120)
    if code == 0:
        print(f"  ✅ Installé : {out}")
    else:
        print(f"  ❌ Échec : {err}")
    return code == 0

def launch():
    print("🚀 Lancement...")
    run(["adb", "shell", "am", "force-stop", PACKAGE])
    time.sleep(0.5)
    code, out, err = run([
        "adb", "shell", "am", "start",
        "-n", f"{PACKAGE}/com.unity3d.player.UnityPlayerActivity",
        "-a", "android.intent.action.MAIN",
        "-c", "android.intent.category.LAUNCHER"
    ])
    if code == 0:
        print("  ✅ Lancé")
    else:
        print(f"  ⚠️  {err}")
    return code == 0

def screenshot(name="shot"):
    path = f"{SHOT_DIR}/{name}_{int(time.time())}.png"
    run(["adb", "shell", "screencap", "-p", "/sdcard/_test_shot.png"])
    code, _, err = run(["adb", "pull", "/sdcard/_test_shot.png", path])
    if code == 0:
        # Copie immédiatement (écrasement buffer)
        final = f"{SHOT_DIR}/{name}.png"
        shutil.copy(path, final)
        print(f"  📸 {final}")
        return final
    return None

def tap(x, y):
    run(["adb", "shell", "input", "tap", str(x), str(y)])

def swipe(x1, y1, x2, y2, duration_ms=200):
    run(["adb", "shell", "input", "swipe", str(x1), str(y1), str(x2), str(y2), str(duration_ms)])

def back():
    run(["adb", "shell", "input", "keyevent", "4"])

def home():
    run(["adb", "shell", "input", "keyevent", "3"])

def is_running():
    code, out, _ = run(["adb", "shell", "pidof", PACKAGE])
    return out.strip() != ""

def logs(lines=30):
    code, out, _ = run(["adb", "logcat", "-d", "-s", "Unity:V", "*:S", "-t", str(lines)])
    print(out)

def full_test():
    """Test E2E complet : install → launch → screenshot → gameplay → screenshot."""
    print("=" * 50)
    print("TEST E2E SPIRIT LANTERN")
    print("=" * 50)
    
    if not os.path.exists(APK):
        print(f"❌ APK non trouvé : {APK}")
        return False
    
    # 1. Install
    if not install():
        return False
    
    # 2. Launch
    if not launch():
        return False
    
    # 3. Attente chargement Unity
    print("⏳ Attente chargement Unity (8s)...")
    time.sleep(8)
    
    # 4. Screenshot écran titre
    shot1 = screenshot("01_title")
    
    # 5. Tap "JOUER" (centre bas, position estimée pour 720×1600)
    print("👆 Tap JOUER...")
    tap(360, 1150)
    time.sleep(2)
    screenshot("02_after_tap")
    
    # 6. Swipe gameplay (test match)
    print("👆 Swipe gameplay...")
    swipe(300, 700, 420, 700, 150)
    time.sleep(1)
    screenshot("03_after_swipe")
    
    # 7. Tap quelques endroits du plateau
    print("👆 Taps plateau...")
    for x, y in [(200, 500), (400, 600), (500, 800)]:
        tap(x, y)
        time.sleep(0.3)
    screenshot("04_after_taps")
    
    # 8. Vérifie que le jeu tourne encore
    if is_running():
        print("✅ Jeu toujours en cours d'exécution")
    else:
        print("❌ Jeu crashé !")
        logs(50)
        return False
    
    # 9. Logs Unity
    print("\n=== LOGS UNITY ===")
    logs(30)
    
    print("\n✅ TEST E2E TERMINÉ")
    return True

if __name__ == "__main__":
    cmd = sys.argv[1] if len(sys.argv) > 1 else "test"
    if cmd == "install":
        install()
    elif cmd == "launch":
        launch()
    elif cmd == "screenshot":
        screenshot(sys.argv[2] if len(sys.argv) > 2 else "shot")
    elif cmd == "logs":
        logs(50)
    elif cmd == "test":
        full_test()
    else:
        print(f"Commande inconnue : {cmd}")
        print("Usage: test_android.py [install|launch|screenshot|logs|test]")
