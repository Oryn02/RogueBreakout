namespace RogueBreakout
{
    /// <summary>
    /// Holds everything about the current game: ball, paddle, bricks, lives, score and level.
    /// Creating a new GameState starts a fresh game.
    /// </summary>
    public class GameState
    {
        /// <summary>Lives left. Set from the player's settings.</summary>
        public int Lives { get; set; } = 3;

        /// <summary>The player's real score.</summary>
        public int Score { get; set; } = 0;

        /// <summary>The score when this level started, used to work out how much was scored on this level alone.</summary>
        public int LevelStartScore { get; set; } = 0;

        /// <summary>Bricks broken in a row without the ball touching the paddle.</summary>
        public int Combo { get; set; } = 0;

        /// <summary>The score shown on screen. It chases the real score, so it looks like it's counting up.</summary>
        public float DisplayedScore { get; private set; } = 0;

        /// <summary>The current level, starting at 1.</summary>
        public int Level { get; set; } = 1;

        /// <summary>True when the player has run out of lives.</summary>
        public bool IsGameOver { get; set; } = false;

        /// <summary>True while the game is paused.</summary>
        public bool IsPaused { get; set; } = false;

        /// <summary>True when every brick has been broken. Worked out from the Bricks list each time it's read.</summary>
        public bool IsLevelComplete => Bricks.Count == 0;

        /// <summary>The ball.</summary>
        public Ball GameBall { get; } = new Ball(200, 400);

        /// <summary>The player's paddle.</summary>
        public Paddle GamePaddle { get; } = new Paddle(0, 0);

        /// <summary>The bricks still left on the screen.</summary>
        public List<Brick> Bricks { get; } = new List<Brick>();

        /// <summary>
        /// Creates a fresh game using the player's saved settings.
        /// Bricks are built in the game loop once the screen size is known.
        /// </summary>
        public GameState()
        {
            SaveData settings = SaveService.Load();
            Lives = settings.StartingLives;
            GameBall.BallSpeed = settings.BallSpeed;
            GamePaddle.Width = settings.PaddleWidth;
        }

        /// <summary>
        /// Fills the Bricks list with a grid of bricks that fits the screen.
        /// The outer loop goes down the rows, the inner loop goes across the columns,
        /// and each brick's position is worked out from its row and column.
        /// </summary>
        /// <param name="screenWidth">Width of the play area, used to work out how many bricks fit and how wide they are.</param>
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

                    // % wraps back to the first colour when there are more rows than colours
                    brick.BrickColor = rowColours[row % rowColours.Length];

                    // from level 2, some random bricks take 2 hits (20% on level 2, 30% on level 3...)
                    if (Level >= 2 && Random.Shared.Next(100) < Level * 10)
                    {
                        brick.HitsLeft = 2;
                    }

                    Bricks.Add(brick);
                }
            }
        }

        /// <summary>
        /// Moves the score on screen closer to the real score. Closes part of the gap
        /// each tick, so it starts fast and slows down as it gets there.
        /// </summary>
        /// <param name="dt">Seconds since the last tick, so it runs at the same speed on every device.</param>
        public void UpdateDisplayedScore(float dt)
        {
            DisplayedScore += (Score - DisplayedScore) * MathF.Min(1, 6 * dt);

            if (Score - DisplayedScore < 0.5f)
                DisplayedScore = Score;
        }
    }
}
