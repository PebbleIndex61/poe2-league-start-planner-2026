using System.Collections.Generic;

namespace PoE2Planner;

/// <summary>
/// Build browser for league start builds.
/// Holds the starter list and the filters used by the window.
/// </summary>
public class BuildBrowser
{
    /// <summary>
    /// Returns the starter builds shipped with the planner.
    /// </summary>
    public List<StarterBuild> GetBuilds()
    {
        return new List<StarterBuild>
        {
            new StarterBuild
            {
                Name = "Shadow Traps",
                Class = "Shadow",
                Playstyle = "Traps",
                Complexity = Complexity.Beginner,
                Budget = Budget.Ssf,
                KeyGems = "Explosive Trap, Bear Trap, Swift Affliction",
                Notes = "Safe league starter. Place traps ahead of the pack and keep moving."
            },
            new StarterBuild
            {
                Name = "Shadow Melee",
                Class = "Shadow",
                Playstyle = "Melee",
                Complexity = Complexity.Intermediate,
                Budget = Budget.LowBudget,
                KeyGems = "Shadow Strike, Nightblade, Faster Attacks",
                Notes = "Strong single target once the weapon is upgraded. Check the weapon at every act."
            },
            new StarterBuild
            {
                Name = "Duelist Swords",
                Class = "Duelist",
                Playstyle = "Melee",
                Complexity = Complexity.Intermediate,
                Budget = Budget.Trade,
                KeyGems = "Cleave, Volcanic Fissure, Herald of Ash",
                Notes = "Fast clear with a traded sword. The budget grows with the weapon."
            },
            new StarterBuild
            {
                Name = "Duelist Bleed",
                Class = "Duelist",
                Playstyle = "Bleed",
                Complexity = Complexity.Advanced,
                Budget = Budget.Trade,
                KeyGems = "Lacerate, Bleed Support, Vulnerability",
                Notes = "High single target and slower clear. Plan the weapon upgrade before the league."
            },
            new StarterBuild
            {
                Name = "Witch Minions",
                Class = "Witch",
                Playstyle = "Minions",
                Complexity = Complexity.Beginner,
                Budget = Budget.Ssf,
                KeyGems = "Summon Skeletons, Raise Zombie, Minion Damage",
                Notes = "Relaxed league start. The minions take the hits while you place curses."
            },
            new StarterBuild
            {
                Name = "Ranger Bow",
                Class = "Ranger",
                Playstyle = "Bow",
                Complexity = Complexity.Beginner,
                Budget = Budget.Ssf,
                KeyGems = "Lightning Arrow, Herald of Thunder, Faster Attacks",
                Notes = "Good clear speed. Keep distance and upgrade the bow in Act 3."
            },
            new StarterBuild
            {
                Name = "Sorceress Cold",
                Class = "Sorceress",
                Playstyle = "Spells",
                Complexity = Complexity.Intermediate,
                Budget = Budget.LowBudget,
                KeyGems = "Frostbolt, Cold Snap, Hypothermia",
                Notes = "Strong crowd control. Mana is the main limit in the early acts."
            },
            new StarterBuild
            {
                Name = "Warrior Slam",
                Class = "Warrior",
                Playstyle = "Melee",
                Complexity = Complexity.Beginner,
                Budget = Budget.Ssf,
                KeyGems = "Sunder, Ground Slam, Herald of Ash",
                Notes = "Tanky start with slow attacks. Watch the attack speed on the weapon."
            }
            // TODO: expand build database
        };
    }

    /// <summary>
    /// Returns the class names present in the build list.
    /// </summary>
    public List<string> GetClasses(List<StarterBuild> builds)
    {
        List<string> classes = new List<string>();

        foreach (StarterBuild build in builds)
        {
            if (!classes.Contains(build.Class))
            {
                classes.Add(build.Class);
            }
        }

        classes.Sort();

        return classes;
    }

    // TODO: expand build database with the new league builds.
}
