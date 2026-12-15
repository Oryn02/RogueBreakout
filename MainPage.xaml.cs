namespace RogueBreakout;

/// <summary>
/// The main game page. Hosts the GraphicsView, runs the game loop
/// and handles player input (touch on Android, mouse on Windows).
/// </summary>
public partial class MainPage : ContentPage
{
    private readonly GameDrawable _drawable = new GameDrawable();
    private readonly IDispatcherTimer _gameTimer;

    // Tracks whether the paddle has been centred yet.
    // Done once in the game loop, because the screen size is 0 when the page first loads.
    private bool _paddlePlaced = false;

    /// <summary>
    /// Sets up the drawable and starts the game loop timer.
    /// </summary>
    public MainPage()
    {
        InitializeComponent();

        GameView.Drawable = _drawable;

        _gameTimer = Dispatcher.CreateTimer();

        // 16ms between ticks = 60 frames per second (1000ms / 60)
        _gameTimer.Interval = TimeSpan.FromMilliseconds(16);

        _gameTimer.Tick += OnGameTick;

        _gameTimer.Start();
    }

    /// <summary>
    /// Runs once per frame.
    /// updates the game state, then requests a redraw.
    /// </summary>
    private void OnGameTick(object? sender, EventArgs e)
    {
        if (GameView.Width <= 0 || GameView.Height <= 0)
        {
            return;
        }

        if (!_paddlePlaced)
        {
            _drawable.GamePaddle.MoveTo((float)GameView.Width / 2, (float)GameView.Width);
            _paddlePlaced = true;
        }

        _drawable.GamePaddle.Y = (float)GameView.Height - 40;

        _drawable.GamePaddle.KeepInBounds((float)GameView.Width);

        _drawable.GameBall.Move();

        _drawable.GameBall.BounceOffWalls((float)GameView.Width,(float)GameView.Height);

        _drawable.GameBall.BounceOffPaddle(_drawable.GamePaddle);

        //DRAW - request a redraw
        GameView.Invalidate();
    }

    /// <summary>
    /// Called when the player touches, drags or hovers over the game screen.
    /// Moves the paddle so it's centred under the finger/mouse.
    /// </summary>
    /// <param name="sender">The GraphicsView that was touched (not used).</param>
    /// <param name="e">Touch info, including where the finger/mouse is.</param>
    private void OnTouch(object sender, TouchEventArgs e)
    {
        float fingerX = e.Touches[0].X;
        _drawable.GamePaddle.MoveTo(fingerX, (float)GameView.Width);
    }
        
}

