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
- 32 commits : `0291664` (SG1), `e8ec772` (SG2), `1764533` (SG3), `c1da1a2` (SG4), `fcb1128` (SG5), `992e31c` (SG6), `75d171f` (SG7), `09ca26b` (SG8), `6687ff9` (SG9), `eb9924c` (SG10), `ec979d0` (SG11), `eb7465e` (SG12), `36fd457` (SG13), `71abd9f` (SG14), `22810c5` (SG15), `144800e` (SG16), `60594c0` (SG17), `f59ba89` (SG18), `dc1bfde` (SG19), `cf086ab` (SG20), `5e3456c` (SG21), `317bc24` (SG22), `364228b` (SG23), `61a7500` (SG24), `2637702` (SG25), `594eca0` (SG26), `223a829` (SG27), `b8ad8f0` (SG28), `9c1ff47` (SG29), `e916571` (SG30), `5eada61` (SG31), `538bc98` (SG32)
- 17 fichiers C#, ~8000 lignes de code
- Build Linux fonctionnel
- Code sain, modulaire, PAS besoin de reprise à zéro

---

## CE QUI EXISTE DÉJÀ (NE PAS RECRÉER)

### Core (8 fichiers)
| Fichier | Lignes | Description |
|---------|--------|-------------|
| `Board.cs` | 755 | Logique match-3 complète avec limitation combos (max 3 cascades, 5 matchs/tour) |
| `GameManager.cs` | 578 | Boucle de jeu, tours, actions monstres/boss avec comportements spécifiques |
| `LevelManager.cs` | 316 | 100 niveaux générés, sauvegarde, progression |
| `SceneInitializer.cs` | 143 | Initialisation scène, sprites, managers |
| `InputController.cs` | 160 | Input souris/tactile adapté portrait |
| `GameBootstrap.cs` | 86 | Bootstrap du jeu |
| `TestRunner.cs` | 295 | Tests unitaires |
| `TutorialManager.cs` | ~500 | Système de tutoriel pour chaque mécanique (affichage unique par mécanique) |

### UI (3 fichiers)
| Fichier | Lignes | Description |
|---------|--------|-------------|
| `BoardView.cs` | 628 | Affichage plateau, monstres multi-cases, caméra portrait, animations |
| `UIManager.cs` | 364 | HUD, sorts, draft, menus (ancien, à remplacer) |
| `PortraitUIGenerator.cs` | ~600 | UI complète pour portrait téléphone (HUD, sorts, draft, menus, level complete/failed) |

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

1. **Contenu** : Ajouter plus de monstres, sorts, niveaux avec objectifs variés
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

**Ajouter du contenu au jeu :**

1. Plus de monstres avec comportements variés (au-delà des 5 types actuels)
2. Plus de sorts avec effets différents (au-delà des 3 actuels)
3. Niveaux avec objectifs variés (ClearTiles, CollectItems, SurviveTurns)
4. Améliorer l'UX/UI avec plus de feedback visuel
5. Tester sur le build Linux
6. Commit avec message descriptif

---

## VÉRIFICATIONS OBLIGATOIRES AVANT DE COMMENCER

1. Vérifie que le projet existe : `ls -la /home/phronesis/SpiritLantern`
2. Vérifie l'état Git : `cd /home/phronesis/SpiritLantern && git log --oneline`
3. Lis les fichiers à modifier avec `read_file` AVANT de les modifier
4. Compile le projet pour vérifier qu'il est sain
5. Lance les tests unitaires

---

**NE COMMENCE PAS PAR ÉCRIRE DU CODE. COMMENCE PAR UN AUDIT DE L'ÉTAT ACTUEL DU PROJET ET VÉRIFIE QUE TOUT FONCTIONNE.**
