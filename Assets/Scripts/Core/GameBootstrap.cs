using UnityEngine;
using SpiritLantern.Core;
using SpiritLantern.UI;
using SpiritLantern.Audio;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Initialise le jeu au démarrage.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [Header("Prefabs")]
        public GameObject GameManagerPrefab;
        public GameObject LevelManagerPrefab;
        public GameObject AudioManagerPrefab;
        public GameObject UIManagerPrefab;
        public GameObject BoardViewPrefab;
        public GameObject InputControllerPrefab;

        [Header("Configuration")]
        public bool AutoStartLevel = true;
        public int StartLevelIndex = 0;

        private void Awake()
        {
            // Initialise les managers dans l'ordre
            if (GameManager.Instance == null && GameManagerPrefab != null)
            {
                Instantiate(GameManagerPrefab);
            }

            if (LevelManager.Instance == null && LevelManagerPrefab != null)
            {
                Instantiate(LevelManagerPrefab);
            }

            if (AudioManager.Instance == null && AudioManagerPrefab != null)
            {
                Instantiate(AudioManagerPrefab);
            }

            // Crée le BoardView
            if (BoardViewPrefab != null)
            {
                var boardView = Instantiate(BoardViewPrefab);
                // Le BoardView sera initialisé quand le niveau démarre
            }

            // Crée l'InputController
            if (InputControllerPrefab != null)
            {
                Instantiate(InputControllerPrefab);
            }

            // Crée l'UIManager
            if (UIManagerPrefab != null)
            {
                Instantiate(UIManagerPrefab);
            }
        }

        private void Start()
        {
            // Génère les niveaux
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.GenerateLevels();
            }

            // Démarre le premier niveau si configuré
            if (AutoStartLevel && LevelManager.Instance != null)
            {
                LevelManager.Instance.StartLevel(StartLevelIndex);
            }

            // Joue la musique du menu
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMenuMusic();
            }

            Debug.Log("[GameBootstrap] Spirit Lantern initialisé");
        }
    }
}
