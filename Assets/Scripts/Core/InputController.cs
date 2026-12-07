using UnityEngine;
using SpiritLantern.Core;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Gestion des entrées du joueur (souris, tactile, manette).
    /// </summary>
    public class InputController : MonoBehaviour
    {
        [Header("Configuration")]
        public float SwipeThreshold = 0.3f;
        public LayerMask TileLayer;

        private Camera _camera;
        private Vector2Int? _selectedTile;
        private Vector2 _touchStartPos;
        private bool _isDragging;

        private void Start()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsPlayerTurn)
                return;

            HandleMouseInput();
            HandleTouchInput();
        }

        private void HandleMouseInput()
        {
            if (Input.GetMouseButtonDown(0))
            {
                var tile = GetTileAtPosition(Input.mousePosition);
                if (tile.HasValue)
                {
                    _selectedTile = tile;
                    _touchStartPos = Input.mousePosition;
                    _isDragging = true;
                }
            }

            if (Input.GetMouseButtonUp(0) && _isDragging)
            {
                _isDragging = false;

                if (_selectedTile.HasValue)
                {
                    var endTile = GetTileAtPosition(Input.mousePosition);
                    if (endTile.HasValue && endTile.Value != _selectedTile.Value)
                    {
                        // Tente un swap
                        if (GameManager.Instance.Board.IsAdjacent(_selectedTile.Value, endTile.Value))
                        {
                            GameManager.Instance.TryPlayerMove(_selectedTile.Value, endTile.Value);
                        }
                    }

                    _selectedTile = null;
                }
            }
        }

        private void HandleTouchInput()
        {
            if (Input.touchCount == 0)
                return;

            var touch = Input.GetTouch(0);

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    var tile = GetTileAtPosition(touch.position);
                    if (tile.HasValue)
                    {
                        _selectedTile = tile;
                        _touchStartPos = touch.position;
                        _isDragging = true;
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (_isDragging && _selectedTile.HasValue)
                    {
                        var endTile = GetTileAtPosition(touch.position);
                        if (endTile.HasValue && endTile.Value != _selectedTile.Value)
                        {
                            if (GameManager.Instance.Board.IsAdjacent(_selectedTile.Value, endTile.Value))
                            {
                                GameManager.Instance.TryPlayerMove(_selectedTile.Value, endTile.Value);
                            }
                        }
                    }

                    _selectedTile = null;
                    _isDragging = false;
                    break;
            }
        }

        private Vector2Int? GetTileAtPosition(Vector2 screenPosition)
        {
            var worldPos = _camera.ScreenToWorldPoint(screenPosition);
            worldPos.z = 0;

            // Convertit la position monde en coordonnées de grille
            // Doit correspondre à BoardView.TileSize et BoardOffset
            float tileSize = 0.8f; // Mode portrait
            Vector2 boardOffset = new Vector2(-2.8f, -2.8f); // Mode portrait

            int x = Mathf.RoundToInt((worldPos.x - boardOffset.x) / tileSize);
            int y = Mathf.RoundToInt((worldPos.y - boardOffset.y) / tileSize);

            var board = GameManager.Instance.Board;
            if (x >= 0 && x < board.Width && y >= 0 && y < board.Height)
            {
                return new Vector2Int(x, y);
            }

            return null;
        }

        /// <summary>
        /// Gère le swipe pour le match-3.
        /// </summary>
        private void HandleSwipe(Vector2 start, Vector2 end)
        {
            var delta = end - start;
            if (delta.magnitude < SwipeThreshold)
                return;

            var startTile = GetTileAtPosition(start);
            if (!startTile.HasValue)
                return;

            // Détermine la direction du swipe
            Vector2Int direction;
            if (Mathf.Abs(delta.x) > Mathf.Abs(delta.y))
            {
                direction = delta.x > 0 ? Vector2Int.right : Vector2Int.left;
            }
            else
            {
                direction = delta.y > 0 ? Vector2Int.up : Vector2Int.down;
            }

            var endTile = startTile.Value + direction;
            if (GameManager.Instance.Board.IsValidPosition(endTile))
            {
                GameManager.Instance.TryPlayerMove(startTile.Value, endTile);
            }
        }
    }
}