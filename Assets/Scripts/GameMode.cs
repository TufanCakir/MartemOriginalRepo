public enum GameMode
{
    QuickDuel,
    Instinct,
    SuddenDeath,
    Survival,
    TimeAttack,
    Overdrive,
    MartemMartial,
    Training
}

public static class GameSession
{
    public static GameMode SelectedMode { get; set; }
        = GameMode.QuickDuel;
    public static bool BestOfThree { get; set; }
    public static string ResultSummary { get; set; }
}