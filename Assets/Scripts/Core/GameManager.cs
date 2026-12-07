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

            // Initialise l'affichage du plateau
            var boardView = FindObjectOfType<SpiritLantern.UI.BoardView>();
            if (boardView != null)
            {
                boardView.Initialize(Board);
            }
            else
            {
                Debug.LogWarning("[GameManager] BoardView non trouvé dans la scène");
            }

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

            // Incrémente le compteur de tours survécus
            IncrementTurnsSurvived();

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
                case ObjectiveType.ClearTiles:
                    objectiveComplete = CountClearedTiles() >= CurrentLevel.ObjectiveValue;
                    break;
                case ObjectiveType.DefeatMonsters:
                    objectiveComplete = CountRemainingMonsters() == 0;
                    break;
                case ObjectiveType.DefeatBoss:
                    objectiveComplete = !HasBossAlive();
                    break;
                case ObjectiveType.CollectItems:
                    objectiveComplete = CountCollectedItems() >= CurrentLevel.ObjectiveValue;
                    break;
                case ObjectiveType.SurviveTurns:
                    objectiveComplete = TurnsSurvived >= CurrentLevel.ObjectiveValue;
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

        private int CountClearedTiles()
        {
            // Compte les tuiles détruites du type objectif
            int count = 0;
            for (int x = 0; x < Board.Width; x++)
            {
                for (int y = 0; y < Board.Height; y++)
                {
                    if (Board.Tiles[x, y] == TileType.Empty)
                    {
                        // On pourrait ajouter un compteur par type de tuile
                        count++;
                    }
                }
            }
            return count;
        }

        private int CountCollectedItems()
        {
            // Compte les items collectés (à implémenter avec un système d'items)
            return Player.Level; // Placeholder
        }

        public int TurnsSurvived { get; private set; }

        private void IncrementTurnsSurvived()
        {
            TurnsSurvived++;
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

            // Applique l'effet du sort selon son type
            switch (skill.Kind)
            {
                case SkillKind.SoinSacre:
                    Player.Heal(10);
                    Debug.Log($"[GameManager] Soin sacré : +10 PV");
                    break;

                case SkillKind.Vritra:
                    // Attaque puissante sur une zone
                    var vritraAffected = Board.ActivateSpecial(target, TileType.Bomb);
                    ApplyDamageToTiles(vritraAffected);
                    Debug.Log($"[GameManager] Vritra : attaque puissante à {target}");
                    break;

                case SkillKind.DoubleSlash:
                    // Attaque en ligne
                    var slashAffected = Board.ActivateSpecial(target, TileType.LineH);
                    ApplyDamageToTiles(slashAffected);
                    Debug.Log($"[GameManager] Double Slash : attaque en ligne à {target}");
                    break;

                case SkillKind.Incineration:
                    // Brûle une zone (dégâts sur la durée)
                    var incinAffected = Board.ActivateSpecial(target, TileType.Bomb);
                    ApplyDamageToTiles(incinAffected);
                    ApplyBurnEffect(target);
                    Debug.Log($"[GameManager] Incinération : brûlure à {target}");
                    break;

                case SkillKind.Cataclysme:
                    // Attaque en croix
                    var catAffected = GetCrossArea(target);
                    ApplyDamageToTiles(catAffected);
                    Debug.Log($"[GameManager] Cataclysme : attaque en croix à {target}");
                    break;

                case SkillKind.ArmeeDeFlammes:
                    // Attaque en chaîne
                    var chainAffected = GetChainArea(target);
                    ApplyDamageToTiles(chainAffected);
                    Debug.Log($"[GameManager] Armée de flammes : attaque en chaîne à {target}");
                    break;

                case SkillKind.PluieDExplosions:
                    // Attaque aléatoire multiple
                    for (int i = 0; i < 5; i++)
                    {
                        var randomTarget = new Vector2Int(Random.Range(0, Board.Width), Random.Range(0, Board.Height));
                        var expAffected = Board.ActivateSpecial(randomTarget, TileType.Bomb);
                        ApplyDamageToTiles(expAffected);
                    }
                    Debug.Log($"[GameManager] Pluie d'explosions : 5 explosions aléatoires");
                    break;

                case SkillKind.PurificationTotale:
                    // Nettoie le plateau (détruit toutes les gemmes)
                    for (int x = 0; x < Board.Width; x++)
                    {
                        for (int y = 0; y < Board.Height; y++)
                        {
                            if (Board.Tiles[x, y] != TileType.Barrier && Board.Tiles[x, y] != TileType.Monster && Board.Tiles[x, y] != TileType.Boss)
                            {
                                Board.Tiles[x, y] = TileType.Empty;
                            }
                        }
                    }
                    Debug.Log($"[GameManager] Purification totale : plateau nettoyé");
                    break;

                case SkillKind.Invocation:
                    // Invoque des alliés (transforme des gemmes en spéciales)
                    for (int i = 0; i < 3; i++)
                    {
                        var randomTarget = new Vector2Int(Random.Range(0, Board.Width), Random.Range(0, Board.Height));
                        if (Board.Tiles[randomTarget.x, randomTarget.y] == TileType.Empty)
                        {
                            Board.Tiles[randomTarget.x, randomTarget.y] = TileType.Bomb;
                        }
                    }
                    Debug.Log($"[GameManager] Invocation : 3 chasseuses invoquées");
                    break;

                case SkillKind.GrandeAumone:
                    // XP x2
                    Player.GainXP(100);
                    Debug.Log($"[GameManager] Grande aumône : +100 XP");
                    break;
            }

            Player.ConsumeMana(skillIndex);
            Board.ApplyGravity();
            Board.FillEmpty();

            Debug.Log($"[GameManager] Sort {skill.Name} utilisé à {target}");
            return true;
        }

        private void ApplyDamageToTiles(List<Vector2Int> tiles)
        {
            foreach (var pos in tiles)
            {
                if (Board.Tiles[pos.x, pos.y] != TileType.Barrier)
                {
                    Board.Tiles[pos.x, pos.y] = TileType.Empty;
                }
            }
        }

        private void ApplyBurnEffect(Vector2Int target)
        {
            // Applique un effet de brûlure (à implémenter avec un système de DoT)
            Debug.Log($"[GameManager] Effet de brûlure appliqué à {target}");
        }

        private List<Vector2Int> GetCrossArea(Vector2Int center)
        {
            var area = new List<Vector2Int>();
            
            // Ligne horizontale
            for (int x = 0; x < Board.Width; x++)
            {
                if (Board.IsValidPosition(new Vector2Int(x, center.y)))
                    area.Add(new Vector2Int(x, center.y));
            }
            
            // Ligne verticale
            for (int y = 0; y < Board.Height; y++)
            {
                if (Board.IsValidPosition(new Vector2Int(center.x, y)))
                    area.Add(new Vector2Int(center.x, y));
            }
            
            return area;
        }

        private List<Vector2Int> GetChainArea(Vector2Int start)
        {
            var area = new List<Vector2Int>();
            var current = start;
            
            // Chaîne de 5 cases dans une direction aléatoire
            var dirs = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
            var dir = dirs[Random.Range(0, 4)];
            
            for (int i = 0; i < 5; i++)
            {
                if (Board.IsValidPosition(current))
                {
                    area.Add(current);
                    current += dir;
                }
            }
            
            return area;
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
            // Trouve le monstre à cette position
            var monster = Board.Monsters.Find(m => m.ContainsCell(pos));
            if (monster == null || !monster.IsAlive)
                return;

            // Comportement selon le type de monstre
            int damage = 1;
            switch (monster.Kind)
            {
                case MonsterKind.Contagion:
                    // Propage des malus : transforme des gemmes adjacentes en obstacles
                    SpreadContagion(monster);
                    damage = 1;
                    break;

                case MonsterKind.Gloutonnerie:
                    // Mange une tuile spéciale si présente
                    EatSpecialTile(monster);
                    damage = 1;
                    break;

                case MonsterKind.Entrave:
                    // Bloque une colonne : ajoute des barrières temporaires
                    BlockColumn(monster);
                    damage = 1;
                    break;

                case MonsterKind.Malediction:
                    // Réduit les dégâts du prochain match
                    ApplyMalediction(monster);
                    damage = 1;
                    break;

                case MonsterKind.Sanglot:
                    // Vole un coup au joueur
                    StealMove(monster);
                    damage = 0; // Pas de dégâts directs
                    break;
            }

            Player.TakeDamage(damage);
            Debug.Log($"[GameManager] {monster.Kind} à {pos} attaque pour {damage} dégâts");
        }

        private void ProcessBossAction(Vector2Int pos)
        {
            // Trouve le boss à cette position
            var boss = Board.Monsters.Find(m => m.ContainsCell(pos) && m.IsBoss);
            if (boss == null || !boss.IsAlive)
                return;

            // Comportement du boss selon son type
            int damage = 2;
            switch (boss.Kind)
            {
                case MonsterKind.MorPhi:
                    // Fantôme thaï : attaque en zone + peur
                    AreaAttack(boss);
                    damage = 2;
                    break;

                case MonsterKind.KhruBa:
                    // Moine thaï : soin des monstres + malédiction
                    HealMonsters(boss);
                    ApplyMalediction(boss);
                    damage = 1;
                    break;

                case MonsterKind.MhoPhee:
                    // Esprit thaï : invocation + attaque rapide
                    SummonMinions(boss);
                    damage = 3;
                    break;
            }

            Player.TakeDamage(damage);
            Debug.Log($"[GameManager] Boss {boss.Kind} à {pos} attaque pour {damage} dégâts");
        }

        private void SpreadContagion(MonsterEntity monster)
        {
            // Propage la contagion : transforme une gemme adjacente en obstacle
            foreach (var cell in monster.OccupiedCells)
            {
                var dirs = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
                foreach (var dir in dirs)
                {
                    var np = cell + dir;
                    if (Board.IsValidPosition(np) && TileColors.IsGem(Board.Tiles[np.x, np.y]))
                    {
                        if (Random.value < 0.3f)
                        {
                            Board.Tiles[np.x, np.y] = TileType.Stone;
                            Board.TileHP[np.x, np.y] = 2;
                            Debug.Log($"[GameManager] Contagion transforme {np} en pierre");
                            return;
                        }
                    }
                }
            }
        }

        private void EatSpecialTile(MonsterEntity monster)
        {
            // Mange une tuile spéciale adjacente
            foreach (var cell in monster.OccupiedCells)
            {
                var dirs = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
                foreach (var dir in dirs)
                {
                    var np = cell + dir;
                    if (Board.IsValidPosition(np) && TileColors.IsSpecial(Board.Tiles[np.x, np.y]))
                    {
                        Board.Tiles[np.x, np.y] = TileType.Empty;
                        Debug.Log($"[GameManager] Gloutonnerie mange la spéciale à {np}");
                        return;
                    }
                }
            }
        }

        private void BlockColumn(MonsterEntity monster)
        {
            // Bloque une colonne aléatoire
            int column = Random.Range(0, Board.Width);
            for (int y = 0; y < Board.Height; y++)
            {
                if (Board.Tiles[column, y] == TileType.Empty)
                {
                    Board.Tiles[column, y] = TileType.Barrier;
                    Debug.Log($"[GameManager] Entrave bloque la colonne {column}");
                    break;
                }
            }
        }

        private void ApplyMalediction(MonsterEntity monster)
        {
            // Réduit les dégâts du prochain match (à implémenter avec un debuff)
            Debug.Log($"[GameManager] Malédiction appliquée par {monster.Kind}");
        }

        private void StealMove(MonsterEntity monster)
        {
            // Vole un coup au joueur
            MovesLeft = Mathf.Max(0, MovesLeft - 1);
            OnMovesChanged?.Invoke(MovesLeft);
            Debug.Log($"[GameManager] Sanglot vole 1 coup (reste {MovesLeft})");
        }

        private void AreaAttack(MonsterEntity boss)
        {
            // Attaque en zone : détruit des gemmes autour du boss
            foreach (var cell in boss.OccupiedCells)
            {
                var dirs = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
                foreach (var dir in dirs)
                {
                    var np = cell + dir;
                    if (Board.IsValidPosition(np) && TileColors.IsGem(Board.Tiles[np.x, np.y]))
                    {
                        Board.Tiles[np.x, np.y] = TileType.Empty;
                    }
                }
            }
            Debug.Log($"[GameManager] Attaque en zone du boss");
        }

        private void HealMonsters(MonsterEntity boss)
        {
            // Soigne les autres monstres
            foreach (var monster in Board.Monsters)
            {
                if (monster != boss && monster.IsAlive)
                {
                    monster.HP = Mathf.Min(monster.MaxHP, monster.HP + 2);
                }
            }
            Debug.Log($"[GameManager] Boss soigne les monstres");
        }

        private void SummonMinions(MonsterEntity boss)
        {
            // Invoque des petits monstres autour du boss
            int summoned = 0;
            foreach (var cell in boss.OccupiedCells)
            {
                var dirs = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
                foreach (var dir in dirs)
                {
                    var np = cell + dir;
                    if (Board.IsValidPosition(np) && Board.Tiles[np.x, np.y] == TileType.Empty)
                    {
                        Board.Tiles[np.x, np.y] = TileType.Monster;
                        Board.TileHP[np.x, np.y] = 3;
                        summoned++;
                        if (summoned >= 2) return;
                    }
                }
            }
            Debug.Log($"[GameManager] Boss invoque {summoned} monstres");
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
            new SkillData { Name = "Soin sacré", ManaCost = 30, EffectTile = TileType.Empty, Kind = SkillKind.SoinSacre },
            new SkillData { Name = "Vritra", ManaCost = 50, EffectTile = TileType.Bomb, Kind = SkillKind.Vritra },
            new SkillData { Name = "Double Slash", ManaCost = 40, EffectTile = TileType.LineH, Kind = SkillKind.DoubleSlash },
            new SkillData { Name = "Incinération", ManaCost = 45, EffectTile = TileType.Bomb, Kind = SkillKind.Incineration },
            new SkillData { Name = "Cataclysme", ManaCost = 60, EffectTile = TileType.Bomb, Kind = SkillKind.Cataclysme },
            new SkillData { Name = "Armée de flammes", ManaCost = 55, EffectTile = TileType.Bomb, Kind = SkillKind.ArmeeDeFlammes },
            new SkillData { Name = "Pluie d'explosions", ManaCost = 50, EffectTile = TileType.Bomb, Kind = SkillKind.PluieDExplosions },
            new SkillData { Name = "Purification totale", ManaCost = 70, EffectTile = TileType.Empty, Kind = SkillKind.PurificationTotale },
            new SkillData { Name = "Invocation", ManaCost = 40, EffectTile = TileType.Empty, Kind = SkillKind.Invocation },
            new SkillData { Name = "Grande aumône", ManaCost = 35, EffectTile = TileType.Empty, Kind = SkillKind.GrandeAumone }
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
        public SkillKind Kind;
    }
}
