namespace RogueBreakout;
/// <summary>
/// Responsible for drawing the game onto the GraphicsView.
/// Implements IDrawable so MAUI can call our Draw method
/// whenever the screen needs to be redrawn.
/// </summary>
public class GameDrawable : IDrawable
{
    public GameState State { get; set; }

    public GameDrawable(GameState state)
    {
        State = state;
    }

    /// <summary>
    /// Called by MAUI every time the GraphicsView is redrawn
    /// (e.g. when we call Invalidate() from the game loop later).
    /// </summary>
    /// <param name="canvas">The surface we draw on.</param>
    /// <param name="dirtyRect">The area being redrawn (the whole view).</param>
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        canvas.FillColor = Colors.Black;
        canvas.FillRectangle(dirtyRect);

        canvas.FillColor = Colors.White;
        canvas.FillCircle(State.GameBall.X, State.GameBall.Y, State.GameBall.Radius);   // Ball: drawn from its centre
        canvas.FillRectangle(State.GamePaddle.X, State.GamePaddle.Y, State.GamePaddle.Width, State.GamePaddle.Height);  // Paddle: drawn from its top-left corner
    }

}



