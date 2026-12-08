using UnityEngine;
using SpiritLantern.Core;
using SpiritLantern.UI;
using SpiritLantern.Audio;
using SpiritLantern.Utils;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Initialise la scène de jeu avec tous les composants nécessaires.
    /// </summary>
    public class SceneInitializer : MonoBehaviour
    {
        [Header("Configuration")]
        public bool GenerateSprites = true;
        public bool CreateManagers = true;
        public bool CreateUI = true;

        private void Awake()
        {
            if (GenerateSprites)
            {
                GenerateAllSprites();
            }

            if (CreateManagers)
            {
                CreateAllManagers();
            }

            if (CreateUI)
            {
                CreateAllUI();
            }
        }

        private void GenerateAllSprites()
        {
            // Génère les sprites de gemmes
            // Couleurs EXACTES de l'APK original (XML drawables tile_1..tile_6)
            var gemColors = new Color[]
            {
                new Color(1.0f, 0.27f, 0.0f),      // OrangeRed #FF4500
                new Color(0.12f, 0.56f, 1.0f),     // DodgerBlue #1E90FF
                new Color(0.20f, 0.80f, 0.20f),    // LimeGreen #32CD32
                new Color(1.0f, 0.84f, 0.0f),      // Gold #FFD700
                new Color(1.0f, 0.41f, 0.71f),     // HotPink #FF69B4
                new Color(0.54f, 0.17f, 0.89f)     // BlueViolet #8A2BE2
            };

            for (int i = 0; i < gemColors.Length; i++)
            {
                var sprite = SpriteGenerator.CreateGemSprite(gemColors[i]);
                // Sauvegarde dans Resources pour y accéder plus tard
                SaveSprite(sprite, $"Gem_{i}");
            }

            // Génère les sprites spéciaux
            SaveSprite(SpriteGenerator.CreateLineSprite(Color.white, true), "LineH");
            SaveSprite(SpriteGenerator.CreateLineSprite(Color.white, false), "LineV");
            SaveSprite(SpriteGenerator.CreateBombSprite(Color.red), "Bomb");
            SaveSprite(SpriteGenerator.CreateBombSprite(Color.magenta), "ColorBomb");
            SaveSprite(SpriteGenerator.CreateBarrierSprite(), "Barrier");
            SaveSprite(SpriteGenerator.CreateStarSprite(Color.yellow), "Star");

            // Génère les sprites de monstres de différentes tailles
            SaveSprite(SpriteGenerator.CreateMonsterSprite(Color.green, 64, 1, 1), "Monster_1x1");
            SaveSprite(SpriteGenerator.CreateMonsterSprite(Color.green, 64, 2, 2), "Monster_2x2");
            SaveSprite(SpriteGenerator.CreateMonsterSprite(Color.green, 64, 3, 3), "Monster_3x3");
            SaveSprite(SpriteGenerator.CreateMonsterSprite(Color.green, 64, 2, 1), "Monster_2x1");
            SaveSprite(SpriteGenerator.CreateMonsterSprite(Color.green, 64, 1, 2), "Monster_1x2");
            SaveSprite(SpriteGenerator.CreateMonsterSprite(Color.green, 64, 3, 1), "Monster_3x1");
            SaveSprite(SpriteGenerator.CreateMonsterSprite(Color.green, 64, 1, 3), "Monster_1x3");

            // Boss (3x3)
            SaveSprite(SpriteGenerator.CreateBossSprite(Color.red), "Boss_3x3");

            Debug.Log("[SceneInitializer] Sprites générés");
        }

        private void SaveSprite(Sprite sprite, string name)
        {
            // Dans un vrai projet, on sauvegarderait dans Assets/Resources
            // Pour l'instant, on garde en mémoire
            Debug.Log($"[SceneInitializer] Sprite créé : {name}");
        }

        private void CreateAllManagers()
        {
            // GameManager
            if (GameManager.Instance == null)
            {
                var go = new GameObject("GameManager");
                go.AddComponent<GameManager>();
            }

            // LevelManager
            if (LevelManager.Instance == null)
            {
                var go = new GameObject("LevelManager");
                go.AddComponent<LevelManager>();
            }

            // AudioManager
            if (AudioManager.Instance == null)
            {
                var go = new GameObject("AudioManager");
                go.AddComponent<AudioManager>();
            }

            // TutorialManager
            if (TutorialManager.Instance == null)
            {
                var go = new GameObject("TutorialManager");
                go.AddComponent<TutorialManager>();
            }

            // InputController
            var inputGo = new GameObject("InputController");
            inputGo.AddComponent<InputController>();

            Debug.Log("[SceneInitializer] Managers créés");
        }

        private void CreateAllUI()
        {
            // BoardView
            var boardGo = new GameObject("BoardView");
            var boardView = boardGo.AddComponent<BoardView>();

            // PortraitUIGenerator (UI complète pour téléphone portrait)
            var uiGo = new GameObject("PortraitUIGenerator");
            uiGo.AddComponent<PortraitUIGenerator>();

            // MainMenuManager (menu titre interactif)
            var menuGo = new GameObject("MainMenuManager");
            menuGo.AddComponent<MainMenuManager>();

            // LevelMapManager (carte de sélection des niveaux)
            var mapGo = new GameObject("LevelMapManager");
            mapGo.AddComponent<LevelMapManager>();

            Debug.Log("[SceneInitializer] UI créée");
        }

        private void Start()
        {
            // Génère les niveaux
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.GenerateLevels();
            }

            // Ne démarre PAS le niveau — le MainMenuManager s'en charge via JOUER
            Debug.Log("[SceneInitializer] Niveaux générés — En attente du menu");
        }
    }
}