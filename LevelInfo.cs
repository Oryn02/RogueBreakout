namespace RogueBreakout
{
    /// <summary>
    /// One row on the level select page.
    /// </summary>
    public class LevelInfo
    {
        /// <summary>The level number.</summary>
        public int Number { get; set; }

        /// <summary>The best score on this level, or 0 if it hasn't been finished.</summary>
        public int BestScore { get; set; }

        /// <summary>The text shown on the button.</summary>
        public string Title => $"Level {Number}   Best: {BestScore}";
    }
}
