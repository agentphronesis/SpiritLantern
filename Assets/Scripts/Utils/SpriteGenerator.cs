using UnityEngine;

namespace SpiritLantern.Utils
{
    /// <summary>
    /// Générateur de sprites procéduraux pour le jeu.
    /// </summary>
    public static class SpriteGenerator
    {
        /// <summary>
        /// Crée un sprite de gemme avec effet de brillance.
        /// </summary>
        public static Sprite CreateGemSprite(Color color, int size = 64)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;

                    // Distance au centre
                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    // Forme de CERCLE (comme l'APK original: shape=oval)
                    if (distance < size * 0.45f)
                    {
                        // Intérieur : couleur de la gemme
                        float brightness = 1f - (distance / (size * 0.5f)) * 0.3f;
                        pixels[index] = color * brightness;
                        pixels[index].a = 1f;

                        // Brillance en haut à gauche
                        if (dx < -size * 0.1f && dy > size * 0.1f)
                        {
                            pixels[index] = Color.Lerp(pixels[index], Color.white, 0.3f);
                        }
                    }
                    else
                    {
                        pixels[index] = Color.clear;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>
        /// Crée un sprite de créature pour le match-3 (style APK original).
        /// Carré sombre + bordure néon + silhouette de créature.
        /// </summary>
        public static Sprite CreateCreatureSprite(CreatureType type, int size = 64)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];
            Color creatureColor = GetCreatureColor(type);
            Color bgColor = new Color(0.08f, 0.08f, 0.12f, 1f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;
                    float dx = x - size / 2f;
                    float dy = y - size / 2f;

                    // Fond sombre
                    pixels[index] = bgColor;

                    // Bordure néon (carré avec coins arrondis)
                    float borderDist = Mathf.Max(Mathf.Abs(dx), Mathf.Abs(dy));
                    if (borderDist > size * 0.42f && borderDist < size * 0.48f)
                    {
                        pixels[index] = creatureColor;
                        pixels[index].a = 0.9f;
                    }
                    else if (borderDist >= size * 0.48f)
                    {
                        pixels[index] = Color.clear;
                    }

                    // Silhouette de la créature au centre
                    if (IsCreaturePixel(type, dx, dy, size))
                    {
                        // Couleur claire pour la silhouette
                        pixels[index] = Color.Lerp(creatureColor, Color.white, 0.3f);
                        pixels[index].a = 1f;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        private static Color GetCreatureColor(CreatureType type)
        {
            return type switch
            {
                CreatureType.Spectre => new Color(1.0f, 0.27f, 0.0f),      // Rouge
                CreatureType.Serpent => new Color(0.12f, 0.56f, 1.0f),     // Bleu
                CreatureType.Fantome => new Color(0.54f, 0.17f, 0.89f),    // Violet
                CreatureType.Banshee => new Color(0.20f, 0.80f, 0.20f),    // Vert
                CreatureType.Dragon => new Color(1.0f, 0.84f, 0.0f),       // Or
                _ => Color.gray
            };
        }

        private static bool IsCreaturePixel(CreatureType type, float dx, float dy, int size)
        {
            float s = size / 2f;

            return type switch
            {
                CreatureType.Spectre => IsSpectrePixel(dx, dy, s),
                CreatureType.Serpent => IsSerpentPixel(dx, dy, s),
                CreatureType.Fantome => IsFantomePixel(dx, dy, s),
                CreatureType.Banshee => IsBansheePixel(dx, dy, s),
                CreatureType.Dragon => IsDragonPixel(dx, dy, s),
                _ => false
            };
        }

        // Spectre: silhouette encapuchonnée (cape + capuche)
        private static bool IsSpectrePixel(float dx, float dy, float s)
        {
            // Corps vertical
            if (Mathf.Abs(dx) < s * 0.15f && dy > -s * 0.3f && dy < s * 0.1f) return true;
            // Capuche (triangle en haut)
            if (dy > s * 0.1f && dy < s * 0.35f && Mathf.Abs(dx) < (dy - s * 0.1f) * 0.8f) return true;
            // Bras écartés
            if (dy > -s * 0.1f && dy < s * 0.05f && Mathf.Abs(dx) < s * 0.35f && Mathf.Abs(dx) > s * 0.1f) return true;
            return false;
        }

        // Serpent: corps sinueux en S
        private static bool IsSerpentPixel(float dx, float dy, float s)
        {
            // Corps en courbe sinusoïdale
            float wave = Mathf.Sin(dy * 0.15f / s * Mathf.PI) * s * 0.2f;
            return Mathf.Abs(dx - wave) < s * 0.1f && Mathf.Abs(dy) < s * 0.35f;
        }

        // Fantôme: tête ronde avec bouche ouverte et tentacules
        private static bool IsFantomePixel(float dx, float dy, float s)
        {
            // Tête (cercle en haut)
            if (dy > s * 0.05f && dy < s * 0.35f)
            {
                float headDist = Mathf.Sqrt(dx * dx + (dy - s * 0.2f) * (dy - s * 0.2f));
                if (headDist < s * 0.15f) return true;
            }
            // Corps/tentacules en bas
            if (dy > -s * 0.3f && dy < s * 0.05f && Mathf.Abs(dx) < s * 0.2f) return true;
            return false;
        }

        // Banshee: figure féminine avec robe flottante
        private static bool IsBansheePixel(float dx, float dy, float s)
        {
            // Tête (petit cercle)
            if (dy > s * 0.15f && dy < s * 0.35f)
            {
                float headDist = Mathf.Sqrt(dx * dx + (dy - s * 0.25f) * (dy - s * 0.25f));
                if (headDist < s * 0.08f) return true;
            }
            // Robe (triangle évasé)
            if (dy > -s * 0.3f && dy < s * 0.15f)
            {
                float width = (s * 0.15f - dy) * 0.6f;
                if (Mathf.Abs(dx) < width) return true;
            }
            return false;
        }

        // Dragon: créature enroulée avec ailes
        private static bool IsDragonPixel(float dx, float dy, float s)
        {
            // Corps enroulé (cercle)
            float bodyDist = Mathf.Sqrt(dx * dx + dy * dy);
            if (bodyDist < s * 0.2f && bodyDist > s * 0.08f) return true;
            // Tête (petit cercle en haut)
            if (dy > s * 0.15f && dy < s * 0.35f && Mathf.Abs(dx) < s * 0.1f) return true;
            return false;
        }

        public enum CreatureType { Spectre, Serpent, Fantome, Banshee, Dragon }

        /// <summary>
        /// Crée un sprite de tuile spéciale (ligne).
        /// </summary>
        public static Sprite CreateLineSprite(Color color, bool horizontal, int size = 64)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;

                    bool isLine = horizontal
                        ? (y >= size * 0.4f && y <= size * 0.6f)
                        : (x >= size * 0.4f && x <= size * 0.6f);

                    if (isLine)
                    {
                        pixels[index] = color;
                        pixels[index].a = 1f;
                    }
                    else
                    {
                        pixels[index] = Color.clear;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>
        /// Crée un sprite de bombe.
        /// </summary>
        public static Sprite CreateBombSprite(Color color, int size = 64)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;

                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    if (distance < size * 0.35f)
                    {
                        pixels[index] = color;
                        pixels[index].a = 1f;

                        // Centre plus clair
                        if (distance < size * 0.15f)
                        {
                            pixels[index] = Color.Lerp(color, Color.white, 0.5f);
                        }
                    }
                    else
                    {
                        pixels[index] = Color.clear;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>
        /// Crée un sprite de monstre.
        /// </summary>
        public static Sprite CreateMonsterSprite(Color color, int size = 64, int width = 1, int height = 1)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;

                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    // Corps du monstre
                    if (distance < size * 0.4f)
                    {
                        pixels[index] = color;
                        pixels[index].a = 1f;

                        // Yeux
                        float eye1 = Mathf.Sqrt((dx + size * 0.15f) * (dx + size * 0.15f) + (dy - size * 0.1f) * (dy - size * 0.1f));
                        float eye2 = Mathf.Sqrt((dx - size * 0.15f) * (dx - size * 0.15f) + (dy - size * 0.1f) * (dy - size * 0.1f));

                        if (eye1 < size * 0.08f || eye2 < size * 0.08f)
                        {
                            pixels[index] = Color.red;
                        }
                    }
                    else
                    {
                        pixels[index] = Color.clear;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>
        /// Crée un sprite de boss.
        /// </summary>
        public static Sprite CreateBossSprite(Color color, int size = 64)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;

                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    // Corps du boss (plus grand)
                    if (distance < size * 0.45f)
                    {
                        pixels[index] = color;
                        pixels[index].a = 1f;

                        // Couronne
                        if (dy > size * 0.2f && Mathf.Abs(dx) < size * 0.3f)
                        {
                            if (Mathf.Abs(dx) > size * 0.1f || dy > size * 0.3f)
                            {
                                pixels[index] = Color.yellow;
                            }
                        }

                        // Yeux
                        float eye1 = Mathf.Sqrt((dx + size * 0.15f) * (dx + size * 0.15f) + (dy - size * 0.05f) * (dy - size * 0.05f));
                        float eye2 = Mathf.Sqrt((dx - size * 0.15f) * (dx - size * 0.15f) + (dy - size * 0.05f) * (dy - size * 0.05f));

                        if (eye1 < size * 0.08f || eye2 < size * 0.08f)
                        {
                            pixels[index] = Color.red;
                        }
                    }
                    else
                    {
                        pixels[index] = Color.clear;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>
        /// Crée un sprite de barrière.
        /// </summary>
        public static Sprite CreateBarrierSprite(int size = 64)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;

                    // Motif de briques
                    bool isBrick = ((x / (size / 4)) + (y / (size / 4))) % 2 == 0;

                    if (isBrick)
                    {
                        pixels[index] = new Color(0.4f, 0.4f, 0.4f);
                    }
                    else
                    {
                        pixels[index] = new Color(0.3f, 0.3f, 0.3f);
                    }
                    pixels[index].a = 1f;
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        /// <summary>
        /// Crée un sprite d'étoile pour l'UI.
        /// </summary>
        public static Sprite CreateStarSprite(Color color, int size = 64)
        {
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color[] pixels = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    int index = y * size + x;

                    float dx = x - size / 2f;
                    float dy = y - size / 2f;
                    float angle = Mathf.Atan2(dy, dx);
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    // Étoile à 5 branches
                    float starRadius = size * 0.4f * (0.5f + 0.5f * Mathf.Cos(angle * 5f));

                    if (distance < starRadius)
                    {
                        pixels[index] = color;
                        pixels[index].a = 1f;
                    }
                    else
                    {
                        pixels[index] = Color.clear;
                    }
                }
            }

            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }
    }
}