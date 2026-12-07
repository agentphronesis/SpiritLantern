using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using SpiritLantern.Data;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Plateau de match-3 avec limitation des combos et gestion des entités.
    /// </summary>
    public class Board
    {
        public int Width { get; private set; }
        public int Height { get; private set; }
        public TileType[,] Tiles { get; private set; }
        public int[,] TileHP { get; private set; } // Pour les obstacles (glace, pierre)

        private System.Random _rng;
        private LevelData _levelData;

        // Limitation des combos (correctif vs ancienne version)
        public const int MaxCascades = 3; // Maximum 3 cascades par coup
        public const int MaxMatchesPerTurn = 5; // Maximum 5 matchs résolus par tour
        public const float ComboMultiplierDecay = 0.7f; // Décroissance du multiplicateur

        public Board(LevelData levelData, int seed = 0)
        {
            _levelData = levelData;
            Width = levelData.Width;
            Height = levelData.Height;
            Tiles = new TileType[Width, Height];
            TileHP = new int[Width, Height];
            _rng = seed == 0 ? new System.Random() : new System.Random(seed);

            ApplyLayout();
            FillInitialBoard();
            SpawnMonsters();
        }

        private void ApplyLayout()
        {
            // Initialise toutes les cases comme actives
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    Tiles[x, y] = TileType.Empty;

            // Applique le masque du layout
            if (_levelData.Mask != null && _levelData.Mask.Length == Width * Height)
            {
                for (int x = 0; x < Width; x++)
                    for (int y = 0; y < Height; y++)
                    {
                        int idx = y * Width + x;
                        if (_levelData.Mask[idx] == 0)
                            Tiles[x, y] = TileType.Barrier;
                    }
            }
            else
            {
                ApplyLayoutKind(_levelData.Layout);
            }
        }

        private void ApplyLayoutKind(LayoutKind kind)
        {
            switch (kind)
            {
                case LayoutKind.Cross:
                    int cx = Width / 2, cy = Height / 2;
                    for (int x = 0; x < Width; x++)
                        for (int y = 0; y < Height; y++)
                            if (x != cx && y != cy && Mathf.Abs(x - cx) > 2 && Mathf.Abs(y - cy) > 2)
                                Tiles[x, y] = TileType.Barrier;
                    break;

                case LayoutKind.Holes:
                    for (int i = 0; i < Width * Height / 8; i++)
                    {
                        int hx = _rng.Next(Width), hy = _rng.Next(Height);
                        Tiles[hx, hy] = TileType.Barrier;
                    }
                    break;

                case LayoutKind.Pillars:
                    for (int x = 1; x < Width; x += 3)
                        for (int y = 0; y < Height; y++)
                            Tiles[x, y] = TileType.Barrier;
                    break;

                case LayoutKind.CentralWell:
                    int wx = Width / 2, wy = Height / 2;
                    for (int x = wx - 1; x <= wx + 1; x++)
                        for (int y = wy - 1; y <= wy + 1; y++)
                            if (x >= 0 && x < Width && y >= 0 && y < Height)
                                Tiles[x, y] = TileType.Barrier;
                    break;

                case LayoutKind.Diamond:
                    int dx = Width / 2, dy = Height / 2;
                    for (int x = 0; x < Width; x++)
                        for (int y = 0; y < Height; y++)
                            if (Mathf.Abs(x - dx) + Mathf.Abs(y - dy) > Mathf.Min(Width, Height) / 2)
                                Tiles[x, y] = TileType.Barrier;
                    break;
            }
        }

        private void FillInitialBoard()
        {
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                {
                    if (Tiles[x, y] == TileType.Empty)
                    {
                        Tiles[x, y] = GetRandomGemAvoidingMatches(x, y);
                    }
                }
        }

        private TileType GetRandomGemAvoidingMatches(int x, int y)
        {
            var available = new List<TileType>(TileColors.Gems);
            var toRemove = new List<TileType>();

            // Vérifie les matchs horizontaux
            if (x >= 2 && Tiles[x - 1, y] == Tiles[x - 2, y])
                toRemove.Add(Tiles[x - 1, y]);

            // Vérifie les matchs verticaux
            if (y >= 2 && Tiles[x, y - 1] == Tiles[x, y - 2])
                toRemove.Add(Tiles[x, y - 1]);

            foreach (var t in toRemove)
                available.Remove(t);

            if (available.Count == 0)
                available = new List<TileType>(TileColors.Gems);

            return available[_rng.Next(available.Count)];
        }

        private void SpawnMonsters()
        {
            Monsters = new List<MonsterEntity>();

            foreach (var spawn in _levelData.Monsters)
            {
                if (spawn.X >= 0 && spawn.X < Width && spawn.Y >= 0 && spawn.Y < Height)
                {
                    var monster = new MonsterEntity
                    {
                        Id = spawn.MonsterId,
                        Kind = spawn.Kind,
                        Size = spawn.Size,
                        HP = spawn.HP,
                        MaxHP = spawn.HP,
                        Anchor = new Vector2Int(spawn.X, spawn.Y)
                    };

                    // Calcule les cases occupées selon la taille
                    monster.OccupiedCells = GetOccupiedCells(spawn.X, spawn.Y, spawn.Size);

                    // Vérifie que toutes les cases sont libres
                    bool canPlace = true;
                    foreach (var cell in monster.OccupiedCells)
                    {
                        if (!IsValidPosition(cell) || Tiles[cell.x, cell.y] != TileType.Empty)
                        {
                            canPlace = false;
                            break;
                        }
                    }

                    if (canPlace)
                    {
                        // Place le monstre sur toutes ses cases
                        foreach (var cell in monster.OccupiedCells)
                        {
                            Tiles[cell.x, cell.y] = TileType.Monster;
                            TileHP[cell.x, cell.y] = spawn.HP;
                        }

                        Monsters.Add(monster);
                    }
                }
            }

            if (_levelData.IsBossLevel)
            {
                // Place le boss au centre (3x3)
                int bx = Width / 2 - 1, by = Height / 2 - 1;
                var boss = new MonsterEntity
                {
                    Id = "boss",
                    Kind = MonsterKind.MorPhi,
                    Size = MonsterSize.Size3x3,
                    HP = _levelData.BossHP,
                    MaxHP = _levelData.BossHP,
                    Anchor = new Vector2Int(bx, by),
                    IsBoss = true
                };

                boss.OccupiedCells = GetOccupiedCells(bx, by, MonsterSize.Size3x3);

                foreach (var cell in boss.OccupiedCells)
                {
                    if (IsValidPosition(cell))
                    {
                        Tiles[cell.x, cell.y] = TileType.Boss;
                        TileHP[cell.x, cell.y] = _levelData.BossHP;
                    }
                }

                Monsters.Add(boss);
            }
        }

        /// <summary>
        /// Retourne les cases occupées par un monstre selon sa taille.
        /// </summary>
        private List<Vector2Int> GetOccupiedCells(int x, int y, MonsterSize size)
        {
            var cells = new List<Vector2Int>();

            switch (size)
            {
                case MonsterSize.Size1x1:
                    cells.Add(new Vector2Int(x, y));
                    break;

                case MonsterSize.Size2x2:
                    for (int dx = 0; dx < 2; dx++)
                        for (int dy = 0; dy < 2; dy++)
                            cells.Add(new Vector2Int(x + dx, y + dy));
                    break;

                case MonsterSize.Size3x3:
                    for (int dx = 0; dx < 3; dx++)
                        for (int dy = 0; dy < 3; dy++)
                            cells.Add(new Vector2Int(x + dx, y + dy));
                    break;

                case MonsterSize.Size2x1:
                    for (int dx = 0; dx < 2; dx++)
                        cells.Add(new Vector2Int(x + dx, y));
                    break;

                case MonsterSize.Size1x2:
                    for (int dy = 0; dy < 2; dy++)
                        cells.Add(new Vector2Int(x, y + dy));
                    break;

                case MonsterSize.Size3x1:
                    for (int dx = 0; dx < 3; dx++)
                        cells.Add(new Vector2Int(x + dx, y));
                    break;

                case MonsterSize.Size1x3:
                    for (int dy = 0; dy < 3; dy++)
                        cells.Add(new Vector2Int(x, y + dy));
                    break;
            }

            return cells;
        }

        /// <summary>
        /// Liste des monstres sur le plateau.
        /// </summary>
        public List<MonsterEntity> Monsters { get; private set; }

        /// <summary>
        /// Tente un swap entre deux cases adjacentes.
        /// Retourne true si le swap est valide et produit un match.
        /// </summary>
        public bool TrySwap(Vector2Int a, Vector2Int b)
        {
            if (!IsValidPosition(a) || !IsValidPosition(b))
                return false;

            if (!IsAdjacent(a, b))
                return false;

            if (!IsSwappable(a) || !IsSwappable(b))
                return false;

            // Effectue le swap temporaire
            SwapTiles(a, b);

            // Vérifie si le swap produit un match
            bool hasMatch = HasMatchAt(a) || HasMatchAt(b);

            if (!hasMatch)
            {
                // Annule le swap
                SwapTiles(a, b);
                return false;
            }

            return true;
        }

        private void SwapTiles(Vector2Int a, Vector2Int b)
        {
            var temp = Tiles[a.x, a.y];
            Tiles[a.x, a.y] = Tiles[b.x, b.y];
            Tiles[b.x, b.y] = temp;

            int tempHP = TileHP[a.x, a.y];
            TileHP[a.x, a.y] = TileHP[b.x, b.y];
            TileHP[b.x, b.y] = tempHP;
        }

        public bool IsValidPosition(Vector2Int p) =>
            p.x >= 0 && p.x < Width && p.y >= 0 && p.y < Height;

        public bool IsAdjacent(Vector2Int a, Vector2Int b) =>
            Mathf.Abs(a.x - b.x) + Mathf.Abs(a.y - b.y) == 1;

        public bool IsSwappable(Vector2Int p) =>
            TileColors.IsGem(Tiles[p.x, p.y]) || TileColors.IsSpecial(Tiles[p.x, p.y]);

        public bool HasMatchAt(Vector2Int p)
        {
            var tile = Tiles[p.x, p.y];
            if (!TileColors.IsGem(tile))
                return false;

            // Vérifie horizontal
            int count = 1;
            for (int x = p.x - 1; x >= 0 && Tiles[x, p.y] == tile; x--) count++;
            for (int x = p.x + 1; x < Width && Tiles[x, p.y] == tile; x++) count++;
            if (count >= 3) return true;

            // Vérifie vertical
            count = 1;
            for (int y = p.y - 1; y >= 0 && Tiles[p.x, y] == tile; y--) count++;
            for (int y = p.y + 1; y < Height && Tiles[p.x, y] == tile; y++) count++;
            if (count >= 3) return true;

            return false;
        }

        /// <summary>
        /// Résout tous les matchs sur le plateau avec limitation des cascades.
        /// </summary>
        public List<MatchResult> ResolveMatches()
        {
            var results = new List<MatchResult>();
            int cascadeCount = 0;

            while (cascadeCount < MaxCascades)
            {
                var matches = FindAllMatches();
                if (matches.Count == 0)
                    break;

                if (results.Count >= MaxMatchesPerTurn)
                    break;

                var result = ProcessMatches(matches);
                results.Add(result);
                cascadeCount++;
            }

            return results;
        }

        private List<MatchGroup> FindAllMatches()
        {
            var groups = new List<MatchGroup>();
            var visited = new bool[Width, Height];

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    if (visited[x, y] || !TileColors.IsGem(Tiles[x, y]))
                        continue;

                    var group = FindMatchGroup(x, y, visited);
                    if (group.Tiles.Count >= 3)
                        groups.Add(group);
                }
            }

            return groups;
        }

        private MatchGroup FindMatchGroup(int startX, int startY, bool[,] visited)
        {
            var group = new MatchGroup { TileType = Tiles[startX, startY] };
            var queue = new Queue<Vector2Int>();
            queue.Enqueue(new Vector2Int(startX, startY));
            visited[startX, startY] = true;

            while (queue.Count > 0)
            {
                var p = queue.Dequeue();
                group.Tiles.Add(p);

                // Vérifie les 4 directions
                var dirs = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
                foreach (var dir in dirs)
                {
                    var np = p + dir;
                    if (IsValidPosition(np) && !visited[np.x, np.y] && Tiles[np.x, np.y] == group.TileType)
                    {
                        visited[np.x, np.y] = true;
                        queue.Enqueue(np);
                    }
                }
            }

            return group;
        }

        private MatchResult ProcessMatches(List<MatchGroup> matches)
        {
            var result = new MatchResult();
            var allTiles = new HashSet<Vector2Int>();

            foreach (var match in matches)
            {
                foreach (var tile in match.Tiles)
                    allTiles.Add(tile);

                // Détermine le type de spécial à créer
                var special = DetermineSpecialTile(match);
                if (special != TileType.Empty)
                {
                    var pos = match.Tiles[match.Tiles.Count / 2];
                    result.SpecialTilesToCreate[pos] = special;
                }

                // Calcule le score
                result.Score += CalculateMatchScore(match);
                result.MatchedTiles += match.Tiles.Count;
            }

            // Applique les dégâts aux monstres adjacents
            result.MonsterDamage = CalculateMonsterDamage(allTiles);

            // Détruit les tuiles matchées
            foreach (var pos in allTiles)
            {
                if (!result.SpecialTilesToCreate.ContainsKey(pos))
                {
                    Tiles[pos.x, pos.y] = TileType.Empty;
                }
            }

            // Crée les tuiles spéciales
            foreach (var kvp in result.SpecialTilesToCreate)
            {
                Tiles[kvp.Key.x, kvp.Key.y] = kvp.Value;
            }

            result.AffectedTiles = allTiles.ToList();
            return result;
        }

        private TileType DetermineSpecialTile(MatchGroup match)
        {
            if (match.Tiles.Count >= 5)
            {
                // Vérifie si c'est une ligne droite
                bool isHorizontal = match.Tiles.All(t => t.y == match.Tiles[0].y);
                bool isVertical = match.Tiles.All(t => t.x == match.Tiles[0].x);

                if (isHorizontal || isVertical)
                    return TileType.ColorBomb;
                return TileType.Bomb;
            }
            if (match.Tiles.Count == 4)
                return TileType.Seeker;

            return TileType.Empty;
        }

        private int CalculateMatchScore(MatchGroup match)
        {
            int baseScore = match.Tiles.Count * 10;
            // Bonus pour les grands matchs
            if (match.Tiles.Count >= 5) baseScore *= 2;
            else if (match.Tiles.Count == 4) baseScore = (int)(baseScore * 1.5f);
            return baseScore;
        }

        private Dictionary<Vector2Int, int> CalculateMonsterDamage(HashSet<Vector2Int> matchedTiles)
        {
            var damage = new Dictionary<Vector2Int, int>();

            foreach (var pos in matchedTiles)
            {
                // Vérifie les 4 directions pour les monstres
                var dirs = new[] { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
                foreach (var dir in dirs)
                {
                    var np = pos + dir;
                    if (IsValidPosition(np) && (Tiles[np.x, np.y] == TileType.Monster || Tiles[np.x, np.y] == TileType.Boss))
                    {
                        if (!damage.ContainsKey(np))
                            damage[np] = 0;
                        damage[np]++;
                    }
                }
            }

            return damage;
        }

        /// <summary>
        /// Applique la gravité et fait tomber les tuiles.
        /// </summary>
        public void ApplyGravity()
        {
            for (int x = 0; x < Width; x++)
            {
                int writeY = 0;
                for (int y = 0; y < Height; y++)
                {
                    if (Tiles[x, y] != TileType.Empty && Tiles[x, y] != TileType.Barrier)
                    {
                        if (writeY != y)
                        {
                            Tiles[x, writeY] = Tiles[x, y];
                            TileHP[x, writeY] = TileHP[x, y];
                            Tiles[x, y] = TileType.Empty;
                            TileHP[x, y] = 0;
                        }
                        writeY++;
                    }
                }
            }
        }

        /// <summary>
        /// Remplit les cases vides avec de nouvelles gemmes.
        /// </summary>
        public void FillEmpty()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = Height - 1; y >= 0; y--)
                {
                    if (Tiles[x, y] == TileType.Empty)
                    {
                        Tiles[x, y] = TileColors.Gems[_rng.Next(TileColors.Gems.Length)];
                    }
                }
            }
        }

        /// <summary>
        /// Vérifie s'il existe au moins un coup valide.
        /// </summary>
        public bool HasValidMove()
        {
            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    var p = new Vector2Int(x, y);
                    if (!IsSwappable(p))
                        continue;

                    // Teste les 4 directions
                    var dirs = new[] { Vector2Int.up, Vector2Int.right };
                    foreach (var dir in dirs)
                    {
                        var np = p + dir;
                        if (IsValidPosition(np) && IsSwappable(np))
                        {
                            SwapTiles(p, np);
                            bool valid = HasMatchAt(p) || HasMatchAt(np);
                            SwapTiles(p, np);
                            if (valid) return true;
                        }
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// Mélange le plateau quand il n'y a plus de coups valides.
        /// </summary>
        public void Shuffle()
        {
            var gems = new List<TileType>();
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    if (TileColors.IsGem(Tiles[x, y]))
                        gems.Add(Tiles[x, y]);

            // Mélange Fisher-Yates
            for (int i = gems.Count - 1; i > 0; i--)
            {
                int j = _rng.Next(i + 1);
                var temp = gems[i];
                gems[i] = gems[j];
                gems[j] = temp;
            }

            int index = 0;
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    if (TileColors.IsGem(Tiles[x, y]))
                        Tiles[x, y] = gems[index++];
        }

        /// <summary>
        /// Applique les dégâts aux monstres.
        /// </summary>
        public List<Vector2Int> DamageMonsters(Dictionary<Vector2Int, int> damage)
        {
            var killed = new List<Vector2Int>();

            foreach (var kvp in damage)
            {
                var pos = kvp.Key;
                TileHP[pos.x, pos.y] -= kvp.Value;

                if (TileHP[pos.x, pos.y] <= 0)
                {
                    killed.Add(pos);
                    Tiles[pos.x, pos.y] = TileType.Empty;
                    TileHP[pos.x, pos.y] = 0;
                }
            }

            return killed;
        }

        /// <summary>
        /// Active une tuile spéciale et retourne les tuiles affectées.
        /// </summary>
        public List<Vector2Int> ActivateSpecial(Vector2Int pos, TileType special)
        {
            var affected = new List<Vector2Int>();

            switch (special)
            {
                case TileType.LineH:
                    for (int x = 0; x < Width; x++)
                        if (Tiles[x, pos.y] != TileType.Barrier)
                            affected.Add(new Vector2Int(x, pos.y));
                    break;

                case TileType.LineV:
                    for (int y = 0; y < Height; y++)
                        if (Tiles[pos.x, y] != TileType.Barrier)
                            affected.Add(new Vector2Int(pos.x, y));
                    break;

                case TileType.Seeker:
                    // Chasseuse : 4 tuiles au hasard
                    var randomTiles = new List<Vector2Int>();
                    for (int x = 0; x < Width; x++)
                        for (int y = 0; y < Height; y++)
                            if (TileColors.IsGem(Tiles[x, y]))
                                randomTiles.Add(new Vector2Int(x, y));

                    for (int i = 0; i < 4 && randomTiles.Count > 0; i++)
                    {
                        int idx = _rng.Next(randomTiles.Count);
                        affected.Add(randomTiles[idx]);
                        randomTiles.RemoveAt(idx);
                    }
                    break;

                case TileType.Bomb:
                    for (int dx = -1; dx <= 1; dx++)
                        for (int dy = -1; dy <= 1; dy++)
                        {
                            var np = pos + new Vector2Int(dx, dy);
                            if (IsValidPosition(np) && Tiles[np.x, np.y] != TileType.Barrier)
                                affected.Add(np);
                        }
                    break;

                case TileType.ColorBomb:
                    var targetColor = Tiles[pos.x, pos.y];
                    for (int x = 0; x < Width; x++)
                        for (int y = 0; y < Height; y++)
                            if (Tiles[x, y] == targetColor)
                                affected.Add(new Vector2Int(x, y));
                    break;

                case TileType.MegaBomb:
                    for (int dx = -2; dx <= 2; dx++)
                        for (int dy = -2; dy <= 2; dy++)
                        {
                            var np = pos + new Vector2Int(dx, dy);
                            if (IsValidPosition(np) && Tiles[np.x, np.y] != TileType.Barrier)
                                affected.Add(np);
                        }
                    break;
            }

            return affected;
        }
    }

    public class MatchGroup
    {
        public TileType TileType;
        public List<Vector2Int> Tiles = new List<Vector2Int>();
    }

    public class MatchResult
    {
        public int Score;
        public int MatchedTiles;
        public List<Vector2Int> AffectedTiles = new List<Vector2Int>();
        public Dictionary<Vector2Int, TileType> SpecialTilesToCreate = new Dictionary<Vector2Int, TileType>();
        public Dictionary<Vector2Int, int> MonsterDamage = new Dictionary<Vector2Int, int>();
    }

    /// <summary>
    /// Entité monstre sur le plateau (peut occuper plusieurs cases).
    /// </summary>
    public class MonsterEntity
    {
        public string Id;
        public MonsterKind Kind;
        public MonsterSize Size;
        public int HP;
        public int MaxHP;
        public Vector2Int Anchor; // Position d'ancrage (coin supérieur gauche)
        public List<Vector2Int> OccupiedCells = new List<Vector2Int>();
        public bool IsBoss;
        public bool IsAlive => HP > 0;

        /// <summary>
        /// Vérifie si une case appartient à ce monstre.
        /// </summary>
        public bool ContainsCell(Vector2Int cell) => OccupiedCells.Contains(cell);

        /// <summary>
        /// Applique des dégâts au monstre.
        /// </summary>
        public bool TakeDamage(int damage)
        {
            HP = Mathf.Max(0, HP - damage);
            return HP <= 0;
        }

        /// <summary>
        /// Retourne le pourcentage de PV restants.
        /// </summary>
        public float HPPercent => (float)HP / MaxHP;
    }
}
