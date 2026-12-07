using UnityEngine;
using UnityEngine.UI;
using SpiritLantern.Core;

namespace SpiritLantern.UI
{
    /// <summary>
    /// Générateur d'UI complète pour le mode portrait téléphone.
    /// </summary>
    public class PortraitUIGenerator : MonoBehaviour
    {
        [Header("Références")]
        public Canvas MainCanvas;

        [Header("Configuration Portrait")]
        public int ReferenceWidth = 1080;
        public int ReferenceHeight = 1920;

        private CanvasScaler _canvasScaler;

        private void Awake()
        {
            if (MainCanvas == null)
            {
                CreateMainCanvas();
            }

            SetupCanvasForPortrait();
            CreateAllUI();
        }

        private void Start()
        {
            // Abonne aux événements du TutorialManager
            if (TutorialManager.Instance != null)
            {
                TutorialManager.Instance.OnTutorialShown += ShowTutorial;
                TutorialManager.Instance.OnTutorialDismissed += HideTutorial;
            }
        }

        private void ShowTutorial(string mechanicId)
        {
            var tutorialPanel = MainCanvas.transform.Find("TutorialPanel");
            if (tutorialPanel == null)
                return;

            var content = TutorialManager.Instance.GetTutorialContent(mechanicId);
            if (content == null)
                return;

            // Met à jour le titre et la description
            var title = tutorialPanel.Find("TutorialTitle").GetComponent<UnityEngine.UI.Text>();
            var description = tutorialPanel.Find("TutorialDescription").GetComponent<UnityEngine.UI.Text>();

            if (title != null)
                title.text = content.Title;

            if (description != null)
                description.text = content.Description;

            // Affiche le panel
            tutorialPanel.gameObject.SetActive(true);

            // Cache le panel après la durée spécifiée
            if (content.Duration > 0)
            {
                Invoke(nameof(HideTutorial), content.Duration);
            }
        }

        private void HideTutorial(string mechanicId)
        {
            var tutorialPanel = MainCanvas.transform.Find("TutorialPanel");
            if (tutorialPanel != null)
            {
                tutorialPanel.gameObject.SetActive(false);
            }
        }

        private void HideTutorial()
        {
            HideTutorial(null);
        }

        private void CreateMainCanvas()
        {
            var canvasGo = new GameObject("MainCanvas");
            MainCanvas = canvasGo.AddComponent<Canvas>();
            MainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            MainCanvas.sortingOrder = 100;

            _canvasScaler = canvasGo.AddComponent<CanvasScaler>();
            _canvasScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            _canvasScaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
            _canvasScaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            _canvasScaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            // EventSystem pour les interactions
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                var eventSystemGo = new GameObject("EventSystem");
                eventSystemGo.AddComponent<UnityEngine.EventSystems.EventSystem>();
                eventSystemGo.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }
        }

        private void SetupCanvasForPortrait()
        {
            if (_canvasScaler != null)
            {
                _canvasScaler.referenceResolution = new Vector2(ReferenceWidth, ReferenceHeight);
                _canvasScaler.matchWidthOrHeight = 0.5f;
            }
        }

        private void CreateAllUI()
        {
            // Crée les panels principaux
            CreateHUDPanel();
            CreateSkillPanel();
            CreateDraftPanel();
            CreateMenuPanel();
            CreateLevelCompletePanel();
            CreateLevelFailedPanel();
            CreateTutorialPanel();

            Debug.Log("[PortraitUIGenerator] UI portrait créée");
        }

        private void CreateTutorialPanel()
        {
            var tutorialPanel = CreatePanel("TutorialPanel", MainCanvas.transform);
            tutorialPanel.SetActive(false);

            var rect = tutorialPanel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;

            // Fond semi-transparent
            var bg = tutorialPanel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.85f);

            // Titre du tutoriel
            var title = CreateText("TutorialTitle", tutorialPanel.transform, "TUTORIEL", 64, TextAnchor.MiddleCenter);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.7f);
            titleRect.anchorMax = new Vector2(1, 0.85f);
            titleRect.anchoredPosition = Vector2.zero;
            titleRect.sizeDelta = Vector2.zero;

            // Description du tutoriel
            var description = CreateText("TutorialDescription", tutorialPanel.transform, "Description du tutoriel", 36, TextAnchor.MiddleCenter);
            var descRect = description.GetComponent<RectTransform>();
            descRect.anchorMin = new Vector2(0.1f, 0.4f);
            descRect.anchorMax = new Vector2(0.9f, 0.65f);
            descRect.anchoredPosition = Vector2.zero;
            descRect.sizeDelta = Vector2.zero;

            // Bouton pour fermer
            var closeButton = CreateButton("TutorialCloseButton", tutorialPanel.transform, "TOUCHEZ POUR FERMER", 0);
            var closeRect = closeButton.GetComponent<RectTransform>();
            closeRect.anchorMin = new Vector2(0.25f, 0.2f);
            closeRect.anchorMax = new Vector2(0.75f, 0.3f);
            closeRect.anchoredPosition = Vector2.zero;
            closeRect.sizeDelta = Vector2.zero;
            closeButton.onClick.AddListener(OnTutorialCloseButtonClicked);
        }

        private void OnTutorialCloseButtonClicked()
        {
            if (TutorialManager.Instance != null)
            {
                TutorialManager.Instance.DismissTutorial();
            }
        }

        private void CreateHUDPanel()
        {
            var hudPanel = CreatePanel("HUDPanel", MainCanvas.transform);
            var rect = hudPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(0.5f, 1);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0, 200);

            // Score
            var scoreText = CreateText("ScoreText", hudPanel.transform, "SCORE\n0", 48, TextAnchor.MiddleCenter);
            var scoreRect = scoreText.GetComponent<RectTransform>();
            scoreRect.anchorMin = new Vector2(0, 0.5f);
            scoreRect.anchorMax = new Vector2(0.33f, 1);
            scoreRect.anchoredPosition = Vector2.zero;
            scoreRect.sizeDelta = Vector2.zero;

            // Coups
            var movesText = CreateText("MovesText", hudPanel.transform, "COUPS\n30", 48, TextAnchor.MiddleCenter);
            var movesRect = movesText.GetComponent<RectTransform>();
            movesRect.anchorMin = new Vector2(0.33f, 0.5f);
            movesRect.anchorMax = new Vector2(0.66f, 1);
            movesRect.anchoredPosition = Vector2.zero;
            movesRect.sizeDelta = Vector2.zero;

            // Niveau
            var levelText = CreateText("LevelText", hudPanel.transform, "NIVEAU\n1", 48, TextAnchor.MiddleCenter);
            var levelRect = levelText.GetComponent<RectTransform>();
            levelRect.anchorMin = new Vector2(0.66f, 0.5f);
            levelRect.anchorMax = new Vector2(1, 1);
            levelRect.anchoredPosition = Vector2.zero;
            levelRect.sizeDelta = Vector2.zero;

            // Barre de PV
            var hpBar = CreateBar("HPBar", hudPanel.transform, Color.red);
            var hpRect = hpBar.GetComponent<RectTransform>();
            hpRect.anchorMin = new Vector2(0, 0.2f);
            hpRect.anchorMax = new Vector2(0.5f, 0.4f);
            hpRect.anchoredPosition = Vector2.zero;
            hpRect.sizeDelta = Vector2.zero;

            // Barre de Mana
            var manaBar = CreateBar("ManaBar", hudPanel.transform, Color.blue);
            var manaRect = manaBar.GetComponent<RectTransform>();
            manaRect.anchorMin = new Vector2(0.5f, 0.2f);
            manaRect.anchorMax = new Vector2(1, 0.4f);
            manaRect.anchoredPosition = Vector2.zero;
            manaRect.sizeDelta = Vector2.zero;

            // Étoiles
            CreateStars(hudPanel.transform);
        }

        private void CreateSkillPanel()
        {
            var skillPanel = CreatePanel("SkillPanel", MainCanvas.transform);
            var rect = skillPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.pivot = new Vector2(0.5f, 0);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0, 150);

            // Boutons de sorts
            string[] skillNames = { "Soin sacré", "Vritra", "Double Slash", "Incinération", "Cataclysme", "Armée de flammes", "Pluie d'explosions", "Purification", "Invocation", "Grande aumône" };
            int[] manaCosts = { 30, 50, 40, 45, 60, 55, 50, 70, 40, 35 };

            for (int i = 0; i < 10; i++)
            {
                var button = CreateButton($"SkillButton_{i}", skillPanel.transform, skillNames[i], manaCosts[i]);
                var buttonRect = button.GetComponent<RectTransform>();

                // Disposition en 2 lignes de 5 sorts
                int row = i / 5;
                int col = i % 5;

                buttonRect.anchorMin = new Vector2(col * 0.2f, row * 0.5f);
                buttonRect.anchorMax = new Vector2((col + 1) * 0.2f, (row + 1) * 0.5f);
                buttonRect.anchoredPosition = Vector2.zero;
                buttonRect.sizeDelta = new Vector2(-10, -10);

                int index = i;
                button.onClick.AddListener(() => OnSkillButtonClicked(index));
            }
        }

        private void CreateDraftPanel()
        {
            var draftPanel = CreatePanel("DraftPanel", MainCanvas.transform);
            draftPanel.SetActive(false);

            var rect = draftPanel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;

            // Fond semi-transparent
            var bg = draftPanel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.8f);

            // Titre
            var title = CreateText("DraftTitle", draftPanel.transform, "LEVEL UP !\nChoisissez 1 item", 64, TextAnchor.MiddleCenter);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.8f);
            titleRect.anchorMax = new Vector2(1, 0.95f);
            titleRect.anchoredPosition = Vector2.zero;
            titleRect.sizeDelta = Vector2.zero;

            // Items du draft
            for (int i = 0; i < 3; i++)
            {
                var itemPanel = CreatePanel($"DraftItem_{i}", draftPanel.transform);
                var itemRect = itemPanel.GetComponent<RectTransform>();
                itemRect.anchorMin = new Vector2(i * 0.33f + 0.02f, 0.2f);
                itemRect.anchorMax = new Vector2((i + 1) * 0.33f - 0.02f, 0.75f);
                itemRect.anchoredPosition = Vector2.zero;
                itemRect.sizeDelta = Vector2.zero;

                var itemBg = itemPanel.AddComponent<Image>();
                itemBg.color = GetRarityColor(i);

                var itemName = CreateText($"ItemName_{i}", itemPanel.transform, GetDraftItemName(i), 36, TextAnchor.MiddleCenter);
                var nameRect = itemName.GetComponent<RectTransform>();
                nameRect.anchorMin = new Vector2(0, 0.6f);
                nameRect.anchorMax = new Vector2(1, 0.9f);
                nameRect.anchoredPosition = Vector2.zero;
                nameRect.sizeDelta = Vector2.zero;

                var itemDesc = CreateText($"ItemDesc_{i}", itemPanel.transform, GetDraftItemDesc(i), 28, TextAnchor.MiddleCenter);
                var descRect = itemDesc.GetComponent<RectTransform>();
                descRect.anchorMin = new Vector2(0, 0.2f);
                descRect.anchorMax = new Vector2(1, 0.55f);
                descRect.anchoredPosition = Vector2.zero;
                descRect.sizeDelta = Vector2.zero;

                var button = itemPanel.AddComponent<Button>();
                int index = i;
                button.onClick.AddListener(() => OnDraftItemSelected(index));
            }
        }

        private void CreateMenuPanel()
        {
            var menuPanel = CreatePanel("MenuPanel", MainCanvas.transform);
            var rect = menuPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.pivot = new Vector2(0.5f, 0);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0, 100);

            // Bouton Pause
            var pauseButton = CreateButton("PauseButton", menuPanel.transform, "PAUSE", 0);
            var pauseRect = pauseButton.GetComponent<RectTransform>();
            pauseRect.anchorMin = new Vector2(0.8f, 0);
            pauseRect.anchorMax = new Vector2(0.98f, 1);
            pauseRect.anchoredPosition = Vector2.zero;
            pauseRect.sizeDelta = Vector2.zero;
            pauseButton.onClick.AddListener(OnPauseButtonClicked);

            // Bouton Options
            var optionsButton = CreateButton("OptionsButton", menuPanel.transform, "OPTIONS", 0);
            var optionsRect = optionsButton.GetComponent<RectTransform>();
            optionsRect.anchorMin = new Vector2(0.6f, 0);
            optionsRect.anchorMax = new Vector2(0.78f, 1);
            optionsRect.anchoredPosition = Vector2.zero;
            optionsRect.sizeDelta = Vector2.zero;
            optionsButton.onClick.AddListener(OnOptionsButtonClicked);
        }

        private void CreateLevelCompletePanel()
        {
            var panel = CreatePanel("LevelCompletePanel", MainCanvas.transform);
            panel.SetActive(false);

            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;

            var bg = panel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.9f);

            // Titre
            var title = CreateText("CompleteTitle", panel.transform, "NIVEAU RÉUSSI !", 72, TextAnchor.MiddleCenter);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.7f);
            titleRect.anchorMax = new Vector2(1, 0.85f);
            titleRect.anchoredPosition = Vector2.zero;
            titleRect.sizeDelta = Vector2.zero;

            // Score final
            var score = CreateText("FinalScore", panel.transform, "SCORE FINAL\n0", 48, TextAnchor.MiddleCenter);
            var scoreRect = score.GetComponent<RectTransform>();
            scoreRect.anchorMin = new Vector2(0, 0.5f);
            scoreRect.anchorMax = new Vector2(1, 0.65f);
            scoreRect.anchoredPosition = Vector2.zero;
            scoreRect.sizeDelta = Vector2.zero;

            // Récompenses
            var rewards = CreateText("Rewards", panel.transform, "+100 XP\n+50 OR", 36, TextAnchor.MiddleCenter);
            var rewardsRect = rewards.GetComponent<RectTransform>();
            rewardsRect.anchorMin = new Vector2(0, 0.35f);
            rewardsRect.anchorMax = new Vector2(1, 0.45f);
            rewardsRect.anchoredPosition = Vector2.zero;
            rewardsRect.sizeDelta = Vector2.zero;

            // Boutons
            var nextButton = CreateButton("NextButton", panel.transform, "NIVEAU SUIVANT", 0);
            var nextRect = nextButton.GetComponent<RectTransform>();
            nextRect.anchorMin = new Vector2(0.1f, 0.15f);
            nextRect.anchorMax = new Vector2(0.45f, 0.25f);
            nextRect.anchoredPosition = Vector2.zero;
            nextRect.sizeDelta = Vector2.zero;
            nextButton.onClick.AddListener(OnNextLevelButtonClicked);

            var replayButton = CreateButton("ReplayButton", panel.transform, "REJOUER", 0);
            var replayRect = replayButton.GetComponent<RectTransform>();
            replayRect.anchorMin = new Vector2(0.55f, 0.15f);
            replayRect.anchorMax = new Vector2(0.9f, 0.25f);
            replayRect.anchoredPosition = Vector2.zero;
            replayRect.sizeDelta = Vector2.zero;
            replayButton.onClick.AddListener(OnReplayButtonClicked);

            var menuButton = CreateButton("MenuButton", panel.transform, "MENU", 0);
            var menuRect = menuButton.GetComponent<RectTransform>();
            menuRect.anchorMin = new Vector2(0.25f, 0.05f);
            menuRect.anchorMax = new Vector2(0.75f, 0.12f);
            menuRect.anchoredPosition = Vector2.zero;
            menuRect.sizeDelta = Vector2.zero;
            menuButton.onClick.AddListener(OnMenuButtonClicked);
        }

        private void CreateLevelFailedPanel()
        {
            var panel = CreatePanel("LevelFailedPanel", MainCanvas.transform);
            panel.SetActive(false);

            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = Vector2.zero;

            var bg = panel.AddComponent<Image>();
            bg.color = new Color(0, 0, 0, 0.9f);

            // Titre
            var title = CreateText("FailedTitle", panel.transform, "NIVEAU ÉCHOUÉ", 72, TextAnchor.MiddleCenter);
            var titleRect = title.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.7f);
            titleRect.anchorMax = new Vector2(1, 0.85f);
            titleRect.anchoredPosition = Vector2.zero;
            titleRect.sizeDelta = Vector2.zero;

            // Message
            var message = CreateText("FailedMessage", panel.transform, "Les esprits vous ont terrassé...", 36, TextAnchor.MiddleCenter);
            var messageRect = message.GetComponent<RectTransform>();
            messageRect.anchorMin = new Vector2(0, 0.5f);
            messageRect.anchorMax = new Vector2(1, 0.6f);
            messageRect.anchoredPosition = Vector2.zero;
            messageRect.sizeDelta = Vector2.zero;

            // Boutons
            var retryButton = CreateButton("RetryButton", panel.transform, "RÉESSAYER", 0);
            var retryRect = retryButton.GetComponent<RectTransform>();
            retryRect.anchorMin = new Vector2(0.1f, 0.3f);
            retryRect.anchorMax = new Vector2(0.45f, 0.4f);
            retryRect.anchoredPosition = Vector2.zero;
            retryRect.sizeDelta = Vector2.zero;
            retryButton.onClick.AddListener(OnRetryButtonClicked);

            var menuButton = CreateButton("MenuButton", panel.transform, "MENU", 0);
            var menuRect = menuButton.GetComponent<RectTransform>();
            menuRect.anchorMin = new Vector2(0.55f, 0.3f);
            menuRect.anchorMax = new Vector2(0.9f, 0.4f);
            menuRect.anchoredPosition = Vector2.zero;
            menuRect.sizeDelta = Vector2.zero;
            menuButton.onClick.AddListener(OnMenuButtonClicked);
        }

        private void CreateStars(Transform parent)
        {
            for (int i = 0; i < 3; i++)
            {
                var star = CreateImage($"Star_{i}", parent, null);
                var rect = star.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.3f + i * 0.15f, 0.05f);
                rect.anchorMax = new Vector2(0.4f + i * 0.15f, 0.15f);
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = Vector2.zero;

                // Couleur grise par défaut (étoile vide)
                var image = star.GetComponent<Image>();
                image.color = Color.gray;
            }
        }

        private GameObject CreatePanel(string name, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.AddComponent<RectTransform>();
            return go;
        }

        private UnityEngine.UI.Text CreateText(string name, Transform parent, string text, int fontSize, TextAnchor alignment)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var textComponent = go.AddComponent<UnityEngine.UI.Text>();
            textComponent.text = text;
            textComponent.fontSize = fontSize;
            textComponent.alignment = alignment;
            textComponent.color = Color.white;

            // Utilise la police par défaut d'Unity
            textComponent.font = UnityEngine.Resources.GetBuiltinResource<UnityEngine.Font>("Arial.ttf");

            return textComponent;
        }

        private Image CreateImage(string name, Transform parent, Sprite sprite)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<Image>();
            if (sprite != null)
                image.sprite = sprite;

            return image;
        }

        private Image CreateBar(string name, Transform parent, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<Image>();
            image.color = color;
            image.type = Image.Type.Filled;
            image.fillMethod = Image.FillMethod.Horizontal;
            image.fillAmount = 1.0f;

            return image;
        }

        private Button CreateButton(string name, Transform parent, string text, int manaCost)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);

            var image = go.AddComponent<Image>();
            image.color = new Color(0.2f, 0.2f, 0.3f, 0.9f);

            var button = go.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.8f, 0.8f, 1f);
            colors.pressedColor = new Color(0.6f, 0.6f, 1f);
            button.colors = colors;

            var textGo = new GameObject("Text");
            textGo.transform.SetParent(go.transform, false);
            var textComponent = textGo.AddComponent<UnityEngine.UI.Text>();
            textComponent.text = manaCost > 0 ? $"{text}\n{manaCost} mana" : text;
            textComponent.fontSize = 28;
            textComponent.alignment = TextAnchor.MiddleCenter;
            textComponent.color = Color.white;
            textComponent.font = UnityEngine.Resources.GetBuiltinResource<UnityEngine.Font>("Arial.ttf");

            var textRect = textGo.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.anchoredPosition = Vector2.zero;
            textRect.sizeDelta = Vector2.zero;

            return button;
        }

        private Color GetRarityColor(int index)
        {
            return index switch
            {
                0 => Color.gray,
                1 => Color.blue,
                2 => Color.magenta,
                _ => Color.white
            };
        }

        private string GetDraftItemName(int index)
        {
            return index switch
            {
                0 => "Épée Runique",
                1 => "Amulette Spirituelle",
                2 => "Robe de Moine",
                _ => "Item"
            };
        }

        private string GetDraftItemDesc(int index)
        {
            return index switch
            {
                0 => "+15% dégâts",
                1 => "+20% mana",
                2 => "+10 PV max",
                _ => "Bonus"
            };
        }

        // Événements
        private void OnSkillButtonClicked(int index)
        {
            Debug.Log($"[PortraitUIGenerator] Sort {index} sélectionné");
        }

        private void OnDraftItemSelected(int index)
        {
            Debug.Log($"[PortraitUIGenerator] Item draft {index} sélectionné");
        }

        private void OnPauseButtonClicked()
        {
            Debug.Log("[PortraitUIGenerator] Pause");
        }

        private void OnOptionsButtonClicked()
        {
            Debug.Log("[PortraitUIGenerator] Options");
        }

        private void OnNextLevelButtonClicked()
        {
            Debug.Log("[PortraitUIGenerator] Niveau suivant");
        }

        private void OnReplayButtonClicked()
        {
            Debug.Log("[PortraitUIGenerator] Rejouer");
        }

        private void OnMenuButtonClicked()
        {
            Debug.Log("[PortraitUIGenerator] Menu");
        }

        private void OnRetryButtonClicked()
        {
            Debug.Log("[PortraitUIGenerator] Réessayer");
        }
    }
}