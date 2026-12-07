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

                    // Forme de diamant
                    float diamond = Mathf.Abs(dx) + Mathf.Abs(dy);

                    if (diamond < size * 0.4f)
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