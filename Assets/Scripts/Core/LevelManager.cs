using System.Collections.Generic;
using UnityEngine;
using SpiritLantern.Data;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Gestionnaire des niveaux et de la progression.
    /// </summary>
    public class LevelManager : MonoBehaviour
    {
        public static LevelManager Instance { get; private set; }

        [Header("Niveaux")]
        public List<LevelData> Levels = new List<LevelData>();
        public int CurrentLevelIndex = 0;
        public int MaxUnlockedLevel = 1;

        [Header("Progression")]
        public int TotalScore;
        public int TotalStars;
        public int PlayerLevel = 1;
        public int PlayerXP = 0;
        public int PlayerGold = 0;

        private const string SaveKey = "SpiritLantern_Save";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadProgress();
        }

        /// <summary>
        /// Génère les 100 niveaux du jeu.
        /// </summary>
        public void GenerateLevels()
        {
            Levels.Clear();

            for (int i = 1; i <= 100; i++)
            {
                var level = new LevelData
                {
                    LevelId = i,
                    LevelName = $"Niveau {i}",
                    Width = 8,
                    Height = 8,
                    Moves = CalculateMoves(i),
                    TargetScore = CalculateTargetScore(i),
                    Star2Score = CalculateStar2Score(i),
                    Star3Score = CalculateStar3Score(i),
                    Layout = CalculateLayout(i),
                    IsBossLevel = i % 10 == 0,
                    BossHP = CalculateBossHP(i),
                    BossName = GetBossName(i),
                    XPReward = 100 + i * 10,
                    GoldReward = 50 + i * 5
                };

                // Ajoute des monstres à partir du niveau 5
                if (i >= 5)
                {
                    level.Monsters = GenerateMonsters(i);
                }

                // Objectifs variés
                level.Objective = CalculateObjective(i);
                level.ObjectiveValue = CalculateObjectiveValue(i);

                Levels.Add(level);
            }

            Debug.Log($"[LevelManager] {Levels.Count} niveaux générés");
        }

        private int CalculateMoves(int level)
        {
            // Moins de coups pour les niveaux difficiles
            int baseMoves = 30;
            if (level > 50) baseMoves = 25;
            if (level > 80) baseMoves = 20;
            return baseMoves;
        }

        private int CalculateTargetScore(int level)
        {
            return 1000 + level * 100;
        }

        private int CalculateStar2Score(int level)
        {
            return CalculateTargetScore(level) * 2;
        }

        private int CalculateStar3Score(int level)
        {
            return CalculateTargetScore(level) * 3;
        }

        private LayoutKind CalculateLayout(int level)
        {
            // Variété de layouts avec plus de diversité
            if (level % 25 == 0) return LayoutKind.Spiral; // Tous les 25 niveaux : spirale
            if (level % 20 == 0) return LayoutKind.Diamond; // Tous les 20 niveaux : diamant
            if (level % 15 == 0) return LayoutKind.Cross; // Tous les 15 niveaux : croix
            if (level % 12 == 0) return LayoutKind.CentralWell; // Tous les 12 niveaux : puits central
            if (level % 10 == 0) return LayoutKind.Pillars; // Tous les 10 niveaux : piliers
            if (level % 8 == 0) return LayoutKind.Holes; // Tous les 8 niveaux : trous
            if (level % 6 == 0) return LayoutKind.Barriers; // Tous les 6 niveaux : barrières
            return LayoutKind.Full; // Par défaut : plein
        }

        private int CalculateBossHP(int level)
        {
            return 50 + level * 10;
        }

        private string GetBossName(int level)
        {
            if (level % 30 == 0) return "MorPhi";
            if (level % 20 == 0) return "KhruBa";
            if (level % 10 == 0) return "MhoPhee";
            return "Esprit Corrompu";
        }

        private List<MonsterSpawn> GenerateMonsters(int level)
        {
            var monsters = new List<MonsterSpawn>();
            int count = Mathf.Min(level / 5, 5); // Maximum 5 monstres

            for (int i = 0; i < count; i++)
            {
                monsters.Add(new MonsterSpawn
                {
                    MonsterId = $"monster_{i}",
                    X = Random.Range(0, 8),
                    Y = Random.Range(0, 8),
                    HP = 5 + level / 2,
                    Kind = GetMonsterKind(level, i),
                    Size = GetMonsterSize(level, i)
                });
            }

            return monsters;
        }

        private MonsterSize GetMonsterSize(int level, int index)
        {
            // Petits monstres au début, plus gros plus tard
            if (level < 10) return MonsterSize.Size1x1;
            if (level < 20) return index % 2 == 0 ? MonsterSize.Size1x1 : MonsterSize.Size2x1;
            if (level < 30) return (MonsterSize)(index % 4 + 1); // 1x1, 2x2, 3x3, 2x1
            if (level < 50) return (MonsterSize)(index % 5 + 1); // + 1x2
            return (MonsterSize)(index % 7 + 1); // Toutes les tailles
        }

        private MonsterKind GetMonsterKind(int level, int index)
        {
            // Variété de monstres selon le niveau
            if (level < 10) return MonsterKind.Contagion;
            if (level < 20) return (MonsterKind)(index % 2);
            if (level < 30) return (MonsterKind)(index % 3);
            return (MonsterKind)(index % 5);
        }

        private ObjectiveType CalculateObjective(int level)
        {
            // Objectifs variés selon le niveau avec plus de diversité
            if (level % 20 == 0) return ObjectiveType.SurviveTurns; // Tous les 20 niveaux : survie
            if (level % 15 == 0) return ObjectiveType.CollectItems; // Tous les 15 niveaux : collecte
            if (level % 10 == 0) return ObjectiveType.DefeatBoss; // Tous les 10 niveaux : boss
            if (level % 8 == 0) return ObjectiveType.DefeatMonsters; // Tous les 8 niveaux : monstres
            if (level % 5 == 0) return ObjectiveType.ClearTiles; // Tous les 5 niveaux : clear tiles
            return ObjectiveType.Score; // Par défaut : score
        }

        private int CalculateObjectiveValue(int level)
        {
            if (level % 5 == 0) return 20 + level / 2; // ClearTiles
            return 0;
        }

        /// <summary>
        /// Démarre un niveau.
        /// </summary>
        public void StartLevel(int levelIndex)
        {
            if (levelIndex < 0 || levelIndex >= Levels.Count)
            {
                Debug.LogError($"[LevelManager] Niveau {levelIndex} invalide");
                return;
            }

            if (levelIndex >= MaxUnlockedLevel)
            {
                Debug.LogWarning($"[LevelManager] Niveau {levelIndex} verrouillé");
                return;
            }

            CurrentLevelIndex = levelIndex;
            var level = Levels[levelIndex];

            // Vérifie les mécaniques du niveau et affiche les tutoriels appropriés
            if (TutorialManager.Instance != null)
            {
                TutorialManager.Instance.CheckLevelMechanics(level);
            }

            GameManager.Instance.StartLevel(level);
        }

        /// <summary>
        /// Termine un niveau avec succès.
        /// </summary>
        public void CompleteLevel(int score, int stars)
        {
            TotalScore += score;
            TotalStars += stars;

            var level = Levels[CurrentLevelIndex];
            PlayerGold += level.GoldReward;
            AddXP(level.XPReward);

            // Débloque le niveau suivant
            if (CurrentLevelIndex + 1 >= MaxUnlockedLevel && CurrentLevelIndex + 1 < Levels.Count)
            {
                MaxUnlockedLevel = CurrentLevelIndex + 2;
            }

            SaveProgress();
        }

        private void AddXP(int amount)
        {
            PlayerXP += amount;
            int xpNeeded = PlayerLevel * 100;

            while (PlayerXP >= xpNeeded)
            {
                PlayerXP -= xpNeeded;
                PlayerLevel++;
                xpNeeded = PlayerLevel * 100;

                Debug.Log($"[LevelManager] Niveau joueur supérieur : {PlayerLevel}");
            }
        }

        /// <summary>
        /// Sauvegarde la progression.
        /// </summary>
        public void SaveProgress()
        {
            var saveData = new SaveData
            {
                MaxUnlockedLevel = MaxUnlockedLevel,
                TotalScore = TotalScore,
                TotalStars = TotalStars,
                PlayerLevel = PlayerLevel,
                PlayerXP = PlayerXP,
                PlayerGold = PlayerGold
            };

            string json = JsonUtility.ToJson(saveData);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Charge la progression.
        /// </summary>
        public void LoadProgress()
        {
            if (PlayerPrefs.HasKey(SaveKey))
            {
                string json = PlayerPrefs.GetString(SaveKey);
                var saveData = JsonUtility.FromJson<SaveData>(json);

                MaxUnlockedLevel = saveData.MaxUnlockedLevel;
                TotalScore = saveData.TotalScore;
                TotalStars = saveData.TotalStars;
                PlayerLevel = saveData.PlayerLevel;
                PlayerXP = saveData.PlayerXP;
                PlayerGold = saveData.PlayerGold;

                Debug.Log($"[LevelManager] Progression chargée : niveau {MaxUnlockedLevel}");
            }
            else
            {
                GenerateLevels();
            }
        }

        /// <summary>
        /// Réinitialise la progression.
        /// </summary>
        public void ResetProgress()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            MaxUnlockedLevel = 1;
            TotalScore = 0;
            TotalStars = 0;
            PlayerLevel = 1;
            PlayerXP = 0;
            PlayerGold = 0;
            GenerateLevels();
        }
    }

    [System.Serializable]
    public class SaveData
    {
        public int MaxUnlockedLevel;
        public int TotalScore;
        public int TotalStars;
        public int PlayerLevel;
        public int PlayerXP;
        public int PlayerGold;
    }
}
