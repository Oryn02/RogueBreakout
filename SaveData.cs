namespace RogueBreakout
{
    /// <summary>
    /// Holds everything that is saved between games: progress and settings.
    /// </summary>
    public class SaveData
    {
        /// <summary>The best score ever reached.</summary>
        public int HighScore { get; set; } = 0;

        /// <summary>The highest level ever reached.</summary>
        public int HighestLevel { get; set; } = 1;

        /// <summary>The best score on each level. The key is the level number, the value is the score.</summary>
        public Dictionary<int, int> BestLevelScores { get; set; } = new Dictionary<int, int>();

        /// <summary>How many lives a new game starts with.</summary>
        public int StartingLives { get; set; } = 3;

        /// <summary>The ball's speed on level 1.</summary>
        public float BallSpeed { get; set; } = 450f;

        /// <summary>The paddle's width.</summary>
        public float PaddleWidth { get; set; } = 100f;

        /// <summary>Where the custom ball picture is saved. Empty means use the plain ball.</summary>
        public string BallImagePath { get; set; } = "";
    }
}
