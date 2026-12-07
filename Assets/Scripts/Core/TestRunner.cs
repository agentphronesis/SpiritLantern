using UnityEngine;
using SpiritLantern.Core;
using SpiritLantern.Data;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Script de test pour valider le jeu.
    /// </summary>
    public class TestRunner : MonoBehaviour
    {
        [Header("Configuration")]
        public bool RunTestsOnStart = true;
        public bool VerboseLogging = true;

        private void Start()
        {
            if (RunTestsOnStart)
            {
                RunAllTests();
            }
        }

        public void RunAllTests()
        {
            Debug.Log("=== DÉBUT DES TESTS SPIRIT LANTERN ===");

            TestBoardCreation();
            TestMatchDetection();
            TestSwapValidation();
            TestSpecialTiles();
            TestMonsterDamage();
            TestMonsterSizes();
            TestComboLimitation();
            TestLevelGeneration();
            TestPlayerProgression();

            Debug.Log("=== FIN DES TESTS ===");
        }

        private void TestBoardCreation()
        {
            Log("Test: Création du plateau");

            var level = new LevelData
            {
                LevelId = 1,
                Width = 8,
                Height = 8,
                Layout = LayoutKind.Full
            };

            var board = new Board(level, seed: 42);

            Assert(board.Width == 8, "Largeur du plateau");
            Assert(board.Height == 8, "Hauteur du plateau");
            Assert(board.Tiles != null, "Tuiles initialisées");

            // Vérifie qu'il n'y a pas de matchs initiaux
            int initialMatches = 0;
            for (int x = 0; x < board.Width; x++)
                for (int y = 0; y < board.Height; y++)
                    if (board.HasMatchAt(new Vector2Int(x, y)))
                        initialMatches++;

            Assert(initialMatches == 0, $"Pas de matchs initiaux ({initialMatches} trouvés)");
        }

        private void TestMatchDetection()
        {
            Log("Test: Détection de matchs");

            var level = new LevelData { Width = 8, Height = 8 };
            var board = new Board(level, seed: 42);

            // Force un match horizontal
            board.Tiles[0, 0] = TileType.OrangeRed;
            board.Tiles[1, 0] = TileType.OrangeRed;
            board.Tiles[2, 0] = TileType.OrangeRed;

            Assert(board.HasMatchAt(new Vector2Int(0, 0)), "Match horizontal détecté");
            Assert(board.HasMatchAt(new Vector2Int(1, 0)), "Match horizontal détecté (centre)");
            Assert(board.HasMatchAt(new Vector2Int(2, 0)), "Match horizontal détecté (fin)");

            // Force un match vertical
            board.Tiles[5, 5] = TileType.DodgerBlue;
            board.Tiles[5, 6] = TileType.DodgerBlue;
            board.Tiles[5, 7] = TileType.DodgerBlue;

            Assert(board.HasMatchAt(new Vector2Int(5, 5)), "Match vertical détecté");
        }

        private void TestSwapValidation()
        {
            Log("Test: Validation des swaps");

            var level = new LevelData { Width = 8, Height = 8 };
            var board = new Board(level, seed: 42);

            // Prépare un swap valide
            board.Tiles[0, 0] = TileType.OrangeRed;
            board.Tiles[1, 0] = TileType.OrangeRed;
            board.Tiles[2, 0] = TileType.DodgerBlue;
            board.Tiles[2, 1] = TileType.OrangeRed;

            // Swap (2,0) avec (2,1) devrait créer un match
            bool canSwap = board.TrySwap(new Vector2Int(2, 0), new Vector2Int(2, 1));
            Assert(canSwap, "Swap valide accepté");

            // Swap invalide (cases non adjacentes)
            bool invalidSwap = board.TrySwap(new Vector2Int(0, 0), new Vector2Int(7, 7));
            Assert(!invalidSwap, "Swap non adjacent rejeté");
        }

        private void TestSpecialTiles()
        {
            Log("Test: Tuiles spéciales");

            var level = new LevelData { Width = 8, Height = 8 };
            var board = new Board(level, seed: 42);

            // Test bombe (match 5)
            for (int i = 0; i < 5; i++)
                board.Tiles[i, 0] = TileType.OrangeRed;

            var results = board.ResolveMatches();
            Assert(results.Count > 0, "Match 5 résolu");

            // Test chasseuse (match 4)
            board = new Board(level, seed: 42);
            for (int i = 0; i < 4; i++)
                board.Tiles[i, 0] = TileType.DodgerBlue;

            results = board.ResolveMatches();
            Assert(results.Count > 0, "Match 4 résolu");
        }

        private void TestMonsterDamage()
        {
            Log("Test: Dégâts aux monstres");

            var level = new LevelData { Width = 8, Height = 8 };
            level.Monsters.Add(new MonsterSpawn { X = 4, Y = 4, HP = 5, Kind = MonsterKind.Contagion });

            var board = new Board(level, seed: 42);

            Assert(board.Tiles[4, 4] == TileType.Monster, "Monstre spawné");
            Assert(board.TileHP[4, 4] == 5, "PV du monstre corrects");

            // Crée un match adjacent au monstre
            board.Tiles[3, 3] = TileType.OrangeRed;
            board.Tiles[3, 4] = TileType.OrangeRed;
            board.Tiles[3, 5] = TileType.OrangeRed;

            var results = board.ResolveMatches();
            Assert(results.Count > 0, "Match résolu");

            // Vérifie les dégâts
            if (results[0].MonsterDamage.Count > 0)
            {
                var killed = board.DamageMonsters(results[0].MonsterDamage);
                Log($"Monstres tués : {killed.Count}");
            }
        }

        private void TestMonsterSizes()
        {
            Log("Test: Tailles de monstres");

            var level = new LevelData { Width = 8, Height = 8 };
            level.Monsters.Add(new MonsterSpawn { X = 0, Y = 0, HP = 5, Kind = MonsterKind.Contagion, Size = MonsterSize.Size1x1 });
            level.Monsters.Add(new MonsterSpawn { X = 2, Y = 2, HP = 10, Kind = MonsterKind.Gloutonnerie, Size = MonsterSize.Size2x2 });
            level.Monsters.Add(new MonsterSpawn { X = 5, Y = 5, HP = 15, Kind = MonsterKind.Entrave, Size = MonsterSize.Size3x3 });

            var board = new Board(level, seed: 42);

            Assert(board.Monsters.Count == 3, "3 monstres spawnés");

            // Vérifie le 1x1
            var small = board.Monsters.Find(m => m.Size == MonsterSize.Size1x1);
            Assert(small != null, "Petit monstre trouvé");
            Assert(small.OccupiedCells.Count == 1, "1 case occupée");

            // Vérifie le 2x2
            var medium = board.Monsters.Find(m => m.Size == MonsterSize.Size2x2);
            Assert(medium != null, "Moyen monstre trouvé");
            Assert(medium.OccupiedCells.Count == 4, "4 cases occupées");

            // Vérifie le 3x3
            var large = board.Monsters.Find(m => m.Size == MonsterSize.Size3x3);
            Assert(large != null, "Gros monstre trouvé");
            Assert(large.OccupiedCells.Count == 9, "9 cases occupées");

            // Vérifie que les cases sont bien marquées
            Assert(board.Tiles[0, 0] == TileType.Monster, "Case 1x1 marquée");
            Assert(board.Tiles[2, 2] == TileType.Monster, "Case 2x2 marquée");
            Assert(board.Tiles[5, 5] == TileType.Monster, "Case 3x3 marquée");
            Assert(board.Tiles[6, 6] == TileType.Monster, "Case 3x3 (2) marquée");
        }

        private void TestComboLimitation()
        {
            Log("Test: Limitation des combos");

            var level = new LevelData { Width = 8, Height = 8 };
            var board = new Board(level, seed: 42);

            // Vérifie que les cascades sont limitées
            Assert(Board.MaxCascades == 3, "Maximum 3 cascades");
            Assert(Board.MaxMatchesPerTurn == 5, "Maximum 5 matchs par tour");

            // Crée une situation de cascade
            for (int i = 0; i < 10; i++)
            {
                board.Tiles[i % 8, i / 8] = TileType.OrangeRed;
                board.Tiles[(i + 1) % 8, i / 8] = TileType.OrangeRed;
                board.Tiles[(i + 2) % 8, i / 8] = TileType.OrangeRed;
            }

            var results = board.ResolveMatches();
            Assert(results.Count <= Board.MaxCascades, $"Cascades limitées ({results.Count} <= {Board.MaxCascades})");
        }

        private void TestLevelGeneration()
        {
            Log("Test: Génération des niveaux");

            var levelManager = new GameObject().AddComponent<LevelManager>();
            levelManager.GenerateLevels();

            Assert(levelManager.Levels.Count == 100, "100 niveaux générés");

            // Vérifie les boss levels
            int bossCount = 0;
            foreach (var level in levelManager.Levels)
            {
                if (level.IsBossLevel)
                    bossCount++;
            }

            Assert(bossCount == 10, $"10 niveaux de boss ({bossCount} trouvés)");

            // Vérifie la progression de la difficulté
            Assert(levelManager.Levels[0].TargetScore < levelManager.Levels[99].TargetScore,
                "Difficulté progressive");

            Destroy(levelManager.gameObject);
        }

        private void TestPlayerProgression()
        {
            Log("Test: Progression du joueur");

            var player = new PlayerData();

            Assert(player.HP == 20, "PV initiaux");
            Assert(player.Mana == 0, "Mana initial");
            Assert(player.Level == 1, "Niveau initial");

            // Test gain d'XP
            player.GainXP(100);
            Assert(player.Level == 2, "Niveau supérieur après 100 XP");
            Assert(player.MaxHP == 22, "PV max augmentés");

            // Test sorts
            Assert(player.Skills.Count == 3, "3 sorts disponibles");
            Assert(!player.HasEnoughMana(0), "Pas assez de mana au départ");

            player.Mana = 50;
            Assert(player.HasEnoughMana(0), "Assez de mana après recharge");

            player.ConsumeMana(0);
            Assert(player.Mana == 20, "Mana consommé correctement");
        }

        private void Assert(bool condition, string testName)
        {
            if (condition)
            {
                if (VerboseLogging)
                    Debug.Log($"[TEST PASS] {testName}");
            }
            else
            {
                Debug.LogError($"[TEST FAIL] {testName}");
            }
        }

        private void Log(string message)
        {
            if (VerboseLogging)
                Debug.Log($"[TEST] {message}");
        }
    }
}