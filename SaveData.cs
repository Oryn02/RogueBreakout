using System.Runtime.InteropServices;

namespace RogueBreakout
{
    public class SaveData
    {
        public int HighScore { get; set; } = 0;
        public int HighestLevel { get; set; } = 1;
        public int StartingLives { get; set; } = 3;
        public float BallSpeed { get; set; } = 450f;
        public float PaddleWidth { get; set; } = 100f;
        public string BallImagePath { get; set; } = "";
    }
}
