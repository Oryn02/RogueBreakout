using System;
using System.Collections.Generic;
using System.Text;

namespace RogueBreakout
{
    /// <summary>
    /// Holds everything about the current game: ball, paddle, bricks, lives, score and level.
    /// Creating a new GameState starts a fresh game.
    /// </summary>
    public class GameState
    {
        public int Lives { get; set; } = 3;
        public int Score { get; set; } = 0;
        public float DisplayedScore { get; private set; } = 0;
        public int Level { get; set; } = 1;
        public bool IsGameOver { get; set; } = false;
        public bool IsPaused { get; set; } = false;

        /// <summary>True when every brick has been broken. Worked out from the Bricks list each time it's read.</summary>
        public bool IsLevelComplete => Bricks.Count == 0;

        public Ball GameBall { get; } = new Ball(200, 400);
        public Paddle GamePaddle { get; } = new Paddle(0, 0);
        public List<Brick> Bricks { get; } = new List<Brick>();

        /// <summary>
        /// Creates a fresh game state. Bricks are built in the game loop once the screen size is known.
        /// </summary>
        public GameState()
        {
            SaveData settings = SaveService.Load();
            Lives = settings.StartingLives;
            GameBall.BallSpeed = settings.BallSpeed;
            GamePaddle.Width = settings.PaddleWidth;
        }

        /// <summary>
        /// Fills the Bricks list with a grid of bricks (5 rows × 8 columns).
        /// The outer loop goes down the rows, the inner loop goes across the columns,
        /// and each brick's position is worked out from its row and column.
        /// </summary>
        public void BuildBricks(float screenWidth)
        {
            int rows = Level + 2; // one more row each level
            int cols = Math.Clamp((int)(screenWidth / 120), 6, 10); // bricks per row
            float gap = 10;
            float top = 60;
            float brickWidth = (screenWidth - (cols + 1) * gap) / cols; // fits the screen
            float brickHeight = 25;
            Color[] rowColours = { Colors.Red, Colors.Orange, Colors.Yellow, Colors.LimeGreen, Colors.DodgerBlue };

            for (int row = 0; row < rows; row++)
            {
                float y = top + row * (brickHeight + gap);

                for (int col = 0; col < cols; col++)
                {
                    float x = gap + col * (brickWidth + gap);
                    Brick brick = new Brick(x, y, brickWidth, brickHeight);
                    brick.BrickColor = rowColours[row % rowColours.Length];

                    // from level 2, some random bricks take 2 hits
                    if (Level >= 2 && Random.Shared.Next(100) < Level * 10)
                    {
                        brick.HitsLeft = 2;
                    }

                    Bricks.Add(brick);
                }
            }
        }
        public void UpdateDisplayedScore(float dt)
        {
            DisplayedScore += (Score - DisplayedScore) * MathF.Min(1, 6 * dt);

            if (Score - DisplayedScore < 0.5f)
                DisplayedScore = Score;
        }
    }
}
