using System.Collections.Generic;
using UnityEngine;
using SpiritLantern.Core;
using SpiritLantern.Data;

namespace SpiritLantern.UI
{
    /// <summary>
    /// Affichage du plateau de jeu avec sprites, animations et feedback visuel.
    /// </summary>
    public class BoardView : MonoBehaviour
    {
        [Header("Configuration")]
        public float TileSize = 1.0f;
        public Vector2 BoardOffset = new Vector2(-3.5f, -3.5f);

        [Header("Prefabs")]
        public GameObject TilePrefab;
        public GameObject MonsterPrefab;
        public GameObject BossPrefab;

        [Header("Sprites")]
        public Sprite[] GemSprites; // Red, Green, Blue, Yellow, Purple, White, Orange
        public Sprite LineHSprite;
        public Sprite LineVSprite;
        public Sprite SeekerSprite;
        public Sprite BombSprite;
        public Sprite ColorBombSprite;
        public Sprite MegaBombSprite;
        public Sprite BarrierSprite;
        public Sprite IceSprite;
        public Sprite StoneSprite;

        [Header("Animations")]
        public float SwapDuration = 0.2f;
        public float FallDuration = 0.3f;
        public float MatchFlashDuration = 0.15f;

        private GameObject[,] _tileObjects;
        private Board _board;
        private Camera _camera;

        // Couleurs AAA pour les gemmes
        private static readonly Color[] GemColors = {
            new Color(1f, 0.3f, 0.3f),      // Red - Feu
            new Color(0.3f, 1f, 0.4f),      // Green - Nature
            new Color(0.3f, 0.6f, 1f),      // Blue - Eau
            new Color(1f, 0.9f, 0.3f),      // Yellow - Foudre
            new Color(0.8f, 0.4f, 1f),      // Purple - Ombre
            new Color(1f, 1f, 1f),          // White - Lumière
            new Color(1f, 0.6f, 0.2f)       // Orange - Terre
        };

        public void Initialize(Board board)
        {
            _board = board;
            _camera = Camera.main;
            _tileObjects = new GameObject[_board.Width, _board.Height];

            CreateBoardVisuals();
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

            if (tileType == TileType.Monster)
            {
                tileObj = Instantiate(MonsterPrefab, position, Quaternion.identity, transform);
            }
            else if (tileType == TileType.Boss)
            {
                tileObj = Instantiate(BossPrefab, position, Quaternion.identity, transform);
            }
            else
            {
                tileObj = Instantiate(TilePrefab, position, Quaternion.identity, transform);
                var renderer = tileObj.GetComponent<SpriteRenderer>();
                renderer.sprite = GetSpriteForTile(tileType);
                renderer.color = GetColorForTile(tileType);
            }

            tileObj.name = $"Tile_{x}_{y}";
            _tileObjects[x, y] = tileObj;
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
                case TileType.Seeker: return SeekerSprite;
                case TileType.Bomb: return BombSprite;
                case TileType.ColorBomb: return ColorBombSprite;
                case TileType.MegaBomb: return MegaBombSprite;
                case TileType.Barrier: return BarrierSprite;
                case TileType.Ice: return IceSprite;
                case TileType.Stone: return StoneSprite;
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