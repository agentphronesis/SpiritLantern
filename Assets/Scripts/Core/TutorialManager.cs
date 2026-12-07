using System.Collections.Generic;
using UnityEngine;
using SpiritLantern.Data;

namespace SpiritLantern.Core
{
    /// <summary>
    /// Gestionnaire de tutoriels pour chaque mécanique du jeu.
    /// Affiche un tutoriel quand une mécanique apparaît pour la première fois.
    /// </summary>
    public class TutorialManager : MonoBehaviour
    {
        public static TutorialManager Instance { get; private set; }

        [Header("Configuration")]
        public bool TutorialsEnabled = true;
        public bool ShowOnlyOnce = true;

        [Header("État")]
        public HashSet<string> SeenTutorials = new HashSet<string>();
        public string CurrentTutorial = null;
        public bool IsTutorialActive = false;

        // Événements
        public System.Action<string> OnTutorialShown;
        public System.Action<string> OnTutorialDismissed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadSeenTutorials();
        }

        /// <summary>
        /// Vérifie et affiche le tutoriel pour une mécanique si c'est la première fois.
        /// </summary>
        public void CheckAndShowTutorial(string mechanicId)
        {
            if (!TutorialsEnabled || IsTutorialActive)
                return;

            if (ShowOnlyOnce && SeenTutorials.Contains(mechanicId))
                return;

            ShowTutorial(mechanicId);
        }

        /// <summary>
        /// Affiche un tutoriel pour une mécanique.
        /// </summary>
        public void ShowTutorial(string mechanicId)
        {
            if (!TutorialsEnabled)
                return;

            var tutorial = GetTutorialContent(mechanicId);
            if (tutorial == null)
                return;

            CurrentTutorial = mechanicId;
            IsTutorialActive = true;

            SeenTutorials.Add(mechanicId);
            SaveSeenTutorials();

            OnTutorialShown?.Invoke(mechanicId);

            Debug.Log($"[TutorialManager] Tutoriel affiché : {mechanicId}");
        }

        /// <summary>
        /// Ferme le tutoriel actuel.
        /// </summary>
        public void DismissTutorial()
        {
            if (!IsTutorialActive)
                return;

            string dismissed = CurrentTutorial;
            CurrentTutorial = null;
            IsTutorialActive = false;

            OnTutorialDismissed?.Invoke(dismissed);

            Debug.Log($"[TutorialManager] Tutoriel fermé : {dismissed}");
        }

        /// <summary>
        /// Retourne le contenu du tutoriel pour une mécanique.
        /// </summary>
        public TutorialContent GetTutorialContent(string mechanicId)
        {
            return mechanicId switch
            {
                // Mécaniques de base
                "swap" => new TutorialContent
                {
                    Title = "SWAP",
                    Description = "Glissez un esprit vers un voisin pour en aligner 3 !",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                "match3" => new TutorialContent
                {
                    Title = "MATCH 3",
                    Description = "Alignez 3 esprits identiques pour les détruire et marquer des points !",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                "match4" => new TutorialContent
                {
                    Title = "MATCH 4 : CHASSEUSE !",
                    Description = "Match de 4 : CHASSEUSE ! Elle frappe 4 tuiles au hasard sur le plateau.",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                "match5" => new TutorialContent
                {
                    Title = "MATCH 5 : BOMBE !",
                    Description = "Match de 5 : BOMBE ! Elle détruit les 9 tuiles autour d'elle.",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                "matchTL" => new TutorialContent
                {
                    Title = "MATCH EN T OU L : BOMBE !",
                    Description = "Match en T ou en L : BOMBE ! Elle détruit les 8 tuiles autour d'elle.",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                "fusion" => new TutorialContent
                {
                    Title = "FUSION DE SPÉCIALES",
                    Description = "Échangez DEUX tuiles spéciales entre elles : fusion dévastatrice garantie !",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                "bomb" => new TutorialContent
                {
                    Title = "BOMBE",
                    Description = "La bombe détruit les 9 cases autour d'elle. Utilisez-la stratégiquement !",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                "line" => new TutorialContent
                {
                    Title = "LIGNE",
                    Description = "Les tuiles ligne détruisent toute une ligne ou colonne. Créez-les avec des matchs de 4 !",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                "colorBomb" => new TutorialContent
                {
                    Title = "BOMBE COULEUR",
                    Description = "La bombe couleur détruit toutes les gemmes d'une couleur. Créez-la avec un match de 5 en ligne !",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                // Monstres
                "monster" => new TutorialContent
                {
                    Title = "MONSTRE !",
                    Description = "Un monstre bloque le plateau et vous attaque ! Matchez des gemmes ADJACENTES à lui pour le blesser (1 dégât par gemme, match-3 = 3 dégâts).",
                    Highlight = TutorialHighlight.Monster,
                    Duration = 6f
                },

                "monster_contagion" => new TutorialContent
                {
                    Title = "CONTAGION",
                    Description = "La Contagion transforme vos gemmes en pierre ! Tuez-la rapidement avant qu'elle ne propage.",
                    Highlight = TutorialHighlight.Monster,
                    Duration = 5f
                },

                "monster_gloutonnerie" => new TutorialContent
                {
                    Title = "GLOUTONNERIE",
                    Description = "La Gloutonnerie mange vos tuiles spéciales ! Ne laissez pas de spéciales à côté d'elle.",
                    Highlight = TutorialHighlight.Monster,
                    Duration = 5f
                },

                "monster_entrave" => new TutorialContent
                {
                    Title = "ENTRAVE",
                    Description = "L'Entrave bloque une colonne avec des barrières ! Détruisez-la pour libérer le passage.",
                    Highlight = TutorialHighlight.Monster,
                    Duration = 5f
                },

                "monster_malediction" => new TutorialContent
                {
                    Title = "MALÉDICTION",
                    Description = "La Malédiction réduit vos dégâts ! Tuez-la pour retrouver votre puissance.",
                    Highlight = TutorialHighlight.Monster,
                    Duration = 5f
                },

                "monster_sanglot" => new TutorialContent
                {
                    Title = "SANGLOT",
                    Description = "Le Sanglot vole vos coups ! Chaque tour, vous perdez 1 coup de plus.",
                    Highlight = TutorialHighlight.Monster,
                    Duration = 5f
                },

                // Boss
                "boss" => new TutorialContent
                {
                    Title = "NIVEAU BOSS",
                    Description = "BOSS LEVEL : cible élevée ! Abusez des tuiles spéciales pour vaincre le boss.",
                    Highlight = TutorialHighlight.Boss,
                    Duration = 6f
                },

                "boss_morphi" => new TutorialContent
                {
                    Title = "MORPHI",
                    Description = "MorPhi, le fantôme thaï ! Il attaque en zone et détruit les gemmes autour de lui.",
                    Highlight = TutorialHighlight.Boss,
                    Duration = 5f
                },

                "boss_khruba" => new TutorialContent
                {
                    Title = "KHRUBA",
                    Description = "KhruBa, le moine thaï ! Il soigne les autres monstres et applique des malédictions.",
                    Highlight = TutorialHighlight.Boss,
                    Duration = 5f
                },

                "boss_mhophee" => new TutorialContent
                {
                    Title = "MHOPHEE",
                    Description = "MhoPhee, l'esprit thaï ! Il invoque des petits monstres pour vous submerger.",
                    Highlight = TutorialHighlight.Boss,
                    Duration = 5f
                },

                // Progression
                "draft" => new TutorialContent
                {
                    Title = "DRAFT",
                    Description = "Level up ! Choisissez 1 item sur 3. Le nom et la rareté affichés sont exactement ce que vous obtenez.",
                    Highlight = TutorialHighlight.Draft,
                    Duration = 6f
                },

                "inventory" => new TutorialContent
                {
                    Title = "INVENTAIRE",
                    Description = "Touchez un item du coffre pour l'équiper. Touchez un slot équipé pour le retirer. FORGE pour crafter.",
                    Highlight = TutorialHighlight.Inventory,
                    Duration = 5f
                },

                "squares" => new TutorialContent
                {
                    Title = "TOILE PARAGON",
                    Description = "Touchez un nœud pour dépenser un point de Mérite. Touchez le bouton rotate pour tourner le carré et connecter ses portes aux voisins.",
                    Highlight = TutorialHighlight.Squares,
                    Duration = 6f
                },

                "mana" => new TutorialContent
                {
                    Title = "MANA",
                    Description = "Le mana (barre bleue) se recharge en créant des tuiles spéciales. Utilisez-le pour lancer des sorts !",
                    Highlight = TutorialHighlight.Mana,
                    Duration = 5f
                },

                "skills" => new TutorialContent
                {
                    Title = "SORTS",
                    Description = "Glissez une icône de sort sur le plateau pour la lancer. Le mana se recharge en créant des tuiles spéciales.",
                    Highlight = TutorialHighlight.Skills,
                    Duration = 5f
                },

                // Objectifs
                "objective_score" => new TutorialContent
                {
                    Title = "OBJECTIF : SCORE",
                    Description = "Atteignez le score cible avant de manquer de coups ! Utilisez les cascades et les spéciales pour maximiser vos points.",
                    Highlight = TutorialHighlight.Score,
                    Duration = 5f
                },

                "objective_clear" => new TutorialContent
                {
                    Title = "OBJECTIF : DÉTRUIRE",
                    Description = "Détruisez le nombre requis de tuiles d'un type spécifique. Concentrez-vous sur cette couleur !",
                    Highlight = TutorialHighlight.Board,
                    Duration = 5f
                },

                "objective_monsters" => new TutorialContent
                {
                    Title = "OBJECTIF : MONSTRES",
                    Description = "Vainquez tous les monstres du plateau ! Matchez des gemmes adjacentes pour les blesser.",
                    Highlight = TutorialHighlight.Monster,
                    Duration = 5f
                },

                "objective_boss" => new TutorialContent
                {
                    Title = "OBJECTIF : BOSS",
                    Description = "Vainquez le boss ! Ses PV sont affichés en rouge. Répétez les attaques jusqu'à le détruire.",
                    Highlight = TutorialHighlight.Boss,
                    Duration = 5f
                },

                _ => null
            };
        }

        /// <summary>
        /// Vérifie les mécaniques présentes dans le niveau et affiche les tutoriels appropriés.
        /// </summary>
        public void CheckLevelMechanics(LevelData level)
        {
            // Swap et match-3 (toujours présents au niveau 1)
            if (level.LevelId == 1)
            {
                CheckAndShowTutorial("swap");
                CheckAndShowTutorial("match3");
                CheckAndShowTutorial("objective_score");
            }

            // Match-4 et match-5 (niveau 2+)
            if (level.LevelId >= 2)
            {
                CheckAndShowTutorial("match4");
                CheckAndShowTutorial("match5");
            }

            // Match T/L (niveau 3+)
            if (level.LevelId >= 3)
            {
                CheckAndShowTutorial("matchTL");
            }

            // Fusion (niveau 4+)
            if (level.LevelId >= 4)
            {
                CheckAndShowTutorial("fusion");
            }

            // Bombes et lignes (niveau 5+)
            if (level.LevelId >= 5)
            {
                CheckAndShowTutorial("bomb");
                CheckAndShowTutorial("line");
            }

            // Bombe couleur (niveau 6+)
            if (level.LevelId >= 6)
            {
                CheckAndShowTutorial("colorBomb");
            }

            // Monstres (niveau 5+)
            if (level.Monsters.Count > 0)
            {
                CheckAndShowTutorial("monster");
                CheckAndShowTutorial("objective_monsters");

                // Types de monstres spécifiques
                foreach (var monster in level.Monsters)
                {
                    switch (monster.Kind)
                    {
                        case MonsterKind.Contagion:
                            CheckAndShowTutorial("monster_contagion");
                            break;
                        case MonsterKind.Gloutonnerie:
                            CheckAndShowTutorial("monster_gloutonnerie");
                            break;
                        case MonsterKind.Entrave:
                            CheckAndShowTutorial("monster_entrave");
                            break;
                        case MonsterKind.Malediction:
                            CheckAndShowTutorial("monster_malediction");
                            break;
                        case MonsterKind.Sanglot:
                            CheckAndShowTutorial("monster_sanglot");
                            break;
                    }
                }
            }

            // Boss (niveau 10+)
            if (level.IsBossLevel)
            {
                CheckAndShowTutorial("boss");
                CheckAndShowTutorial("objective_boss");

                // Types de boss spécifiques
                switch (level.BossName)
                {
                    case "MorPhi":
                        CheckAndShowTutorial("boss_morphi");
                        break;
                    case "KhruBa":
                        CheckAndShowTutorial("boss_khruba");
                        break;
                    case "MhoPhee":
                        CheckAndShowTutorial("boss_mhophee");
                        break;
                }
            }

            // Mana et sorts (niveau 3+)
            if (level.LevelId >= 3)
            {
                CheckAndShowTutorial("mana");
                CheckAndShowTutorial("skills");
            }

            // Draft (niveau 2+)
            if (level.LevelId >= 2)
            {
                CheckAndShowTutorial("draft");
            }

            // Inventaire (niveau 4+)
            if (level.LevelId >= 4)
            {
                CheckAndShowTutorial("inventory");
            }

            // Squares (niveau 6+)
            if (level.LevelId >= 6)
            {
                CheckAndShowTutorial("squares");
            }

            // Objectifs variés
            switch (level.Objective)
            {
                case ObjectiveType.ClearTiles:
                    CheckAndShowTutorial("objective_clear");
                    break;
                case ObjectiveType.DefeatMonsters:
                    CheckAndShowTutorial("objective_monsters");
                    break;
                case ObjectiveType.DefeatBoss:
                    CheckAndShowTutorial("objective_boss");
                    break;
            }
        }

        /// <summary>
        /// Sauvegarde les tutoriels vus.
        /// </summary>
        private void SaveSeenTutorials()
        {
            var list = new List<string>(SeenTutorials);
            var json = JsonUtility.ToJson(new TutorialSaveData { SeenTutorials = list });
            PlayerPrefs.SetString("SpiritLantern_Tutorials", json);
            PlayerPrefs.Save();
        }

        /// <summary>
        /// Charge les tutoriels vus.
        /// </summary>
        private void LoadSeenTutorials()
        {
            if (PlayerPrefs.HasKey("SpiritLantern_Tutorials"))
            {
                var json = PlayerPrefs.GetString("SpiritLantern_Tutorials");
                var data = JsonUtility.FromJson<TutorialSaveData>(json);
                SeenTutorials = new HashSet<string>(data.SeenTutorials);
            }
        }

        /// <summary>
        /// Réinitialise les tutoriels (pour les tests).
        /// </summary>
        public void ResetTutorials()
        {
            SeenTutorials.Clear();
            PlayerPrefs.DeleteKey("SpiritLantern_Tutorials");
            Debug.Log("[TutorialManager] Tutoriels réinitialisés");
        }
    }

    /// <summary>
    /// Contenu d'un tutoriel.
    /// </summary>
    public class TutorialContent
    {
        public string Title;
        public string Description;
        public TutorialHighlight Highlight;
        public float Duration;
    }

    /// <summary>
    /// Zone à mettre en surbrillance pendant le tutoriel.
    /// </summary>
    public enum TutorialHighlight
    {
        None,
        Board,
        Monster,
        Boss,
        Score,
        Mana,
        Skills,
        Draft,
        Inventory,
        Squares
    }

    /// <summary>
    /// Données de sauvegarde des tutoriels.
    /// </summary>
    [System.Serializable]
    public class TutorialSaveData
    {
        public List<string> SeenTutorials;
    }
}
