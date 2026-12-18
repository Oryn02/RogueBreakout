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
        public int Level { get; set; } = 1;
        public bool IsGameOver { get; set; } = false;

        /// <summary>True when every brick has been broken. Worked out from the Bricks list each time it's read.</summary>
        public bool IsLevelComplete => Bricks.Count == 0;
        public Ball GameBall { get; } = new Ball(200, 400);
        public Paddle GamePaddle { get; } = new Paddle(0, 0);
        public List<Brick> Bricks { get; } = new List<Brick>();

        /// <summary>
        /// Starts a new game by building the brick grid.
        /// </summary>
        public GameState()
        {
            BuildBricks();
        }

        /// <summary>
        /// Fills the Bricks list with a grid of bricks (5 rows × 8 columns).
        /// The outer loop goes down the rows, the inner loop goes across the columns,
        /// and each brick's position is worked out from its row and column.
        /// </summary>
        public void BuildBricks()
        {
            float brickWidth = 80;
            float brickHeight = 25;
            float gap = 10;
            float top = 60;

            for (int row = 0; row < 5; row++)
            {
                float y = top + row * (brickHeight + gap);

                for (int col = 0; col < 8; col++)
                {
                    float x = gap + col * (brickWidth + gap);
                    Bricks.Add(new Brick(x, y, brickWidth, brickHeight));
                }
            }
        }
    }
}
