using System.Collections.Generic;
using UnityEngine;

namespace SpiritLantern.Data
{
    /// <summary>Configuration d'un niveau.</summary>
    [System.Serializable]
    public class LevelData
    {
        public int LevelId;
        public string LevelName;
        public int Width = 8;
        public int Height = 8;
        public int Moves = 30;
        public int TargetScore = 1000;
        public int Star2Score = 2000;
        public int Star3Score = 3500;

        [Header("Layout")]
        public LayoutKind Layout = LayoutKind.Full;
        public int[] Mask; // null = toutes les cases actives

        [Header("Ennemis")]
        public List<MonsterSpawn> Monsters = new List<MonsterSpawn>();
        public bool IsBossLevel;
        public int BossHP = 100;
        public string BossName;

        [Header("Objectifs")]
        public ObjectiveType Objective = ObjectiveType.Score;
        public int ObjectiveValue;
        public TileType ObjectiveTile;

        [Header("Récompenses")]
        public int XPReward = 100;
        public int GoldReward = 50;
        public List<string> ItemDrops = new List<string>();
    }

    public enum LayoutKind
    {
        Full,           // Rectangle plein
        Cross,          // Croix
        Holes,          // Avec trous
        Pillars,        // Avec piliers
        Barriers,       // Avec barrières
        CentralWell,    // Puits central
        RingOfTiles,    // Anneau de dalles
        Diamond,        // Diamant
        Spiral          // Spirale
    }

    public enum ObjectiveType
    {
        Score,          // Atteindre un score
        ClearTiles,     // Détruire X tuiles d'un type
        DefeatMonsters, // Vaincre tous les monstres
        DefeatBoss,     // Vaincre le boss
        CollectItems,   // Collecter X objets
        SurviveTurns    // Survivre X tours
    }

    [System.Serializable]
    public class MonsterSpawn
    {
        public string MonsterId;
        public int X;
        public int Y;
        public int HP = 10;
        public MonsterKind Kind = MonsterKind.Contagion;
        public MonsterSize Size = MonsterSize.Size1x1;
    }

    /// <summary>Taille d'un monstre sur le plateau (en cases).</summary>
    public enum MonsterSize
    {
        Size1x1 = 1,    // Petit monstre : 1 case
        Size2x2 = 2,    // Moyen monstre : 4 cases (2x2)
        Size3x3 = 3,    // Gros monstre : 9 cases (3x3)
        Size2x1 = 4,    // Large : 2 cases horizontales
        Size1x2 = 5,    // Haut : 2 cases verticales
        Size3x1 = 6,    // Très large : 3 cases horizontales
        Size1x3 = 7     // Très haut : 3 cases verticales
    }

    public enum MonsterKind
    {
        // Monstres de base (1x1)
        Contagion,      // Propage des malus
        Gloutonnerie,   // Mange les tuiles spéciales
        Entrave,        // Bloque une colonne
        Malediction,    // Réduit les dégâts
        Sanglot,        // Vole des coups
        
        // Nouveaux monstres
        Venin,          // Empoisonne : dégâts sur la durée
        Gel,            // Gèle une ligne ou colonne
        Mirage,         // Crée des leurres (fausses gemmes)
        Voleur,         // Vole de l'or ou des items
        Berserker,      // Attaque plus fort quand ses PV sont bas
        Soigneur,       // Soigne les autres monstres
        Invocateur,     // Invoque des petits monstres
        Parasite,       // Se multiplie si non tué rapidement
        Fossoyeur,      // Transforme les gemmes en pierre
        Tempete,        // Attaque en croix (ligne + colonne)
        
        // Boss thaï (3x3)
        MorPhi,         // Boss thaï : fantôme
        KhruBa,         // Boss thaï : moine
        MhoPhee,        // Boss thaï : esprit
        
        // Nouveaux boss
        Naga,           // Boss serpent : attaque en ligne
        Garuda,         // Boss oiseau : attaque en zone
        Yaksha,         // Boss géant : très résistant
        Preta,          // Boss affamé : vole les coups et l'or
        Asura           // Boss démon : attaque en chaîne
    }

    /// <summary>Types de sorts disponibles.</summary>
    public enum SkillKind
    {
        // Sorts de base
        SoinSacre,      // Soigne le joueur
        Vritra,         // Attaque puissante
        DoubleSlash,    // Attaque en ligne
        
        // Nouveaux sorts
        Incineration,   // Brûle une zone
        Cataclysme,     // Attaque en croix
        ArmeeDeFlammes, // Attaque en chaîne
        PluieDExplosions, // Attaque aléatoire multiple
        PurificationTotale, // Nettoie le plateau
        Invocation,     // Invoque des alliés
        GrandeAumone,   // XP x2
        Respec,         // Réinitialise les talents
        CarteSort,      // Pioche un sort
        SacConsommables, // Ouvre le sac de consommables
        
        // Sorts de boss
        BossSoin,       // Soigne le boss
        BossAttaque,    // Attaque du boss
        BossInvocation  // Invocation du boss
    }

}