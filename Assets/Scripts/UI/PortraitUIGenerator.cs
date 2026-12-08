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

        private void OnBackClicked()
        {
            Debug.Log("[UI] Retour à la carte");
            var levelMap = FindObjectOfType<LevelMapManager>();
            if (levelMap != null)
            {
                levelMap.ShowMap();
            }
        }

        private void OnPauseClicked()
        {
            Debug.Log("[UI] Pause");
            OnPauseButtonClicked();
        }

        private void CreateHUDPanel()
        {
            var hudPanel = CreatePanel("HUDPanel", MainCanvas.transform);
            var rect = hudPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 1);
            rect.anchorMax = new Vector2(1, 1);
            rect.pivot = new Vector2(0.5f, 1);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0, 180);

            // Flèche retour (gauche)
            var backGo = new GameObject("BackButton");
            backGo.transform.SetParent(hudPanel.transform, false);
            var backRect = backGo.AddComponent<RectTransform>();
            backRect.anchorMin = new Vector2(0.01f, 0.6f);
            backRect.anchorMax = new Vector2(0.12f, 0.95f);
            backRect.sizeDelta = Vector2.zero;
            var backImg = backGo.AddComponent<Image>();
            backImg.color = new Color(0f, 0f, 0f, 0.5f);
            var backBtn = backGo.AddComponent<Button>();
            backBtn.targetGraphic = backImg;
            backBtn.onClick.AddListener(() => OnBackClicked());
            var backText = CreateText("Text", backGo.transform, "<", 40, TextAnchor.MiddleCenter);
            var backTextRect = backText.GetComponent<RectTransform>();
            backTextRect.anchorMin = Vector2.zero;
            backTextRect.anchorMax = Vector2.one;
            backTextRect.sizeDelta = Vector2.zero;

            // COUPS (gauche)
            var movesText = CreateText("MovesText", hudPanel.transform, "COUPS\n20", 48, TextAnchor.MiddleCenter);
            var movesRect = movesText.GetComponent<RectTransform>();
            movesRect.anchorMin = new Vector2(0.05f, 0.1f);
            movesRect.anchorMax = new Vector2(0.3f, 0.55f);
            movesRect.anchoredPosition = Vector2.zero;
            movesRect.sizeDelta = Vector2.zero;

            // OBJECTIF (centre) — style parchemin
            var objPanel = CreatePanel("ObjectifPanel", hudPanel.transform);
            var objRect = objPanel.GetComponent<RectTransform>();
            objRect.anchorMin = new Vector2(0.3f, 0.05f);
            objRect.anchorMax = new Vector2(0.7f, 0.95f);
            objRect.anchoredPosition = Vector2.zero;
            objRect.sizeDelta = Vector2.zero;
            var objImg = objPanel.AddComponent<Image>();
            objImg.color = new Color(0.85f, 0.75f, 0.55f, 0.9f); // Parchemin

            var objText = CreateText("ObjectifText", objPanel.transform, "OBJECTIF\n0 / 4400", 36, TextAnchor.MiddleCenter);
            var objTextRect = objText.GetComponent<RectTransform>();
            objTextRect.anchorMin = new Vector2(0f, 0.3f);
            objTextRect.anchorMax = new Vector2(1f, 0.9f);
            objTextRect.anchoredPosition = Vector2.zero;
            objTextRect.sizeDelta = Vector2.zero;
            objText.color = new Color(0.3f, 0.2f, 0.1f, 1f); // Brun foncé

            var dallesText = CreateText("DallesText", objPanel.transform, "1 dalles", 24, TextAnchor.MiddleCenter);
            var dallesRect = dallesText.GetComponent<RectTransform>();
            dallesRect.anchorMin = new Vector2(0f, 0.05f);
            dallesRect.anchorMax = new Vector2(1f, 0.3f);
            dallesRect.anchoredPosition = Vector2.zero;
            dallesRect.sizeDelta = Vector2.zero;
            dallesText.color = new Color(0.4f, 0.3f, 0.2f, 1f);

            // NIVEAU (droite)
            var levelText = CreateText("LevelText", hudPanel.transform, "NIVEAU\n1", 48, TextAnchor.MiddleCenter);
            var levelRect = levelText.GetComponent<RectTransform>();
            levelRect.anchorMin = new Vector2(0.7f, 0.1f);
            levelRect.anchorMax = new Vector2(0.95f, 0.55f);
            levelRect.anchoredPosition = Vector2.zero;
            levelRect.sizeDelta = Vector2.zero;

            // Bouton PAUSE (droite)
            var pauseGo = new GameObject("PauseButton");
            pauseGo.transform.SetParent(hudPanel.transform, false);
            var pauseRect = pauseGo.AddComponent<RectTransform>();
            pauseRect.anchorMin = new Vector2(0.88f, 0.6f);
            pauseRect.anchorMax = new Vector2(0.99f, 0.95f);
            pauseRect.sizeDelta = Vector2.zero;
            var pauseImg = pauseGo.AddComponent<Image>();
            pauseImg.color = new Color(0f, 0f, 0f, 0.5f);
            var pauseBtn = pauseGo.AddComponent<Button>();
            pauseBtn.targetGraphic = pauseImg;
            pauseBtn.onClick.AddListener(() => OnPauseClicked());
            var pauseText = CreateText("Text", pauseGo.transform, "||", 30, TextAnchor.MiddleCenter);
            var pauseTextRect = pauseText.GetComponent<RectTransform>();
            pauseTextRect.anchorMin = Vector2.zero;
            pauseTextRect.anchorMax = Vector2.one;
            pauseTextRect.sizeDelta = Vector2.zero;
        }

        private void CreateSkillPanel()
        {
            var skillPanel = CreatePanel("SkillPanel", MainCanvas.transform);
            var rect = skillPanel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0, 0);
            rect.anchorMax = new Vector2(1, 0);
            rect.pivot = new Vector2(0.5f, 0);
            rect.anchoredPosition = Vector2.zero;
            rect.sizeDelta = new Vector2(0, 200);

            // === HUD bas style APK original ===

            // Mana (barre bleue) — centre
            var manaBar = CreateBar("ManaBar", skillPanel.transform, new Color(0.2f, 0.6f, 1f));
            var manaRect = manaBar.GetComponent<RectTransform>();
            manaRect.anchorMin = new Vector2(0.2f, 0.75f);
            manaRect.anchorMax = new Vector2(0.8f, 0.9f);
            manaRect.anchoredPosition = Vector2.zero;
            manaRect.sizeDelta = Vector2.zero;
            var manaText = CreateText("ManaText", skillPanel.transform, "Mana 3/10", 20, TextAnchor.MiddleCenter);
            var manaTextRect = manaText.GetComponent<RectTransform>();
            manaTextRect.anchorMin = new Vector2(0.2f, 0.75f);
            manaTextRect.anchorMax = new Vector2(0.8f, 0.9f);
            manaTextRect.anchoredPosition = Vector2.zero;
            manaTextRect.sizeDelta = Vector2.zero;

            // XP (barre) — centre
            var xpBar = CreateBar("XPBar", skillPanel.transform, new Color(0.8f, 0.8f, 0.3f));
            var xpRect = xpBar.GetComponent<RectTransform>();
            xpRect.anchorMin = new Vector2(0.2f, 0.55f);
            xpRect.anchorMax = new Vector2(0.8f, 0.7f);
            xpRect.anchoredPosition = Vector2.zero;
            xpRect.sizeDelta = Vector2.zero;
            var xpText = CreateText("XPText", skillPanel.transform, "XP 0/160", 20, TextAnchor.MiddleCenter);
            var xpTextRect = xpText.GetComponent<RectTransform>();
            xpTextRect.anchorMin = new Vector2(0.2f, 0.55f);
            xpTextRect.anchorMax = new Vector2(0.8f, 0.7f);
            xpTextRect.anchoredPosition = Vector2.zero;
            xpTextRect.sizeDelta = Vector2.zero;

            // MOR PHI (gauche) — portrait + vie
            var portraitGo = new GameObject("MorPhiPortrait");
            portraitGo.transform.SetParent(skillPanel.transform, false);
            var portraitRect = portraitGo.AddComponent<RectTransform>();
            portraitRect.anchorMin = new Vector2(0.02f, 0.1f);
            portraitRect.anchorMax = new Vector2(0.28f, 0.5f);
            portraitRect.sizeDelta = Vector2.zero;
            var portraitImg = portraitGo.AddComponent<Image>();
            portraitImg.color = new Color(0.1f, 0.1f, 0.15f, 1f); // Fond sombre

            var portraitText = CreateText("Text", portraitGo.transform, "MOR PHI\n20+0", 22, TextAnchor.MiddleCenter);
            var portraitTextRect = portraitText.GetComponent<RectTransform>();
            portraitTextRect.anchorMin = Vector2.zero;
            portraitTextRect.anchorMax = Vector2.one;
            portraitTextRect.sizeDelta = Vector2.zero;

            // Boutons SAC / ÉQUIP. / TALENTS (droite)
            string[] btnNames = { "SAC", "ÉQUIP.", "TALENTS" };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var btnGo = new GameObject($"Btn_{btnNames[i]}");
                btnGo.transform.SetParent(skillPanel.transform, false);
                var btnRect = btnGo.AddComponent<RectTransform>();
                btnRect.anchorMin = new Vector2(0.72f, 0.1f + i * 0.3f);
                btnRect.anchorMax = new Vector2(0.98f, 0.38f + i * 0.3f);
                btnRect.sizeDelta = Vector2.zero;
                var btnImg = btnGo.AddComponent<Image>();
                btnImg.color = new Color(0.25f, 0.2f, 0.15f, 0.9f); // Brun bois

                var btn = btnGo.AddComponent<Button>();
                btn.targetGraphic = btnImg;
                btn.onClick.AddListener(() => Debug.Log($"[HUD] {btnNames[idx]} cliqué"));

                var btnText = CreateText("Text", btnGo.transform, btnNames[i], 20, TextAnchor.MiddleCenter);
                var btnTextRect = btnText.GetComponent<RectTransform>();
                btnTextRect.anchorMin = Vector2.zero;
                btnTextRect.anchorMax = Vector2.one;
                btnTextRect.sizeDelta = Vector2.zero;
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
            // Ne crée pas de MenuPanel séparé — PAUSE/OPTIONS sont dans le HUD haut (APK original)
            // Le MenuPanel causait une superposition avec SAC/ÉQUIP./TALENTS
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