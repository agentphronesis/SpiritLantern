using UnityEngine;

namespace SpiritLantern.Data
{
    /// <summary>Types de tuiles du plateau — couleurs exactes de l'APK original.</summary>
    public enum TileType
    {
        Empty = 0,
        // 6 gemmes originales (couleurs prouvées par XML drawables)
        OrangeRed = 1,   // #FFFF4500 — tile_1
        DodgerBlue = 2,  // #FF1E90FF — tile_2
        LimeGreen = 3,   // #FF32CD32 — tile_3
        Gold = 4,        // #FFFFD700 — tile_4
        HotPink = 5,     // #FFFF69B4 — tile_5
        BlueViolet = 6,  // #FF8A2BE2 — tile_6
        // Tuiles spéciales
        LineH = 100,     // Ligne horizontale
        LineV = 101,     // Ligne verticale
        Bomb = 103,      // Bombe (match 4 ou T/L)
        ColorBomb = 104, // Bombe couleur (match 5 en ligne)
        MegaBomb = 105,  // Méga bombe (fusion de 2 spéciales)
        // Obstacles
        Barrier = 200,   // Barrière (indestructible)
        Ice = 201,       // Glace (2 coups)
        Stone = 202,     // Pierre (3 coups)
        Block = 203,     // Dé blanc (obstacle de l'original)
        // Entités
        Monster = 300,   // Monstre sur la grille
        Boss = 301       // Boss sur la grille
    }

    /// <summary>Couleurs de gemmes pour le match — exactement 6 comme l'original.</summary>
    public static class TileColors
    {
        public static readonly TileType[] Gems = {
            TileType.OrangeRed, TileType.DodgerBlue, TileType.LimeGreen,
            TileType.Gold, TileType.HotPink, TileType.BlueViolet
        };

        /// <summary>Couleurs hex exactes de l'APK original.</summary>
        public static readonly Color[] GemColors = {
            new Color(1.0f, 0.27f, 0.0f),      // OrangeRed #FF4500
            new Color(0.12f, 0.56f, 1.0f),     // DodgerBlue #1E90FF
            new Color(0.20f, 0.80f, 0.20f),    // LimeGreen #32CD32
            new Color(1.0f, 0.84f, 0.0f),      // Gold #FFD700
            new Color(1.0f, 0.41f, 0.71f),     // HotPink #FF69B4
            new Color(0.54f, 0.17f, 0.89f)     // BlueViolet #8A2BE2
        };

        public static bool IsGem(TileType t) => t >= TileType.OrangeRed && t <= TileType.BlueViolet;
        public static bool IsSpecial(TileType t) => t >= TileType.LineH && t <= TileType.MegaBomb;
        public static bool IsObstacle(TileType t) => t >= TileType.Barrier && t <= TileType.Block;
        public static bool IsEntity(TileType t) => t >= TileType.Monster;
    }
}