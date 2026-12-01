using System.Collections.Generic;

namespace PoE2Planner;

/// <summary>
/// Leveling guide for league start.
/// Returns the act checklist for a starter build.
/// </summary>
public class LevelingGuide
{
    /// <summary>
    /// Builds the checklist for the selected starter build.
    /// </summary>
    public List<LevelingStep> GetChecklist(string buildName)
    {
        string mainSkill = GetMainSkill(buildName);

        List<LevelingStep> steps = new List<LevelingStep>();

        steps.Add(new LevelingStep
        {
            Act = "Act 1",
            Step = "Take the first quest gems and equip the leveling skill.",
            Gems = mainSkill + ", Herald of Ash",
            Notes = "Community data: the first quest vendor offers the leveling skill for most starters."
        });

        steps.Add(new LevelingStep
        {
            Act = "Act 1",
            Step = "Buy the level 4 support gem from the town vendor.",
            Gems = "Added Fire Damage",
            Notes = "Community data: the support gem carries the damage until the main skill switch."
        });

        steps.Add(new LevelingStep
        {
            Act = "Act 2",
            Step = "Visit the key vendors and pick movement and aura gems.",
            Gems = "Dash, Herald of Ash",
            Notes = "Community data: Act 2 vendors sell the movement skill and the second aura."
        });

        steps.Add(new LevelingStep
        {
            Act = "Act 2",
            Step = "Pick up a resistance ring before the Act 2 boss.",
            Gems = "-",
            Notes = "Community data: a ring with two resistances covers the Act 2 elemental spike."
        });

        steps.Add(new LevelingStep
        {
            Act = "Act 3",
            Step = "Switch to the main skill and refund the leveling gem.",
            Gems = mainSkill + ", main support gems",
            Notes = "Community data: the main skill comes online in Act 3 when the mana pool supports it."
        });

        steps.Add(new LevelingStep
        {
            Act = "Act 3",
            Step = "Cap resistances and check the passive tree before the Act 3 boss.",
            Gems = "-",
            Notes = "Community data: 75% to all elements is the usual target before the Act 3 boss."
        });

        // TODO: expand the leveling checklist with per build community data.
        return steps;
    }

    /// <summary>
    /// Maps a starter build to its main skill for the checklist text.
    /// </summary>
    public string GetMainSkill(string buildName)
    {
        if (string.Equals(buildName, "Shadow Traps", System.StringComparison.OrdinalIgnoreCase))
        {
            return "Explosive Trap";
        }

        if (string.Equals(buildName, "Shadow Melee", System.StringComparison.OrdinalIgnoreCase))
        {
            return "Shadow Strike";
        }

        if (string.Equals(buildName, "Duelist Swords", System.StringComparison.OrdinalIgnoreCase))
        {
            return "Cleave";
        }

        if (string.Equals(buildName, "Duelist Bleed", System.StringComparison.OrdinalIgnoreCase))
        {
            return "Lacerate";
        }

        if (string.Equals(buildName, "Witch Minions", System.StringComparison.OrdinalIgnoreCase))
        {
            return "Summon Skeletons";
        }

        if (string.Equals(buildName, "Ranger Bow", System.StringComparison.OrdinalIgnoreCase))
        {
            return "Lightning Arrow";
        }

        if (string.Equals(buildName, "Sorceress Cold", System.StringComparison.OrdinalIgnoreCase))
        {
            return "Frostbolt";
        }

        if (string.Equals(buildName, "Warrior Slam", System.StringComparison.OrdinalIgnoreCase))
        {
            return "Sunder";
        }

        return "the starter skill";
    }
}
