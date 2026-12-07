using System.Collections.Generic;
using UnityEngine;
using SpiritLantern.Data;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Gestionnaire principal du jeu Spirit Lantern.
    /// Gère la boucle de jeu, les tours, et l'intégration des ennemis/boss.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Configuration")]
        public LevelData CurrentLevel;
        public int CurrentScore;
        public int MovesLeft;
        public int StarsEarned;

        [Header("État")]
        public GameState State = GameState.MainMenu;
        public bool IsPlayerTurn = true;
        public bool IsResolving = false;

        [Header("Références")]
        public Board Board;
        public PlayerData Player;

        // Événements
        public System.Action<int> OnScoreChanged;
        public System.Action<int> OnMovesChanged;
        public System.Action<int> OnStarsChanged;
        public System.Action<GameState> OnStateChanged;
        public System.Action<MatchResult> OnMatchResolved;
        public System.Action<List<Vector2Int>> OnMonstersKilled;
        public System.Action OnBossDefeated;
        public System.Action OnLevelComplete;
        public System.Action OnLevelFailed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>
        /// Démarre un niveau.
        /// </summary>
        public void StartLevel(LevelData level)
        {
            CurrentLevel = level;
            CurrentScore = 0;
            MovesLeft = level.Moves;
            StarsEarned = 0;
            IsPlayerTurn = true;
            IsResolving = false;

            Board = new Board(level);
            Player = new PlayerData();

            ChangeState(GameState.Playing);
            OnScoreChanged?.Invoke(CurrentScore);
            OnMovesChanged?.Invoke(MovesLeft);

            Debug.Log($"[GameManager] Niveau {level.LevelId} démarré : {level.LevelName}");
        }

        /// <summary>
        /// Tente un coup du joueur.
        /// </summary>
        public bool TryPlayerMove(Vector2Int a, Vector2Int b)
        {
            if (!IsPlayerTurn || IsResolving || State != GameState.Playing)
                return false;

            if (!Board.TrySwap(a, b))
                return false;

            IsResolving = true;
            MovesLeft--;
            OnMovesChanged?.Invoke(MovesLeft);

            // Résout les matchs
            var results = Board.ResolveMatches();

            foreach (var result in results)
            {
                ProcessMatchResult(result);
            }

            // Applique la gravité et remplit
            Board.ApplyGravity();
            Board.FillEmpty();

            // Vérifie s'il reste des coups valides
            if (!Board.HasValidMove())
            {
                Board.Shuffle();
                Debug.Log("[GameManager] Plateau mélangé (plus de coups valides)");
            }

            IsResolving = false;

            // Vérifie les conditions de fin
            CheckLevelEnd();

            return true;
        }

        private void ProcessMatchResult(MatchResult result)
        {
            // Ajoute le score
            CurrentScore += result.Score;
            OnScoreChanged?.Invoke(CurrentScore);

            // Applique les dégâts aux monstres
            if (result.MonsterDamage.Count > 0)
            {
                var killed = Board.DamageMonsters(result.MonsterDamage);
                if (killed.Count > 0)
                {
                    OnMonstersKilled?.Invoke(killed);

                    // Vérifie si le boss est vaincu
                    foreach (var pos in killed)
                    {
                        if (Board.Tiles[pos.x, pos.y] == TileType.Boss)
                        {
                            OnBossDefeated?.Invoke();
                        }
                    }
                }
            }

            // Recharge le mana du joueur
            Player.RechargeMana(result.MatchedTiles);

            OnMatchResolved?.Invoke(result);
        }

        private void CheckLevelEnd()
        {
            // Vérifie la victoire
            bool objectiveComplete = false;

            switch (CurrentLevel.Objective)
            {
                case ObjectiveType.Score:
                    objectiveComplete = CurrentScore >= CurrentLevel.TargetScore;
                    break;
                case ObjectiveType.DefeatMonsters:
                    objectiveComplete = CountRemainingMonsters() == 0;
                    break;
                case ObjectiveType.DefeatBoss:
                    objectiveComplete = !HasBossAlive();
                    break;
            }

            if (objectiveComplete)
            {
                CalculateStars();
                ChangeState(GameState.LevelComplete);
                OnLevelComplete?.Invoke();
                return;
            }

            // Vérifie la défaite
            if (MovesLeft <= 0)
            {
                ChangeState(GameState.LevelFailed);
                OnLevelFailed?.Invoke();
            }
        }

        private int CountRemainingMonsters()
        {
            int count = 0;
            for (int x = 0; x < Board.Width; x++)
                for (int y = 0; y < Board.Height; y++)
                    if (Board.Tiles[x, y] == TileType.Monster)
                        count++;
            return count;
        }

        private bool HasBossAlive()
        {
            for (int x = 0; x < Board.Width; x++)
                for (int y = 0; y < Board.Height; y++)
                    if (Board.Tiles[x, y] == TileType.Boss)
                        return true;
            return false;
        }

        private void CalculateStars()
        {
            if (CurrentScore >= CurrentLevel.Star3Score)
                StarsEarned = 3;
            else if (CurrentScore >= CurrentLevel.Star2Score)
                StarsEarned = 2;
            else if (CurrentScore >= CurrentLevel.TargetScore)
                StarsEarned = 1;
            else
                StarsEarned = 0;

            OnStarsChanged?.Invoke(StarsEarned);
        }

        private void ChangeState(GameState newState)
        {
            State = newState;
            OnStateChanged?.Invoke(State);
        }

        /// <summary>
        /// Utilise un sort du joueur.
        /// </summary>
        public bool UseSkill(int skillIndex, Vector2Int target)
        {
            if (!Player.HasEnoughMana(skillIndex))
                return false;

            var skill = Player.GetSkill(skillIndex);
            if (skill == null)
                return false;

            // Applique l'effet du sort
            var affected = Board.ActivateSpecial(target, skill.EffectTile);

            foreach (var pos in affected)
            {
                if (Board.Tiles[pos.x, pos.y] != TileType.Barrier)
                {
                    Board.Tiles[pos.x, pos.y] = TileType.Empty;
                }
            }

            Player.ConsumeMana(skillIndex);
            Board.ApplyGravity();
            Board.FillEmpty();

            Debug.Log($"[GameManager] Sort {skill.Name} utilisé à {target}");
            return true;
        }

        /// <summary>
        /// Tour des ennemis (après le coup du joueur).
        /// </summary>
        public void EnemyTurn()
        {
            if (State != GameState.Playing)
                return;

            // Les monstres attaquent
            for (int x = 0; x < Board.Width; x++)
            {
                for (int y = 0; y < Board.Height; y++)
                {
                    if (Board.Tiles[x, y] == TileType.Monster)
                    {
                        ProcessMonsterAction(new Vector2Int(x, y));
                    }
                    else if (Board.Tiles[x, y] == TileType.Boss)
                    {
                        ProcessBossAction(new Vector2Int(x, y));
                    }
                }
            }
        }

        private void ProcessMonsterAction(Vector2Int pos)
        {
            // Comportement de base : le monstre attaque le joueur
            int damage = 1;
            Player.TakeDamage(damage);

            Debug.Log($"[GameManager] Monstre à {pos} attaque pour {damage} dégâts");
        }

        private void ProcessBossAction(Vector2Int pos)
        {
            // Comportement du boss : attaque plus forte + effet spécial
            int damage = 2;
            Player.TakeDamage(damage);

            // Le boss invoque des monstres ou applique des malus
            if (Random.value < 0.3f)
            {
                // Invoque un monstre adjacent
                var dirs = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
                foreach (var dir in dirs)
                {
                    var np = pos + dir;
                    if (Board.IsValidPosition(np) && Board.Tiles[np.x, np.y] == TileType.Empty)
                    {
                        Board.Tiles[np.x, np.y] = TileType.Monster;
                        Board.TileHP[np.x, np.y] = 5;
                        Debug.Log($"[GameManager] Boss invoque un monstre à {np}");
                        break;
                    }
                }
            }

            Debug.Log($"[GameManager] Boss à {pos} attaque pour {damage} dégâts");
        }
    }

    public enum GameState
    {
        MainMenu,
        LevelSelect,
        Playing,
        Paused,
        LevelComplete,
        LevelFailed,
        GameOver
    }

    /// <summary>
    /// Données du joueur (PV, mana, sorts, équipement).
    /// </summary>
    public class PlayerData
    {
        public int HP = 20;
        public int MaxHP = 20;
        public int Mana = 0;
        public int MaxMana = 100;
        public int Level = 1;
        public int XP = 0;
        public int Gold = 0;

        public List<SkillData> Skills = new List<SkillData>
        {
            new SkillData { Name = "Soin sacré", ManaCost = 30, EffectTile = TileType.Empty },
            new SkillData { Name = "Vritra", ManaCost = 50, EffectTile = TileType.Bomb },
            new SkillData { Name = "Double Slash", ManaCost = 40, EffectTile = TileType.LineH }
        };

        public void TakeDamage(int damage)
        {
            HP = Mathf.Max(0, HP - damage);
            if (HP <= 0)
            {
                Debug.Log("[Player] Le joueur est vaincu !");
            }
        }

        public void Heal(int amount)
        {
            HP = Mathf.Min(MaxHP, HP + amount);
        }

        public void RechargeMana(int matchedTiles)
        {
            // Le mana se recharge en créant des tuiles spéciales
            Mana = Mathf.Min(MaxMana, Mana + matchedTiles / 3);
        }

        public bool HasEnoughMana(int skillIndex)
        {
            if (skillIndex < 0 || skillIndex >= Skills.Count)
                return false;
            return Mana >= Skills[skillIndex].ManaCost;
        }

        public void ConsumeMana(int skillIndex)
        {
            if (skillIndex >= 0 && skillIndex < Skills.Count)
            {
                Mana -= Skills[skillIndex].ManaCost;
            }
        }

        public SkillData GetSkill(int index)
        {
            if (index >= 0 && index < Skills.Count)
                return Skills[index];
            return null;
        }

        public void GainXP(int amount)
        {
            XP += amount;
            int xpNeeded = Level * 100;
            if (XP >= xpNeeded)
            {
                XP -= xpNeeded;
                Level++;
                MaxHP += 2;
                HP = MaxHP;
                MaxMana += 10;
                Mana = MaxMana;
                Debug.Log($"[Player] Niveau supérieur ! Niveau {Level}");
            }
        }
    }

    public class SkillData
    {
        public string Name;
        public int ManaCost;
        public TileType EffectTile;
    }
}
