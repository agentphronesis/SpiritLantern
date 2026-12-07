using UnityEngine;
using SpiritLantern.Core;
using SpiritLantern.UI;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Initialise le jeu au démarrage — 100% code, aucun prefab requis.
    /// Crée les managers, la caméra, la lumière, le plateau et l'UI.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        public bool AutoStartLevel = true;
        public int StartLevelIndex = 0;

        private void Awake()
        {
            // Caméra principale
            EnsureCamera();

            // Lumière
            EnsureLight();

            // Managers (créés par code, pas de prefabs)
            EnsureManager<GameManager>("GameManager");
            EnsureManager<LevelManager>("LevelManager");
            EnsureManager<AudioManager>("AudioManager");

            // BoardView
            var boardGO = new GameObject("BoardView");
            boardGO.AddComponent<BoardView>();

            // InputController
            var inputGO = new GameObject("InputController");
            inputGO.AddComponent<InputController>();

            // UIManager (HUD + sorts)
            var uiGO = new GameObject("UIManager");
            uiGO.AddComponent<UIManager>();

            // PortraitUIGenerator (UI mobile)
            var portraitGO = new GameObject("PortraitUIGenerator");
            portraitGO.AddComponent<PortraitUIGenerator>();

            // MainMenuManager (menu titre avec boutons)
            var menuGO = new GameObject("MainMenuManager");
            menuGO.AddComponent<SpiritLantern.UI.MainMenuManager>();
        }

        private void Start()
        {
            // Génère les niveaux
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.GenerateLevels();
            }

            // Ne démarre PAS le niveau automatiquement — le menu le fera via JOUER
            // if (AutoStartLevel && LevelManager.Instance != null)
            //     LevelManager.Instance.StartLevel(StartLevelIndex);

            // Musique du menu
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayMenuMusic();
            }

            Debug.Log("[GameBootstrap] ✅ Spirit Lantern initialisé — En attente du menu");
        }

        void EnsureCamera()
        {
            var cam = Camera.main;
            if (cam == null)
            {
                var camGO = new GameObject("Main Camera");
                camGO.tag = "MainCamera";
                cam = camGO.AddComponent<Camera>();
            }

            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.05f, 0.05f, 0.12f); // Fond sombre
            cam.orthographic = true;
            cam.orthographicSize = 10f;
            cam.transform.position = new Vector3(3.5f, 3.5f, -10f);

            // Ajoute un AudioListener si absent
            if (cam.GetComponent<AudioListener>() == null)
                cam.gameObject.AddComponent<AudioListener>();
        }

        void EnsureLight()
        {
            if (FindObjectOfType<Light>() != null) return;

            var lightGO = new GameObject("Directional Light");
            var light = lightGO.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = Color.white;
            light.intensity = 1f;
            lightGO.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
        }

        T EnsureManager<T>(string name) where T : MonoBehaviour
        {
            var existing = FindObjectOfType<T>();
            if (existing != null) return existing;

            var go = new GameObject(name);
            return go.AddComponent<T>();
        }
    }
}
