using Microsoft.Maui.Graphics.Platform;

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

    // The player's custom ball picture, or null for the plain white ball
    private Microsoft.Maui.Graphics.IImage? _ballImage;

    // True once we've looked for the picture, so the file is only read once
    private bool _imageChecked = false;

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
    /// Loads the custom ball picture if the player has chosen one.
    /// If it's missing or broken, the plain white ball is used instead.
    /// </summary>
    private void LoadBallImage()
    {
        _imageChecked = true;
        string path = SaveService.Load().BallImagePath;
        if (!File.Exists(path)) return;

        try
        {
            using Stream stream = File.OpenRead(path);
            _ballImage = PlatformImage.FromStream(stream);
        }
        catch (Exception)
        {
            _ballImage = null;
        }
    }

    /// <summary>
    /// Called by MAUI every time the GraphicsView is redrawn (whenever the game loop calls Invalidate()).
    /// Draws the background, then the bricks, then the ball and paddle on top.
    /// </summary>
    /// <param name="canvas">The surface we draw on.</param>
    /// <param name="dirtyRect">The area being redrawn (the whole view).</param>
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        if (dirtyRect.Width <= 0 || dirtyRect.Height <= 0) return;

        canvas.FillColor = Color.FromArgb("#0D0D1A");
        canvas.FillRectangle(dirtyRect);

        foreach (Brick brick in State.Bricks)
        {

            canvas.FillColor = brick.DisplayColor;
            canvas.FillRectangle(brick.X, brick.Y, brick.Width, brick.Height);
        }

        if (!_imageChecked) LoadBallImage();

        Ball ball = State.GameBall;
        if (_ballImage != null)
        {
            PathF circle = new PathF();
            circle.AppendCircle(ball.X, ball.Y, ball.Radius);

            canvas.SaveState();
            canvas.ClipPath(circle);
            canvas.DrawImage(_ballImage, ball.X - ball.Radius, ball.Y - ball.Radius, ball.Radius * 2, ball.Radius * 2);
            canvas.RestoreState();
        }
        else
        {
            canvas.FillColor = Colors.White;
            canvas.FillCircle(ball.X, ball.Y, ball.Radius);
        }

        canvas.FillColor = Colors.White;
        canvas.FillRectangle(State.GamePaddle.X, State.GamePaddle.Y, State.GamePaddle.Width, State.GamePaddle.Height);

        canvas.FontColor = Colors.White;
        // The further behind the shown score is, the bigger the text, so it pops when a brick breaks
        float scoreGap = State.Score - State.DisplayedScore;
        canvas.FontSize = 20 + MathF.Min(10, scoreGap);
        canvas.DrawString($"Score: {(int)State.DisplayedScore}", 10, 30, HorizontalAlignment.Left);

        canvas.FontSize = 20;
        canvas.DrawString($"Lives: {State.Lives}", 200, 30, HorizontalAlignment.Left);

        // Show the combo once it's 2 or more. It gets bigger as the combo grows
        if (State.Combo > 1)
        {
            canvas.FontColor = Colors.Gold;
            canvas.FontSize = 20 + MathF.Min(20, State.Combo * 2);
            canvas.DrawString($"COMBO x{State.Combo}", 0, dirtyRect.Height - 130, dirtyRect.Width, 50,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        if (State.IsGameOver) DrawMessage(canvas, dirtyRect, "GAME OVER");
        else if (State.IsLevelComplete) DrawMessage(canvas, dirtyRect, "LEVEL COMPLETE");
        else if (State.IsPaused) DrawMessage(canvas, dirtyRect, "PAUSED");
    }

    /// <summary>
    /// Draws a big message in the middle of the screen, like GAME OVER.
    /// The text shrinks on narrow screens so it fits on a phone.
    /// </summary>
    /// <param name="canvas">The surface we draw on.</param>
    /// <param name="area">The size of the screen.</param>
    /// <param name="text">The message to show.</param>
    private void DrawMessage(ICanvas canvas, RectF area, string text)
    {
        canvas.FontColor = Colors.White;
        canvas.FontSize = MathF.Min(48, area.Width / 10);
        canvas.DrawString(text, 0, area.Height / 2 - 60, area.Width, 60,
            HorizontalAlignment.Center, VerticalAlignment.Center);
    }

}



