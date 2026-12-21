namespace RogueBreakout;
/// <summary>
/// Responsible for drawing the game onto the GraphicsView.
/// Implements IDrawable so MAUI can call our Draw method
/// whenever the screen needs to be redrawn.
/// </summary>
public class GameDrawable : IDrawable
{
    /// <summary>
    /// The game state this drawable reads from when drawing.
    /// MainPage passes it in, and can swap it for a new one on New Game.
    /// </summary>
    public GameState State { get; set; }

    /// <summary>
    /// Creates the drawable and gives it the game state to draw from,
    /// so State is never empty when Draw() runs.
    /// </summary>
    /// <param name="state">The current game state (ball, paddle, bricks).</param>

    public GameDrawable(GameState state)
    {
        State = state;
    }

    /// <summary>
    /// Called by MAUI every time the GraphicsView is redrawn (whenever the game loop calls Invalidate()).
    /// Draws the background, then the bricks, then the ball and paddle on top.
    /// </summary>
    /// <param name="canvas">The surface we draw on.</param>
    /// <param name="dirtyRect">The area being redrawn (the whole view).</param>
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Colors.Black;
        canvas.FillRectangle(dirtyRect);

        foreach (Brick brick in State.Bricks)
        {

            canvas.FillColor = brick.BrickColor;
            canvas.FillRectangle(brick.X, brick.Y, brick.Width, brick.Height);
        }

        canvas.FillColor = Colors.White;
        canvas.FillCircle(State.GameBall.X, State.GameBall.Y, State.GameBall.Radius);   // Ball: drawn from its centre
        canvas.FillRectangle(State.GamePaddle.X, State.GamePaddle.Y, State.GamePaddle.Width, State.GamePaddle.Height); // Paddle: drawn from its top-left corner

        canvas.FontColor = Colors.White;
        canvas.FontSize = 20;
        canvas.DrawString($"Score: {State.Score}", 10, 30, HorizontalAlignment.Left);
        canvas.DrawString($"Lives: {State.Lives}", 200, 30, HorizontalAlignment.Left);

        if (State.IsGameOver)
        {
            canvas.FontSize = 48;
            canvas.DrawString("GAME OVER", dirtyRect.Width / 2, dirtyRect.Height / 2, HorizontalAlignment.Center);
        }

        if (State.IsLevelComplete)
        {
            canvas.FontSize = 48;
            canvas.DrawString("LEVEL COMPLETE", dirtyRect.Width / 2, dirtyRect.Height / 2, HorizontalAlignment.Center);
        }

        if (State.IsPaused)
        {
            canvas.FontSize = 48;
            canvas.DrawString("PAUSED", dirtyRect.Width / 2, dirtyRect.Height / 2, HorizontalAlignment.Center);
        }
    }

}



