namespace RogueBreakout;
/// <summary>
/// Responsible for drawing the game onto the GraphicsView.
/// Implements IDrawable so MAUI can call our Draw method
/// whenever the screen needs to be redrawn.
/// </summary>
public class GameDrawable : IDrawable
{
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

        //Test shape to see if drawing works
        canvas.FillColor = Colors.White;
        canvas.FillRectangle(100, 100, 80, 15);
    }

}



