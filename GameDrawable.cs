namespace RogueBreakout;
/// <summary>
/// Responsible for drawing the game onto the GraphicsView.
/// Implements IDrawable so MAUI can call our Draw method
/// whenever the screen needs to be redrawn.
/// </summary>
public class GameDrawable : IDrawable
{
    /// <summary>
    /// The ball being drawn. Read-only property: the ball object
    /// itself never gets replaced, only its values change.
    /// (Temporary home: this will move to a game engine class later.)
    /// </summary>
    public Ball GameBall { get; } = new Ball(200, 400);
    public Paddle GamePaddle { get; } = new Paddle(0, 0); // Placeholder position: the real position is set in the game loop once the screen size is known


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

        // // Ball: circles are drawn from their CENTRE, using a radius
        canvas.FillColor = Colors.White;
        canvas.FillCircle(GameBall.X, GameBall.Y, GameBall.Radius);

        canvas.FillColor = Colors.White;
        canvas.FillRectangle(GamePaddle.X, GamePaddle.Y, GamePaddle.Width, GamePaddle.Height);
    }

}



