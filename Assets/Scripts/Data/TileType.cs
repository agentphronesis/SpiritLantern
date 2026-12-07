namespace SpiritLantern.Data
{
    /// <summary>Types de tuiles du plateau.</summary>
    public enum TileType
    {
        Empty = 0,
        Red = 1,      // Feu
        Green = 2,    // Nature
        Blue = 3,     // Eau
        Yellow = 4,   // Foudre
        Purple = 5,   // Ombre
        White = 6,    // Lumière
        Orange = 7,   // Terre
        Gray = 8,     // Neutre
        // Tuiles spéciales
        LineH = 100,  // Ligne horizontale
        LineV = 101,  // Ligne verticale
        Seeker = 102, // Chasseuse (match 4)
        Bomb = 103,   // Bombe (match 5 ou T/L)
        ColorBomb = 104, // Bombe couleur (match 5 en ligne)
        MegaBomb = 105,  // Méga bombe (fusion)
        // Obstacles
        Barrier = 200,  // Barrière (indestructible)
        Ice = 201,      // Glace (2 coups)
        Stone = 202,    // Pierre (3 coups)
        // Entités
        Monster = 300,  // Monstre sur la grille
        Boss = 301      // Boss sur la grille
    }

    /// <summary>Couleurs de gemmes pour le match.</summary>
    public static class TileColors
    {
        public static readonly TileType[] Gems = {
            TileType.Red, TileType.Green, TileType.Blue,
            TileType.Yellow, TileType.Purple, TileType.White,
            TileType.Orange
        };

        public static bool IsGem(TileType t) => t >= TileType.Red && t <= TileType.Gray;
        public static bool IsSpecial(TileType t) => t >= TileType.LineH && t <= TileType.MegaBomb;
        public static bool IsObstacle(TileType t) => t >= TileType.Barrier && t <= TileType.Stone;
        public static bool IsEntity(TileType t) => t >= TileType.Monster;
    }
}