using System.Collections.Generic;
using UnityEngine;
using SpiritLantern.Core;
using SpiritLantern.Data;
using SpiritLantern.Utils;

namespace SpiritLantern.UI
{
    /// <summary>
    /// Affichage du plateau de jeu avec sprites, animations et feedback visuel.
    /// </summary>
    public class BoardView : MonoBehaviour
    {
        [Header("Configuration Portrait")]
        public float TileSize = 0.8f; // Plus petit pour téléphone portrait
        public Vector2 BoardOffset = new Vector2(-2.8f, -2.8f); // Ajusté pour 8x8
        public float BoardScale = 0.8f; // Échelle globale pour petit écran

        [Header("Prefabs")]
        public GameObject TilePrefab;
        public GameObject MonsterPrefab;
        public GameObject BossPrefab;

        [Header("Sprites")]
        public Sprite[] GemSprites; // Red, Green, Blue, Yellow, Purple, White, Orange
        public Sprite LineHSprite;
        public Sprite LineVSprite;
        public Sprite SeekerSprite; // legacy alias
        public Sprite BombSprite;
        public Sprite ColorBombSprite;
        public Sprite MegaBombSprite;
        public Sprite BlockSprite;    // Dé blanc (obstacle original)
        public Sprite MonsterSprite;  // Monstre 1x1
        public Sprite BossSprite;     // Boss 3x3
        public Sprite BarrierSprite;
        public Sprite IceSprite;
        public Sprite StoneSprite;

        [Header("Monstres Multi-cases")]
        public Sprite MonsterSmallSprite;   // 1x1
        public Sprite MonsterMediumSprite;  // 2x2
        public Sprite MonsterLargeSprite;   // 3x3
        public Sprite MonsterWideSprite;    // 2x1 ou 3x1
        public Sprite MonsterTallSprite;    // 1x2 ou 1x3

        [Header("Animations")]
        public float SwapDuration = 0.15f; // Plus rapide pour mobile
        public float FallDuration = 0.25f;
        public float MatchFlashDuration = 0.12f;

        private GameObject[,] _tileObjects;
        private Board _board;
        private Camera _camera;

        // Couleurs exactes de l'APK original (XML drawables tile_1..tile_6)
        private static readonly Color[] GemColors = {
            new Color(1.0f, 0.27f, 0.0f),      // OrangeRed #FF4500
            new Color(0.12f, 0.56f, 1.0f),     // DodgerBlue #1E90FF
            new Color(0.20f, 0.80f, 0.20f),    // LimeGreen #32CD32
            new Color(1.0f, 0.84f, 0.0f),      // Gold #FFD700
            new Color(1.0f, 0.41f, 0.71f),     // HotPink #FF69B4
            new Color(0.54f, 0.17f, 0.89f)     // BlueViolet #8A2BE2
        };

        public void Initialize(Board board)
        {
            _board = board;
            _camera = Camera.main;
            _tileObjects = new GameObject[_board.Width, _board.Height];

            // Génère les sprites s'ils ne sont pas assignés (mode runtime sans prefab)
            EnsureSprites();

            // Configure la caméra pour le mode portrait téléphone
            SetupPortraitCamera();

            CreateBoardVisuals();
        }

        /// <summary>
        /// Charge les vraies textures de l'APK original depuis Resources/Sprites/Tiles/.
        /// Fallback sur génération procédurale si Resources indisponible.
        /// </summary>
        private void EnsureSprites()
        {
            // Génération procédurale avec les couleurs exactes de l'APK original
            // (les PNG Resources ne sont pas les tuiles de match-3 originales)
            Debug.Log("[BoardView] Utilisation sprites procéduraux (couleurs APK exactes)");
            GenerateSpritesProcedurally();
        }

        private bool LoadSpritesFromResources()
        {
            try
            {
                // Gemmes: Red, Green, Blue, Gold/Yellow, Purple, White
                GemSprites = new Sprite[6];
                GemSprites[0] = Resources.Load<Sprite>("Sprites/Tiles/tile_red");
                GemSprites[1] = Resources.Load<Sprite>("Sprites/Tiles/tile_green");
                GemSprites[2] = Resources.Load<Sprite>("Sprites/Tiles/tile_blue");
                GemSprites[3] = Resources.Load<Sprite>("Sprites/Tiles/tile_gold");
                GemSprites[4] = Resources.Load<Sprite>("Sprites/Tiles/tile_purple");
                GemSprites[5] = Resources.Load<Sprite>("Sprites/Tiles/tile_red"); // White→Red fallback

                // Bloc/obstacle
                BlockSprite = Resources.Load<Sprite>("Sprites/Tiles/tile_block");
                BarrierSprite = BlockSprite;

                // Vérifie qu'au moins une gemme a été chargée
                if (GemSprites[0] == null) return false;

                // Sprites spéciaux: fallback procédural (pas dans l'APK original sous forme d'images)
                if (LineHSprite == null) LineHSprite = SpriteGenerator.CreateLineSprite(Color.white, true);
                if (LineVSprite == null) LineVSprite = SpriteGenerator.CreateLineSprite(Color.white, false);
                if (BombSprite == null) BombSprite = SpriteGenerator.CreateBombSprite(new Color(1f, 0.27f, 0f));
                if (ColorBombSprite == null) ColorBombSprite = SpriteGenerator.CreateBombSprite(new Color(0.54f, 0.17f, 0.89f));
                if (MegaBombSprite == null) MegaBombSprite = SpriteGenerator.CreateBombSprite(Color.red);
                if (IceSprite == null) IceSprite = SpriteGenerator.CreateGemSprite(new Color(0.7f, 0.9f, 1f));
                if (StoneSprite == null) StoneSprite = SpriteGenerator.CreateGemSprite(new Color(0.5f, 0.5f, 0.5f));
                if (MonsterSprite == null) MonsterSprite = SpriteGenerator.CreateMonsterSprite(new Color(0.3f, 0.8f, 0.3f), 64, 1, 1);
                if (BossSprite == null) BossSprite = SpriteGenerator.CreateBossSprite(new Color(0.8f, 0.2f, 0.2f));
                MonsterSmallSprite = MonsterSprite;
                MonsterMediumSprite = MonsterSprite;
                MonsterLargeSprite = BossSprite;
                MonsterWideSprite = MonsterSprite;
                MonsterTallSprite = MonsterSprite;

                Debug.Log("[BoardView] ✅ Sprites chargés depuis Resources/Sprites/Tiles/");
                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogWarning($"[BoardView] Erreur chargement Resources: {e.Message}");
                return false;
            }
        }

        private void GenerateSpritesProcedurally()
        {
            // Sprites créature style APK original (carré + bordure néon + silhouette)
            GemSprites = new Sprite[6];
            GemSprites[0] = SpriteGenerator.CreateCreatureSprite(SpriteGenerator.CreatureType.Spectre);
            GemSprites[1] = SpriteGenerator.CreateCreatureSprite(SpriteGenerator.CreatureType.Serpent);
            GemSprites[2] = SpriteGenerator.CreateCreatureSprite(SpriteGenerator.CreatureType.Fantome);
            GemSprites[3] = SpriteGenerator.CreateCreatureSprite(SpriteGenerator.CreatureType.Banshee);
            GemSprites[4] = SpriteGenerator.CreateCreatureSprite(SpriteGenerator.CreatureType.Dragon);
            GemSprites[5] = SpriteGenerator.CreateCreatureSprite(SpriteGenerator.CreatureType.Spectre); // Fallback

            LineHSprite = SpriteGenerator.CreateLineSprite(Color.white, true);
            LineVSprite = SpriteGenerator.CreateLineSprite(Color.white, false);
            BombSprite = SpriteGenerator.CreateBombSprite(new Color(1f, 0.27f, 0f));
            ColorBombSprite = SpriteGenerator.CreateBombSprite(new Color(0.54f, 0.17f, 0.89f));
            MegaBombSprite = SpriteGenerator.CreateBombSprite(Color.red);
            BlockSprite = SpriteGenerator.CreateBarrierSprite();
            BarrierSprite = BlockSprite;
            IceSprite = SpriteGenerator.CreateGemSprite(new Color(0.7f, 0.9f, 1f));
            StoneSprite = SpriteGenerator.CreateGemSprite(new Color(0.5f, 0.5f, 0.5f));
            MonsterSprite = SpriteGenerator.CreateMonsterSprite(new Color(0.3f, 0.8f, 0.3f), 64, 1, 1);
            BossSprite = SpriteGenerator.CreateBossSprite(new Color(0.8f, 0.2f, 0.2f));
            MonsterSmallSprite = MonsterSprite;
            MonsterMediumSprite = MonsterSprite;
            MonsterLargeSprite = BossSprite;
            MonsterWideSprite = MonsterSprite;
            MonsterTallSprite = MonsterSprite;

            Debug.Log("[BoardView] Sprites créatures générés (style APK)");
        }

        private void SetupPortraitCamera()
        {
            if (_camera == null)
                _camera = Camera.main;

            if (_camera == null)
                return;

            // Mode portrait : résolution de référence 1080x1920 (téléphone typique)
            // On ajuste l'orthographicSize pour que le plateau 8x8 tienne dans l'écran
            float boardWidth = _board.Width * TileSize;
            float boardHeight = _board.Height * TileSize;

            // Aspect ratio portrait : 9:16 (0.5625)
            float aspectRatio = 9f / 16f;

            // Calcule l'orthographicSize pour que le plateau tienne en largeur
            // La largeur visible = orthographicSize * 2 * aspectRatio
            // On veut boardWidth <= orthographicSize * 2 * aspectRatio * 0.9 (marge)
            float requiredSize = boardWidth / (2f * aspectRatio * 0.9f);

            // On veut aussi que la hauteur tienne : boardHeight <= orthographicSize * 2 * 0.9
            float requiredSizeHeight = boardHeight / (2f * 0.9f);

            _camera.orthographicSize = Mathf.Max(requiredSize, requiredSizeHeight);
            _camera.orthographic = true;

            // Centre la caméra sur le plateau
            float centerX = BoardOffset.x + (_board.Width - 1) * TileSize / 2f;
            float centerY = BoardOffset.y + (_board.Height - 1) * TileSize / 2f;
            _camera.transform.position = new Vector3(centerX, centerY, -10f);

            // Fond sombre pour un contraste AAA
            _camera.backgroundColor = new Color(0.1f, 0.05f, 0.15f); // Violet foncé (ambiance esprit)

            Debug.Log($"[BoardView] Caméra portrait configurée : size={_camera.orthographicSize}, aspect={aspectRatio}");
        }

        private void CreateBoardVisuals()
        {
            for (int x = 0; x < _board.Width; x++)
            {
                for (int y = 0; y < _board.Height; y++)
                {
                    CreateTileObject(x, y);
                }
            }
        }

        private void CreateTileObject(int x, int y)
        {
            var tileType = _board.Tiles[x, y];
            var position = GetWorldPosition(x, y);

            GameObject tileObj;

            if (tileType == TileType.Monster || tileType == TileType.Boss)
            {
                // Trouve le monstre qui occupe cette case
                var monster = FindMonsterAt(x, y);
                if (monster != null && monster.Anchor == new Vector2Int(x, y))
                {
                    // Crée un seul objet pour tout le monstre (ancré au coin supérieur gauche)
                    tileObj = CreateMonsterObject(monster);
                }
                else
                {
                    // Case secondaire du monstre : pas d'objet (le monstre est déjà affiché)
                    return;
                }
            }
            else
            {
                // Crée un GameObject simple (pas de prefab requis)
                tileObj = new GameObject($"Tile_{x}_{y}");
                tileObj.transform.position = position;
                tileObj.transform.SetParent(transform, true);
                var renderer = tileObj.AddComponent<SpriteRenderer>();
                renderer.sprite = GetSpriteForTile(tileType);
                // Ne pas tinté — les sprites créature ont déjà leur couleur
                renderer.color = Color.white;
                renderer.sortingOrder = 1; // Au-dessus du fond
            }

            if (tileObj != null)
            {
                tileObj.name = $"Tile_{x}_{y}";
                _tileObjects[x, y] = tileObj;
            }
        }

        private GameObject CreateMonsterObject(MonsterEntity monster)
        {
            var position = GetMonsterWorldPosition(monster);
            
            // Crée un GameObject simple (pas de prefab requis)
            var tileObj = new GameObject($"Monster_{monster.Anchor.x}_{monster.Anchor.y}");
            tileObj.transform.position = position;
            tileObj.transform.SetParent(transform, true);
            
            var renderer = tileObj.AddComponent<SpriteRenderer>();
            renderer.sprite = GetMonsterSprite(monster);
            renderer.color = monster.IsBoss ? Color.red : Color.white;
            renderer.sortingOrder = 2; // Au-dessus des tuiles

            // Ajuste la taille du sprite selon la taille du monstre
            AdjustMonsterSpriteSize(tileObj, monster);

            // Ajoute une barre de PV au-dessus du monstre
            CreateMonsterHPBar(tileObj, monster);

            return tileObj;
        }

        private Vector3 GetMonsterWorldPosition(MonsterEntity monster)
        {
            // Centre du monstre selon sa taille
            float centerX = monster.Anchor.x + (GetMonsterWidth(monster.Size) - 1) / 2f;
            float centerY = monster.Anchor.y + (GetMonsterHeight(monster.Size) - 1) / 2f;

            return new Vector3(
                BoardOffset.x + centerX * TileSize,
                BoardOffset.y + centerY * TileSize,
                0
            );
        }

        private int GetMonsterWidth(MonsterSize size)
        {
            return size switch
            {
                MonsterSize.Size1x1 => 1,
                MonsterSize.Size2x2 => 2,
                MonsterSize.Size3x3 => 3,
                MonsterSize.Size2x1 => 2,
                MonsterSize.Size1x2 => 1,
                MonsterSize.Size3x1 => 3,
                MonsterSize.Size1x3 => 1,
                _ => 1
            };
        }

        private int GetMonsterHeight(MonsterSize size)
        {
            return size switch
            {
                MonsterSize.Size1x1 => 1,
                MonsterSize.Size2x2 => 2,
                MonsterSize.Size3x3 => 3,
                MonsterSize.Size2x1 => 1,
                MonsterSize.Size1x2 => 2,
                MonsterSize.Size3x1 => 1,
                MonsterSize.Size1x3 => 3,
                _ => 1
            };
        }

        private Sprite GetMonsterSprite(MonsterEntity monster)
        {
            if (monster.IsBoss)
                return MonsterLargeSprite;

            return monster.Size switch
            {
                MonsterSize.Size1x1 => MonsterSmallSprite,
                MonsterSize.Size2x2 => MonsterMediumSprite,
                MonsterSize.Size3x3 => MonsterLargeSprite,
                MonsterSize.Size2x1 or MonsterSize.Size3x1 => MonsterWideSprite,
                MonsterSize.Size1x2 or MonsterSize.Size1x3 => MonsterTallSprite,
                _ => MonsterSmallSprite
            };
        }

        private void AdjustMonsterSpriteSize(GameObject obj, MonsterEntity monster)
        {
            var renderer = obj.GetComponent<SpriteRenderer>();
            if (renderer == null || renderer.sprite == null)
                return;

            // Calcule l'échelle nécessaire pour couvrir toutes les cases
            float width = GetMonsterWidth(monster.Size) * TileSize;
            float height = GetMonsterHeight(monster.Size) * TileSize;

            float spriteWidth = renderer.sprite.bounds.size.x;
            float spriteHeight = renderer.sprite.bounds.size.y;

            obj.transform.localScale = new Vector3(
                width / spriteWidth * 0.9f, // 90% pour laisser une marge
                height / spriteHeight * 0.9f,
                1f
            );
        }

        private void CreateMonsterHPBar(GameObject parent, MonsterEntity monster)
        {
            // Crée une barre de PV simple au-dessus du monstre
            var hpBarGo = new GameObject("HPBar");
            hpBarGo.transform.SetParent(parent.transform, false);

            float yOffset = GetMonsterHeight(monster.Size) * TileSize * 0.5f + 0.1f;
            hpBarGo.transform.localPosition = new Vector3(0, yOffset, -0.1f);

            // Fond de la barre (rouge foncé)
            var bg = new GameObject("Background");
            bg.transform.SetParent(hpBarGo.transform, false);
            var bgRenderer = bg.AddComponent<SpriteRenderer>();
            bgRenderer.sprite = null; // Rectangle simple
            bgRenderer.color = new Color(0.3f, 0f, 0f, 0.8f);
            bg.transform.localScale = new Vector3(TileSize * 0.8f, 0.05f, 1f);

            // Barre de PV (vert)
            var fill = new GameObject("Fill");
            fill.transform.SetParent(hpBarGo.transform, false);
            var fillRenderer = fill.AddComponent<SpriteRenderer>();
            fillRenderer.sprite = null;
            fillRenderer.color = Color.green;
            fill.transform.localScale = new Vector3(TileSize * 0.8f * monster.HPPercent, 0.05f, 1f);
            fill.transform.localPosition = new Vector3(-TileSize * 0.4f * (1f - monster.HPPercent), 0, -0.01f);
        }

        private MonsterEntity FindMonsterAt(int x, int y)
        {
            var pos = new Vector2Int(x, y);
            foreach (var monster in _board.Monsters)
            {
                if (monster.ContainsCell(pos))
                    return monster;
            }
            return null;
        }

        private Vector3 GetWorldPosition(int x, int y)
        {
            return new Vector3(
                BoardOffset.x + x * TileSize,
                BoardOffset.y + y * TileSize,
                0
            );
        }

        private Sprite GetSpriteForTile(TileType type)
        {
            if (TileColors.IsGem(type))
            {
                int index = (int)type - 1;
                if (index >= 0 && index < GemSprites.Length)
                    return GemSprites[index];
            }

            switch (type)
            {
                case TileType.LineH: return LineHSprite;
                case TileType.LineV: return LineVSprite;
                case TileType.Bomb: return BombSprite;
                case TileType.ColorBomb: return ColorBombSprite;
                case TileType.MegaBomb: return MegaBombSprite;
                case TileType.Barrier: return BarrierSprite;
                case TileType.Ice: return IceSprite;
                case TileType.Stone: return StoneSprite;
                case TileType.Block: return BlockSprite;
                case TileType.Monster: return MonsterSprite;
                case TileType.Boss: return BossSprite;
                default: return null;
            }
        }

        private Color GetColorForTile(TileType type)
        {
            if (TileColors.IsGem(type))
            {
                int index = (int)type - 1;
                if (index >= 0 && index < GemColors.Length)
                    return GemColors[index];
            }

            return Color.white;
        }

        /// <summary>
        /// Met à jour l'affichage après un changement du plateau.
        /// </summary>
        public void RefreshBoard()
        {
            for (int x = 0; x < _board.Width; x++)
            {
                for (int y = 0; y < _board.Height; y++)
                {
                    UpdateTileObject(x, y);
                }
            }
        }

        private void UpdateTileObject(int x, int y)
        {
            var tileType = _board.Tiles[x, y];
            var tileObj = _tileObjects[x, y];

            if (tileObj == null)
            {
                CreateTileObject(x, y);
                return;
            }

            // Met à jour le sprite et la couleur
            var renderer = tileObj.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                renderer.sprite = GetSpriteForTile(tileType);
                renderer.color = GetColorForTile(tileType);
            }

            // Met à jour la position (pour les animations de chute)
            var targetPos = GetWorldPosition(x, y);
            if (tileObj.transform.position != targetPos)
            {
                StartCoroutine(AnimateFall(tileObj, targetPos));
            }
        }

        private System.Collections.IEnumerator AnimateFall(GameObject obj, Vector3 target)
        {
            float elapsed = 0;
            Vector3 start = obj.transform.position;

            while (elapsed < FallDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / FallDuration;
                // Easing out bounce pour un effet AAA
                t = EaseOutBounce(t);
                obj.transform.position = Vector3.Lerp(start, target, t);
                yield return null;
            }

            obj.transform.position = target;
        }

        private float EaseOutBounce(float t)
        {
            if (t < 1 / 2.75f)
                return 7.5625f * t * t;
            if (t < 2 / 2.75f)
            {
                t -= 1.5f / 2.75f;
                return 7.5625f * t * t + 0.75f;
            }
            if (t < 2.5 / 2.75f)
            {
                t -= 2.25f / 2.75f;
                return 7.5625f * t * t + 0.9375f;
            }
            t -= 2.625f / 2.75f;
            return 7.5625f * t * t + 0.984375f;
        }

        /// <summary>
        /// Anime un swap entre deux tuiles.
        /// </summary>
        public System.Collections.IEnumerator AnimateSwap(Vector2Int a, Vector2Int b)
        {
            var objA = _tileObjects[a.x, a.y];
            var objB = _tileObjects[b.x, b.y];

            if (objA == null || objB == null)
                yield break;

            var posA = objA.transform.position;
            var posB = objB.transform.position;

            float elapsed = 0;
            while (elapsed < SwapDuration)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / SwapDuration;
                t = EaseInOutCubic(t);

                objA.transform.position = Vector3.Lerp(posA, posB, t);
                objB.transform.position = Vector3.Lerp(posB, posA, t);

                yield return null;
            }

            objA.transform.position = posB;
            objB.transform.position = posA;

            // Échange les références
            _tileObjects[a.x, a.y] = objB;
            _tileObjects[b.x, b.y] = objA;
        }

        private float EaseInOutCubic(float t)
        {
            return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
        }

        /// <summary>
        /// Anime la destruction de tuiles matchées.
        /// </summary>
        public System.Collections.IEnumerator AnimateMatch(List<Vector2Int> tiles)
        {
            // Flash blanc sur les tuiles matchées
            foreach (var pos in tiles)
            {
                var obj = _tileObjects[pos.x, pos.y];
                if (obj != null)
                {
                    var renderer = obj.GetComponent<SpriteRenderer>();
                    if (renderer != null)
                    {
                        StartCoroutine(FlashTile(renderer));
                    }
                }
            }

            yield return new WaitForSeconds(MatchFlashDuration);

            // Scale down et destruction
            foreach (var pos in tiles)
            {
                var obj = _tileObjects[pos.x, pos.y];
                if (obj != null)
                {
                    StartCoroutine(DestroyTile(obj));
                }
            }

            yield return new WaitForSeconds(0.2f);
        }

        private System.Collections.IEnumerator FlashTile(SpriteRenderer renderer)
        {
            Color original = renderer.color;
            renderer.color = Color.white;
            yield return new WaitForSeconds(MatchFlashDuration / 2);
            renderer.color = original;
        }

        private System.Collections.IEnumerator DestroyTile(GameObject obj)
        {
            float elapsed = 0;
            Vector3 originalScale = obj.transform.localScale;

            while (elapsed < 0.2f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.2f;
                obj.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);
                yield return null;
            }

            Destroy(obj);
        }

        /// <summary>
        /// Anime les dégâts sur un monstre.
        /// </summary>
        public System.Collections.IEnumerator AnimateMonsterDamage(Vector2Int pos, int damage)
        {
            var obj = _tileObjects[pos.x, pos.y];
            if (obj == null)
                yield break;

            // Shake + flash rouge
            var renderer = obj.GetComponent<SpriteRenderer>();
            if (renderer != null)
            {
                Color original = renderer.color;
                renderer.color = Color.red;

                Vector3 originalPos = obj.transform.position;
                float elapsed = 0;

                while (elapsed < 0.3f)
                {
                    elapsed += Time.deltaTime;
                    float shake = Mathf.Sin(elapsed * 50f) * 0.1f;
                    obj.transform.position = originalPos + new Vector3(shake, 0, 0);
                    yield return null;
                }

                obj.transform.position = originalPos;
                renderer.color = original;
            }

            // Affiche le nombre de dégâts
            ShowDamageNumber(pos, damage);
        }

        private void ShowDamageNumber(Vector2Int pos, int damage)
        {
            // Crée un texte de dégâts flottant (à implémenter avec TextMeshPro)
            Debug.Log($"[BoardView] {damage} dégâts à {pos}");
        }

        /// <summary>
        /// Anime la mort d'un monstre.
        /// </summary>
        public System.Collections.IEnumerator AnimateMonsterDeath(Vector2Int pos)
        {
            var obj = _tileObjects[pos.x, pos.y];
            if (obj == null)
                yield break;

            // Explosion de particules + scale down
            float elapsed = 0;
            Vector3 originalScale = obj.transform.localScale;

            while (elapsed < 0.4f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.4f;

                // Rotation + scale
                obj.transform.Rotate(0, 0, 360 * Time.deltaTime);
                obj.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, t);

                // Fade out
                var renderer = obj.GetComponent<SpriteRenderer>();
                if (renderer != null)
                {
                    Color c = renderer.color;
                    c.a = 1f - t;
                    renderer.color = c;
                }

                yield return null;
            }

            Destroy(obj);
        }

        /// <summary>
        /// Anime l'utilisation d'un sort.
        /// </summary>
        public System.Collections.IEnumerator AnimateSkill(Vector2Int pos, TileType effect)
        {
            // Crée un effet visuel de sort
            var skillObj = new GameObject("SkillEffect");
            skillObj.transform.position = GetWorldPosition(pos.x, pos.y);

            var renderer = skillObj.AddComponent<SpriteRenderer>();
            renderer.sprite = GetSpriteForTile(effect);
            renderer.color = new Color(1f, 1f, 1f, 0.8f);
            renderer.sortingOrder = 100;

            // Expansion + fade
            float elapsed = 0;
            while (elapsed < 0.5f)
            {
                elapsed += Time.deltaTime;
                float t = elapsed / 0.5f;

                skillObj.transform.localScale = Vector3.one * (1f + t * 2f);
                Color c = renderer.color;
                c.a = 0.8f * (1f - t);
                renderer.color = c;

                yield return null;
            }

            Destroy(skillObj);
        }
    }
}