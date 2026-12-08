using UnityEngine;
using UnityEngine.UI;
using SpiritLantern.Core;

namespace SpiritLantern.UI
{
    /// <summary>
    /// Carte de sélection des niveaux — identique à l'APK original Godot.
    /// Fond level_path.jpg, 6 nœuds de niveaux, titre "CHEMIN DES ESPRITS".
    /// </summary>
    public class LevelMapManager : MonoBehaviour
    {
        private GameObject _mapCanvas;
        private int _currentLevel = 0;
        private int _maxUnlocked = 1; // Niveau 1 débloqué par défaut

        private void Start()
        {
            // Affiche la carte au démarrage (après le menu)
            // Sera appelé par MainMenuManager quand on clique JOUER
        }

        public void ShowMap()
        {
            if (_mapCanvas == null)
                CreateMap();
            _mapCanvas.SetActive(true);

            // Cache le HUD de gameplay
            var portraitUI = FindObjectOfType<PortraitUIGenerator>();
            if (portraitUI != null && portraitUI.MainCanvas != null)
                portraitUI.MainCanvas.gameObject.SetActive(false);
        }

        public void HideMap()
        {
            if (_mapCanvas != null)
                _mapCanvas.SetActive(false);

            // Affiche le HUD de gameplay
            var portraitUI = FindObjectOfType<PortraitUIGenerator>();
            if (portraitUI != null && portraitUI.MainCanvas != null)
                portraitUI.MainCanvas.gameObject.SetActive(true);
        }

        private void CreateMap()
        {
            _mapCanvas = new GameObject("LevelMapCanvas");
            var canvas = _mapCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 90; // Sous le menu (100) mais au-dessus du jeu

            var scaler = _mapCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720, 1280);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _mapCanvas.AddComponent<GraphicRaycaster>();

            // Fond level_path.jpg
            var bgGo = new GameObject("MapBackground");
            bgGo.transform.SetParent(_mapCanvas.transform, false);
            var bgRect = bgGo.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            var bgRaw = bgGo.AddComponent<RawImage>();
            var pathTex = Resources.Load<Texture2D>("Backgrounds/level_path");
            if (pathTex != null)
            {
                bgRaw.texture = pathTex;
                bgRaw.color = Color.white;
            }
            else
            {
                bgRaw.color = new Color(0.1f, 0.05f, 0.15f, 1f);
            }

            // Titre CHEMIN DES ESPRITS
            var titleGo = new GameObject("Title");
            titleGo.transform.SetParent(_mapCanvas.transform, false);
            var titleRect = titleGo.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.1f, 0.88f);
            titleRect.anchorMax = new Vector2(0.9f, 0.96f);
            titleRect.sizeDelta = Vector2.zero;
            var titleText = titleGo.AddComponent<Text>();
            titleText.text = "CHEMIN DES ESPRITS";
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 42;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(0.4f, 1f, 0.7f, 1f); // Vert menthe
            titleText.alignment = TextAnchor.MiddleCenter;

            // Flèche retour
            CreateBackButton();

            // 6 nœuds de niveaux (positions approximatives du chemin)
            // Le niveau 1 est en bas, les autres montent en spirale
            float[][] nodePositions = new float[][]
            {
                new float[] {0.5f, 0.12f},   // Niveau 1 (bas, actif)
                new float[] {0.35f, 0.28f},  // Niveau 2
                new float[] {0.6f, 0.42f},   // Niveau 3
                new float[] {0.3f, 0.55f},   // Niveau 4
                new float[] {0.55f, 0.68f},  // Niveau 5
                new float[] {0.4f, 0.82f}    // Niveau 6 (haut)
            };

            for (int i = 0; i < nodePositions.Length; i++)
            {
                int levelIndex = i; // Capture pour le lambda
                bool unlocked = levelIndex < _maxUnlocked;
                CreateLevelNode(levelIndex + 1, nodePositions[i][0], nodePositions[i][1], unlocked, () => OnLevelClicked(levelIndex));
            }
        }

        private void CreateBackButton()
        {
            var btnGo = new GameObject("Btn_Back");
            btnGo.transform.SetParent(_mapCanvas.transform, false);
            var rect = btnGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.02f, 0.92f);
            rect.anchorMax = new Vector2(0.12f, 0.98f);
            rect.sizeDelta = Vector2.zero;

            var img = btnGo.AddComponent<Image>();
            img.color = new Color(0f, 0f, 0f, 0.4f);

            var btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(() => OnBackClicked());

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(btnGo.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            var text = textGo.AddComponent<Text>();
            text.text = "<";
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 40;
            text.fontStyle = FontStyle.Bold;
            text.color = Color.white;
            text.alignment = TextAnchor.MiddleCenter;
        }

        private void CreateLevelNode(int levelNumber, float xAnchor, float yAnchor, bool unlocked, UnityEngine.Events.UnityAction onClick)
        {
            var nodeGo = new GameObject($"Level_{levelNumber}");
            nodeGo.transform.SetParent(_mapCanvas.transform, false);
            var rect = nodeGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(xAnchor - 0.06f, yAnchor - 0.03f);
            rect.anchorMax = new Vector2(xAnchor + 0.06f, yAnchor + 0.03f);
            rect.sizeDelta = Vector2.zero;

            // Cercle de niveau
            var img = nodeGo.AddComponent<Image>();
            if (unlocked)
            {
                // Niveau débloqué : vert vif lumineux
                img.color = new Color(0.2f, 0.9f, 0.4f, 1f);
            }
            else
            {
                // Niveau verrouillé : gris foncé
                img.color = new Color(0.2f, 0.25f, 0.2f, 0.7f);
            }

            // Rend le cercle rond
            // (Unity n'a pas de masque circulaire simple, on utilise un rectangle arrondi)

            var btn = nodeGo.AddComponent<Button>();
            btn.targetGraphic = img;
            if (unlocked)
            {
                btn.onClick.AddListener(onClick);
            }

            // Numéro du niveau
            var textGo = new GameObject("Number");
            textGo.transform.SetParent(nodeGo.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            var text = textGo.AddComponent<Text>();
            text.text = levelNumber.ToString();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 28;
            text.fontStyle = FontStyle.Bold;
            text.color = unlocked ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
            text.alignment = TextAnchor.MiddleCenter;

            // Anneau lumineux pour le niveau actif
            if (levelNumber == _maxUnlocked)
            {
                var ringGo = new GameObject("Ring");
                ringGo.transform.SetParent(nodeGo.transform, false);
                var ringRect = ringGo.AddComponent<RectTransform>();
                ringRect.anchorMin = new Vector2(-0.15f, -0.3f);
                ringRect.anchorMax = new Vector2(1.15f, 1.3f);
                ringRect.sizeDelta = Vector2.zero;
                var ringImg = ringGo.AddComponent<Image>();
                ringImg.color = new Color(0.3f, 1f, 0.5f, 0.5f);
            }
        }

        private void OnLevelClicked(int levelIndex)
        {
            Debug.Log($"[LevelMap] Niveau {levelIndex + 1} sélectionné");
            HideMap();

            // Démarre le niveau
            if (GameManager.Instance != null && GameManager.Instance.CurrentLevel != null)
            {
                GameManager.Instance.StartLevel(GameManager.Instance.CurrentLevel);
            }
            else if (LevelManager.Instance != null)
            {
                LevelManager.Instance.StartLevel(levelIndex);
            }
        }

        private void OnBackClicked()
        {
            Debug.Log("[LevelMap] Retour au menu");
            HideMap();

            // Retour au menu principal
            var menuMgr = FindObjectOfType<MainMenuManager>();
            if (menuMgr != null)
            {
                menuMgr.ShowMenu();
            }
        }
    }
}
