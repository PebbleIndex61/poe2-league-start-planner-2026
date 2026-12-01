namespace PoE2Planner;

/// <summary>
/// Build complexity for a league start.
/// </summary>
public enum Complexity
{
    Beginner,
    Intermediate,
    Advanced
}

/// <summary>
/// Budget level for a league start.
/// </summary>
public enum Budget
{
    Ssf,
    LowBudget,
    Trade
}

/// <summary>
/// One starter build in the browser.
/// </summary>
public class StarterBuild
{
    public string Name { get; set; } = string.Empty;

    public string Class { get; set; } = string.Empty;

    public string Playstyle { get; set; } = string.Empty;

    public Complexity Complexity { get; set; }

    public Budget Budget { get; set; }

    public string KeyGems { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;
}

/// <summary>
/// One step of the leveling checklist.
/// </summary>
public class LevelingStep
{
    public string Act { get; set; } = string.Empty;

    public string Step { get; set; } = string.Empty;

    public string Gems { get; set; } = string.Empty;

    public string Notes { get; set; } = string.Empty;
}
