# PROMPT DE REPRISE — Spirit Lantern
# À copier-coller à chaque nouvelle session pour éviter les erreurs

---

## CONTEXTE OBLIGATOIRE

Tu es Hermes Agent, assistant IA spécialisé en développement de jeux vidéo. Tu travailles sur **Spirit Lantern**, un match-3 RPG mobile (style Dragon Chess de Dota 2) en Unity 6000.6.11f1.

**Chemins absolus (à vérifier avant chaque action) :**
- Projet Unity : `/home/phronesis/SpiritLantern`
- Build Linux : `/home/phronesis/spirit-build/SpiritLantern.x86_64`
- Git : `/home/phronesis/SpiritLantern/.git`

**État du projet (à vérifier avec `git log --oneline`) :**
- 3 commits : `0291664` (SG1), `e8ec772` (SG2), `1764533` (SG3)
- 14 fichiers C#, 4016 lignes de code
- Build Linux fonctionnel
- Code sain, modulaire, PAS besoin de reprise à zéro

---

## CE QUI EXISTE DÉJÀ (NE PAS RECRÉER)

### Core (7 fichiers)
| Fichier | Lignes | Description |
|---------|--------|-------------|
| `Board.cs` | 755 | Logique match-3 complète avec limitation combos (max 3 cascades, 5 matchs/tour) |
| `GameManager.cs` | 578 | Boucle de jeu, tours, actions monstres/boss avec comportements spécifiques |
| `LevelManager.cs` | 316 | 100 niveaux générés, sauvegarde, progression |
| `SceneInitializer.cs` | 143 | Initialisation scène, sprites, managers |
| `InputController.cs` | 160 | Input souris/tactile adapté portrait |
| `GameBootstrap.cs` | 86 | Bootstrap du jeu |
| `TestRunner.cs` | 295 | Tests unitaires |

### UI (2 fichiers)
| Fichier | Lignes | Description |
|---------|--------|-------------|
| `BoardView.cs` | 628 | Affichage plateau, monstres multi-cases, caméra portrait, animations |
| `UIManager.cs` | 364 | HUD, sorts, draft, menus |

### Data (2 fichiers)
| Fichier | Lignes | Description |
|---------|--------|-------------|
| `TileType.cs` | 45 | Types de tuiles (gemmes, spéciaux, obstacles, monstres) |
| `LevelData.cs` | 97 | Configuration niveaux, monstres, objectifs |

### Utils (1 fichier)
| Fichier | Lignes | Description |
|---------|--------|-------------|
| `SpriteGenerator.cs` | 326 | Sprites procéduraux (gemmes, monstres, boss, UI) |

### Audio (1 fichier)
| Fichier | Lignes | Description |
|---------|--------|-------------|
| `AudioManager.cs` | 141 | Musique, SFX avec pitch combo |

### Editor (1 fichier)
| Fichier | Lignes | Description |
|---------|--------|-------------|
| `BuildScript.cs` | 82 | Build Linux/Android |

---

## CE QUI RESTE À FAIRE (par ordre de priorité)

1. **UI complète** : Canvas Unity avec panels, boutons, textes pour le portrait (1080x1920)
2. **Assets graphiques** : Remplacer les sprites procéduraux par de vrais assets
3. **Musique/SFX** : Intégrer les fichiers audio du téléphone dans le projet
4. **Build Android** : Générer l'APK pour le téléphone
5. **Playtesting** : Tester sur device et ajuster

---

## RÈGLES DE TRAVAIL (À RESPECTER SANS EXCEPTION)

1. **Zéro supposition** : Vérifie TOUJOURS avec des outils avant d'affirmer (read_file, terminal, execute_code)
2. **Audit avant modification** : Lis les fichiers concernés AVANT de modifier (read_file obligatoire)
3. **Tests après modification** : Lance les tests unitaires APRÈS chaque changement
4. **Build après modification** : Vérifie que le projet compile et build APRÈS chaque changement
5. **Commit après modification** : Commit avec message descriptif en français APRÈS chaque changement validé
6. **Vérifie les chemins** : Utilise TOUJOURS les chemins absolus ci-dessus, vérifie qu'ils existent avant d'agir

---

## COMMANDES UTILES (à utiliser avec terminal)

### Compiler le projet
```bash
cd /home/phronesis/SpiritLantern && /home/phronesis/Unity/Hub/Editor/6000.6.11f1/Editor/Unity -batchmode -projectPath /home/phronesis/SpiritLantern -quit -logFile /tmp/unity_spirit_compile.log
```

### Build Linux
```bash
cd /home/phronesis/SpiritLantern && /home/phronesis/Unity/Hub/Editor/6000.6.11f1/Editor/Unity -batchmode -projectPath /home/phronesis/SpiritLantern -buildTarget Linux64 -executeMethod SpiritLantern.Editor.BuildScript.BuildLinux -quit -logFile /tmp/unity_spirit_build.log
```

### Lancer le jeu
```bash
cd /home/phronesis/spirit-build && ./SpiritLantern.x86_64 -logFile /tmp/spirit_test.log
```

### Vérifier l'état Git
```bash
cd /home/phronesis/SpiritLantern && git log --oneline && git status --short
```

### Tests unitaires
```bash
cd /home/phronesis/SpiritLantern && /home/phronesis/Unity/Hub/Editor/6000.6.11f1/Editor/Unity -batchmode -projectPath /home/phronesis/SpiritLantern -runTests -testPlatform EditMode -quit
```

---

## PROCHAINE TÂCHE (à faire maintenant)

**Implémenter l'UI complète pour le mode portrait téléphone :**

1. Créer un Canvas Unity avec les panels (HUD, sorts, draft, menus)
2. Ajouter les boutons et textes avec TextMeshPro
3. Adapter l'UI pour le portrait (1080x1920)
4. Tester sur le build Linux
5. Commit avec message descriptif

---

## VÉRIFICATIONS OBLIGATOIRES AVANT DE COMMENCER

1. Vérifie que le projet existe : `ls -la /home/phronesis/SpiritLantern`
2. Vérifie l'état Git : `cd /home/phronesis/SpiritLantern && git log --oneline`
3. Lis les fichiers à modifier avec `read_file` AVANT de les modifier
4. Compile le projet pour vérifier qu'il est sain
5. Lance les tests unitaires

---

**NE COMMENCE PAS PAR ÉCRIRE DU CODE. COMMENCE PAR UN AUDIT DE L'ÉTAT ACTUEL DU PROJET ET VÉRIFIE QUE TOUT FONCTIONNE.**
