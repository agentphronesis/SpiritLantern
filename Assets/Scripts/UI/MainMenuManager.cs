using UnityEngine;
using UnityEngine.UI;
using SpiritLantern.Core;

namespace SpiritLantern.UI
{
    /// <summary>
    /// Menu principal du jeu — fond + boutons JOUER/OPTIONS/BOUTIQUE/QUITTER.
    /// Affiché au démarrage, masqué quand le niveau commence.
    /// </summary>
    public class MainMenuManager : MonoBehaviour
    {
        private GameObject _menuCanvas;
        private bool _isVisible = true;

        private void Start()
        {
            CreateMenu();
            ShowMenu();

            // Écoute le changement d'état du jeu
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged += OnGameStateChanged;
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnStateChanged -= OnGameStateChanged;
            }
        }

        private void OnGameStateChanged(GameState newState)
        {
            if (newState == GameState.Playing)
                HideMenu();
            else if (newState == GameState.MainMenu)
                ShowMenu();
        }

        private void CreateMenu()
        {
            // Canvas dédié au menu
            _menuCanvas = new GameObject("MainMenuCanvas");
            var canvas = _menuCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100; // Au-dessus de tout

            var scaler = _menuCanvas.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(720, 1280);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            _menuCanvas.AddComponent<GraphicRaycaster>();

            // EventSystem si absent
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var esGo = new GameObject("EventSystem");
                esGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
                esGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            // Fond sombre
            var bgGo = new GameObject("MenuBackground");
            bgGo.transform.SetParent(_menuCanvas.transform, false);
            var bgRect = bgGo.AddComponent<RectTransform>();
            bgRect.anchorMin = Vector2.zero;
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;
            var bgImg = bgGo.AddComponent<Image>();
            bgImg.color = new Color(0.05f, 0.05f, 0.12f, 1f);

            // Titre SPIRIT LANTERN
            var titleGo = new GameObject("Title");
            titleGo.transform.SetParent(_menuCanvas.transform, false);
            var titleRect = titleGo.AddComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.1f, 0.75f);
            titleRect.anchorMax = new Vector2(0.9f, 0.92f);
            titleRect.sizeDelta = Vector2.zero;
            var titleText = titleGo.AddComponent<Text>();
            titleText.text = "SPIRIT\nLANTERN";
            titleText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            titleText.fontSize = 72;
            titleText.fontStyle = FontStyle.Bold;
            titleText.color = new Color(0.2f, 1f, 0.4f, 1f); // Vert spirit
            titleText.alignment = TextAnchor.MiddleCenter;

            // Bouton JOUER
            CreateMenuButton("JOUER", 0.55f, () => OnPlayClicked());
            // Bouton OPTIONS
            CreateMenuButton("OPTIONS", 0.45f, () => OnOptionsClicked());
            // Bouton BOUTIQUE
            CreateMenuButton("BOUTIQUE", 0.35f, () => OnShopClicked());
            // Bouton QUITTER
            CreateMenuButton("QUITTER", 0.25f, () => OnQuitClicked());
        }

        private void CreateMenuButton(string label, float yPos, UnityEngine.Events.UnityAction onClick)
        {
            var btnGo = new GameObject($"Btn_{label}");
            btnGo.transform.SetParent(_menuCanvas.transform, false);

            var rect = btnGo.AddComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.2f, yPos);
            rect.anchorMax = new Vector2(0.8f, yPos + 0.08f);
            rect.sizeDelta = Vector2.zero;

            var img = btnGo.AddComponent<Image>();
            img.color = new Color(0.2f, 0.15f, 0.1f, 0.9f); // Brun foncé

            var btn = btnGo.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);

            // Texte du bouton
            var textGo = new GameObject("Text");
            textGo.transform.SetParent(btnGo.transform, false);
            var textRect = textGo.AddComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;
            var text = textGo.AddComponent<Text>();
            text.text = label;
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 36;
            text.fontStyle = FontStyle.Bold;
            text.color = new Color(0.9f, 0.8f, 0.6f, 1f); // Doré
            text.alignment = TextAnchor.MiddleCenter;
        }

        public void ShowMenu()
        {
            if (_menuCanvas != null)
                _menuCanvas.SetActive(true);
            _isVisible = true;
        }

        public void HideMenu()
        {
            if (_menuCanvas != null)
                _menuCanvas.SetActive(false);
            _isVisible = false;
        }

        private void OnPlayClicked()
        {
            Debug.Log("[MainMenu] JOUER cliqué");
            HideMenu();

            // Démarre le niveau
            if (GameManager.Instance != null && GameManager.Instance.CurrentLevel != null)
            {
                GameManager.Instance.StartLevel(GameManager.Instance.CurrentLevel);
            }
            else if (LevelManager.Instance != null)
            {
                LevelManager.Instance.StartLevel(0);
            }
        }

        private void OnOptionsClicked()
        {
            Debug.Log("[MainMenu] OPTIONS cliqué");
            // TODO: Afficher panel options
        }

        private void OnShopClicked()
        {
            Debug.Log("[MainMenu] BOUTIQUE cliqué");
            // TODO: Afficher boutique
        }

        private void OnQuitClicked()
        {
            Debug.Log("[MainMenu] QUITTER cliqué");
            Application.Quit();
        }
    }
}
