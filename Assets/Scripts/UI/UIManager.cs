using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SpiritLantern.Core;

namespace SpiritLantern.UI
{
    /// <summary>
    /// Gestionnaire de l'interface utilisateur avec design AAA.
    /// </summary>
    public class UIManager : MonoBehaviour
    {
        [Header("HUD")]
        public TextMeshProUGUI ScoreText;
        public TextMeshProUGUI MovesText;
        public TextMeshProUGUI LevelText;
        public TextMeshProUGUI ObjectiveText;
        public Image HPBar;
        public Image ManaBar;
        public TextMeshProUGUI HPText;
        public TextMeshProUGUI ManaText;

        [Header("Étoiles")]
        public Image[] StarImages;
        public Sprite StarFilled;
        public Sprite StarEmpty;

        [Header("Sorts")]
        public Button[] SkillButtons;
        public Image[] SkillCooldowns;
        public TextMeshProUGUI[] SkillCosts;

        [Header("Panneaux")]
        public GameObject PausePanel;
        public GameObject LevelCompletePanel;
        public GameObject LevelFailedPanel;
        public GameObject DraftPanel;

        [Header("Level Complete")]
        public TextMeshProUGUI FinalScoreText;
        public TextMeshProUGUI XPGainedText;
        public TextMeshProUGUI GoldGainedText;
        public Button NextLevelButton;
        public Button ReplayButton;
        public Button MenuButton;

        [Header("Draft")]
        public Button[] DraftButtons;
        public TextMeshProUGUI[] DraftNames;
        public TextMeshProUGUI[] DraftDescriptions;
        public Image[] DraftRarities;

        [Header("Animations")]
        public float ScorePunchScale = 1.2f;
        public float ScorePunchDuration = 0.2f;

        private void Start()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnScoreChanged += UpdateScore;
                GameManager.Instance.OnMovesChanged += UpdateMoves;
                GameManager.Instance.OnStarsChanged += UpdateStars;
                GameManager.Instance.OnStateChanged += OnGameStateChanged;
                GameManager.Instance.OnLevelComplete += ShowLevelComplete;
                GameManager.Instance.OnLevelFailed += ShowLevelFailed;
            }

            UpdateScore(0);
            UpdateMoves(0);
        }

        private void UpdateScore(int score)
        {
            if (ScoreText != null)
            {
                ScoreText.text = $"SCORE\n{score:N0}";
                StartCoroutine(PunchText(ScoreText));
            }
        }

        private void UpdateMoves(int moves)
        {
            if (MovesText != null)
            {
                MovesText.text = $"COUPS\n{moves}";

                // Change la couleur si peu de coups restants
                if (moves <= 5)
                    MovesText.color = Color.red;
                else if (moves <= 10)
                    MovesText.color = Color.yellow;
                else
                    MovesText.color = Color.white;
            }
        }

        private void UpdateStars(int stars)
        {
            for (int i = 0; i < StarImages.Length; i++)
            {
                if (StarImages[i] != null)
                {
                    StarImages[i].sprite = i < stars ? StarFilled : StarEmpty;

                    // Animation d'apparition des étoiles
                    if (i < stars)
                    {
                        StartCoroutine(AnimateStar(StarImages[i]));
                    }
                }
            }
        }

        private void UpdateHP(int current, int max)
        {
            if (HPBar != null)
                HPBar.fillAmount = (float)current / max;

            if (HPText != null)
                HPText.text = $"{current}/{max}";
        }

        private void UpdateMana(int current, int max)
        {
            if (ManaBar != null)
                ManaBar.fillAmount = (float)current / max;

            if (ManaText != null)
                ManaText.text = $"{current}/{max}";

            // Met à jour les boutons de sorts
            UpdateSkillButtons(current);
        }

        private void UpdateSkillButtons(int currentMana)
        {
            for (int i = 0; i < SkillButtons.Length; i++)
            {
                if (SkillButtons[i] != null)
                {
                    var skill = GameManager.Instance.Player.GetSkill(i);
                    if (skill != null)
                    {
                        bool canUse = currentMana >= skill.ManaCost;
                        SkillButtons[i].interactable = canUse;

                        if (SkillCosts[i] != null)
                            SkillCosts[i].text = skill.ManaCost.ToString();

                        // Grise le bouton si pas assez de mana
                        var colors = SkillButtons[i].colors;
                        colors.normalColor = canUse ? Color.white : Color.gray;
                        SkillButtons[i].colors = colors;
                    }
                }
            }
        }

        private void OnGameStateChanged(GameState state)
        {
            switch (state)
            {
                case GameState.Playing:
                    HideAllPanels();
                    break;
                case GameState.Paused:
                    if (PausePanel != null)
                        PausePanel.SetActive(true);
                    break;
                case GameState.LevelComplete:
                    if (LevelCompletePanel != null)
                        LevelCompletePanel.SetActive(true);
                    break;
                case GameState.LevelFailed:
                    if (LevelFailedPanel != null)
                        LevelFailedPanel.SetActive(true);
                    break;
            }
        }

        private void HideAllPanels()
        {
            if (PausePanel != null) PausePanel.SetActive(false);
            if (LevelCompletePanel != null) LevelCompletePanel.SetActive(false);
            if (LevelFailedPanel != null) LevelFailedPanel.SetActive(false);
            if (DraftPanel != null) DraftPanel.SetActive(false);
        }

        private void ShowLevelComplete()
        {
            if (FinalScoreText != null)
                FinalScoreText.text = $"SCORE FINAL\n{GameManager.Instance.CurrentScore:N0}";

            if (XPGainedText != null)
                XPGainedText.text = $"+{GameManager.Instance.CurrentLevel.XPReward} XP";

            if (GoldGainedText != null)
                GoldGainedText.text = $"+{GameManager.Instance.CurrentLevel.GoldReward} OR";

            // Affiche le draft après un délai
            Invoke(nameof(ShowDraft), 1.5f);
        }

        private void ShowLevelFailed()
        {
            Debug.Log("[UIManager] Niveau échoué");
        }

        private void ShowDraft()
        {
            if (DraftPanel != null)
            {
                DraftPanel.SetActive(true);

                // Génère 3 items aléatoires pour le draft
                var items = GenerateDraftItems();
                for (int i = 0; i < DraftButtons.Length && i < items.Count; i++)
                {
                    var item = items[i];

                    if (DraftNames[i] != null)
                        DraftNames[i].text = item.Name;

                    if (DraftDescriptions[i] != null)
                        DraftDescriptions[i].text = item.Description;

                    if (DraftRarities[i] != null)
                        DraftRarities[i].color = GetRarityColor(item.Rarity);

                    int index = i;
                    DraftButtons[i].onClick.RemoveAllListeners();
                    DraftButtons[i].onClick.AddListener(() => SelectDraftItem(index));
                }
            }
        }

        private System.Collections.Generic.List<DraftItem> GenerateDraftItems()
        {
            // Génère 3 items aléatoires avec différentes raretés
            var items = new System.Collections.Generic.List<DraftItem>
            {
                new DraftItem { Name = "Épée Runique", Description = "+15% dégâts", Rarity = ItemRarity.Rare },
                new DraftItem { Name = "Amulette Spirituelle", Description = "+20% mana", Rarity = ItemRarity.Epic },
                new DraftItem { Name = "Robe de Moine", Description = "+10 PV max", Rarity = ItemRarity.Common }
            };
            return items;
        }

        private Color GetRarityColor(ItemRarity rarity)
        {
            return rarity switch
            {
                ItemRarity.Common => Color.gray,
                ItemRarity.Uncommon => Color.green,
                ItemRarity.Rare => Color.blue,
                ItemRarity.Epic => Color.magenta,
                ItemRarity.Legendary => Color.yellow,
                ItemRarity.Runic => Color.cyan,
                _ => Color.white
            };
        }

        private void SelectDraftItem(int index)
        {
            Debug.Log($"[UIManager] Item draft {index} sélectionné");
            if (DraftPanel != null)
                DraftPanel.SetActive(false);
        }

        private System.Collections.IEnumerator PunchText(TextMeshProUGUI text)
        {
            Vector3 originalScale = text.transform.localScale;
            float elapsed = 0;

            while (elapsed < ScorePunchDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / ScorePunchDuration;
                float scale = 1f + (ScorePunchScale - 1f) * Mathf.Sin(t * Mathf.PI);
                text.transform.localScale = originalScale * scale;
                yield return null;
            }

            text.transform.localScale = originalScale;
        }

        private System.Collections.IEnumerator AnimateStar(Image star)
        {
            star.transform.localScale = Vector3.zero;
            float elapsed = 0;

            while (elapsed < 0.3f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.3f;
                // Ease out back
                float scale = 1f + 2.70158f * Mathf.Pow(t - 1, 3) + 1.70158f * Mathf.Pow(t - 1, 2);
                star.transform.localScale = Vector3.one * scale;
                yield return null;
            }

            star.transform.localScale = Vector3.one;
        }

        public void OnSkillButtonClicked(int skillIndex)
        {
            // Active le mode de visée pour le sort
            Debug.Log($"[UIManager] Sort {skillIndex} sélectionné");
        }

        public void OnPauseButtonClicked()
        {
            if (GameManager.Instance.State == GameState.Playing)
            {
                Time.timeScale = 0;
                GameManager.Instance.State = GameState.Paused;
            }
        }

        public void OnResumeButtonClicked()
        {
            Time.timeScale = 1;
            GameManager.Instance.State = GameState.Playing;
        }

        public void OnNextLevelButtonClicked()
        {
            Time.timeScale = 1;
            // Charge le niveau suivant
            Debug.Log("[UIManager] Niveau suivant");
        }

        public void OnReplayButtonClicked()
        {
            Time.timeScale = 1;
            GameManager.Instance.StartLevel(GameManager.Instance.CurrentLevel);
        }

        public void OnMenuButtonClicked()
        {
            Time.timeScale = 1;
            // Retour au menu principal
            Debug.Log("[UIManager] Menu principal");
        }
    }

    public class DraftItem
    {
        public string Name;
        public string Description;
        public ItemRarity Rarity;
    }

    public enum ItemRarity
    {
        Common,
        Uncommon,
        Rare,
        Epic,
        Legendary,
        Runic
    }
}
