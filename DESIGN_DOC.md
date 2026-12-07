# Spirit Lantern — Document de Design (rétro-ingénierie APK)

Source : APK `com.example.spiritlantern` v1.0 (27.2 Mo) extrait le 2026-12-07
Moteur : Rust natif (libspirit_engine.so 20 Mo arm64) via NativeActivity
UI : Rendue nativement par le moteur (OpenGL), portrait forcé

## Structure des écrans (layouts XML décodés)

### 1. activity_main.xml (Titre)
- FrameLayout + ImageView (horror.jpg)
- 3 boutons : Commencer / Options / Quitter

### 2. activity_options.xml
- FrameLayout + ImageView (options_bg.jpg)
- Titre "Choisissez la langue / Select Language"
- 2 boutons : Français / ไทย (Thai)
- (Le moteur gère aussi ANGLAIS — string trouvée)

### 3. activity_level_select.xml
- ScrollView vertical
- level_path.jpg + niveaux en spirales numérotées

### 4. activity_game.xml
- LinearLayout vertical, fond noir
- HUD horizontal : [Score: 0] [Moves: 30] [Objectif: 100]
- GridLayout 8×8 (rowCount=8, columnCount=8)
- Bouton "Menu" en bas

## Tuiles (6 couleurs exactes des XML drawables)
1. tile_1 : #FFFF4500 (OrangeRed)
2. tile_2 : #FF1E90FF (DodgerBlue)
3. tile_3 : #FF32CD32 (LimeGreen)
4. tile_4 : #FFFFD700 (Gold)
5. tile_5 : #FFFF69B4 (HotPink)
6. tile_6 : #FF8A2BE2 (BlueViolet)

## Monstres (strings moteur)
- CONTAGION : propage des malus
- GLOUTONNERIE : mange les tuiles spéciales
- ENTRAVE : bloque une colonne entière
- MALEDICTION (MAL) : réduit les dégâts
- SANGLOT : vole des coups
- KRASUE : boss (folklore thaï)

## Mécaniques de boss (strings moteur)
- "0 HP face au boss" → PV du joueur face au boss
- "faiblesse couleur" + "(Boss : la faiblesse passe..." → faiblesse rotative
- "boss_shield=" → bouclier de boss
- "Attaque boss" + "signature" → attaques nommées
- "coups vs boss" → coups restants

## Progression (strings moteur)
- "LEVEL UP ! Draft d..." → level-up avec draft (choix)
- "1er niveau de session : XP..." → bonus session
- "passe niveau" → transition

## Économie (strings moteur)
- Récompenses : "Essence x1 + Fragment x2 + Encens x10 + Cire Sacr..."
- Items : CHEST FULL, MAP, SKILLS, BAG, CONSUMABLES
- Sorts : "Feu sacr...", Exorcisme, Relique, Voile, Verrou
- Toile des M... (Toile des Morts ?)
- BUTIN (loot screen)

## Audio (18 fichiers)
### Musiques (3)
- menu_music.mp3 (4.6 Mo)
- gameplay_music.mp3 (1.7 Mo)
- boss_music.mp3 (209 Ko)

### SFX (15)
- sfx_match, sfx_swap, sfx_select, sfx_click
- sfx_bomb, sfx_line, sfx_fusion, sfx_cascade
- sfx_special_create, sfx_drop
- sfx_monster_hit, sfx_monster_death
- sfx_spell, sfx_victory, sfx_defeat

## Tuiles spéciales (prouvées par SFX + strings)
- Bombe (sfx_bomb)
- Ligne H/V (sfx_line)
- Fusion (sfx_fusion — 2 spéciales combinées)
- Cascade (sfx_cascade)
- Bombe couleur (string "bombe couleur")
- Double-tap détonation (string "!Double-tap detonated special")

## Interactions prouvées (strings moteur)
- "Swap rejet" → swap invalide retourne
- "coup valide apr..." → validation
- "Shuffle timer expired, reshuffled board" → shuffle auto
- "SQUARE FROZEN!" → cases gelées
- "generate_item: pool vide pour level" → génération d'items par niveau
- "Sorts : glissez une ic..." → sorts par glissement
- "connecter ses portes aux voisins" → mécanique de portes/connexion

## Sauvegarde
- Fichier : spirit_lantern.sav (24 octets, format texte clé=valeur)
- Contenu observé : tut_match4=1, tut_swap=1 (tutoriels complétés)

## Réseau/social (strings trouvées)
- "AISTHA", "GHAOPH", "GJAMPH", "MGWOOWIK" → clés API chiffrées/obfusquées

## Build APK original
- minSdk 19 (Android 4.4), targetSdk 34 (Android 14)
- debuggable=true (build debug)
- 4 ABI : arm64-v8a, armeabi-v7a, x86, x86_64
- Signature debug

## Assets visuels récupérés
- horror.jpg (164 Ko) : fond écran titre
- level_path.jpg (156 Ko) : fond carte des niveaux
- options_bg.jpg (109 Ko) : fond options
- 6 sprites tuiles extraits du screenshot 8×8 (90×90 PNG transparent)
- 7 screenshots gameplay (tiles_fixed, v_level*.png, spirit_*.png)
