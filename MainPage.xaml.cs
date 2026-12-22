using System.Diagnostics;
namespace RogueBreakout;

/// <summary>
/// The main game page. Hosts the GraphicsView, runs the game loop
/// and handles player input (touch on Android, mouse on Windows).
/// </summary>
public partial class MainPage : ContentPage
{
    private readonly GameDrawable _drawable;
    private readonly IDispatcherTimer _gameTimer;
    private readonly Stopwatch _stopwatch = new Stopwatch();
    private GameState _state = new GameState();

    // Tracks whether the paddle has been centred yet.
    // Done once in the game loop, because the screen size is 0 when the page first loads.
    private bool _levelSetUp = false;

    /// <summary>
    /// Sets up the drawable and starts the game loop timer.
    /// </summary>
    public MainPage()
    {
        InitializeComponent();

        _drawable = new GameDrawable(_state);

        GameView.Drawable = _drawable;

        _gameTimer = Dispatcher.CreateTimer();

        // 16ms between ticks = 60 frames per second (1000ms / 60)
        _gameTimer.Interval = TimeSpan.FromMilliseconds(16);

        _gameTimer.Tick += OnGameTick;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _stopwatch.Restart();
        _gameTimer.Start();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _stopwatch.Stop();
        _gameTimer.Stop();
    }

    /// <summary>
    /// Runs once per frame.
    /// Measures dt then resets stopwatch timer (dt is capped at 0.05 seconds).
    /// Guard for if GameView has no size yet, if so, we skip the loop and retry.
    /// Updates the game state - Paddle, ball position and if in boundaries or collisions detected, then requests a redraw.
    /// </summary>
    private void OnGameTick(object? sender, EventArgs e)
    {
        float dt = (float)_stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();

        if (dt >= 0.05f)
        {
            dt = 0.05f;
        }

        if (GameView.Width <= 0 || GameView.Height <= 0)
        {
            return;
        }

        if (!_levelSetUp)
        {
            _state.GamePaddle.MoveTo((float)GameView.Width / 2, (float)GameView.Width);
            _state.BuildBricks((float)GameView.Width);
            _levelSetUp = true;
        }

        _state.UpdateDisplayedScore(dt);

        if (_state.IsGameOver || _state.IsLevelComplete)
        {
            if (!EndButtons.IsVisible) SaveProgress();

            NextLevelButton.IsVisible = _state.IsLevelComplete;
            EndButtons.IsVisible = true;
            GameView.Invalidate();
            return;
        }

        _state.GamePaddle.Y = (float)GameView.Height - 40;

        _state.GamePaddle.KeepInBounds((float)GameView.Width);

        _state.GameBall.Move(dt);

        if (_state.GameBall.HasFallenOff((float)GameView.Height))
        {
            _state.Lives--;
            if (_state.Lives <= 0)
            {
                _state.IsGameOver = true;
            }
            else
            {
                _state.GameBall.Reset(_state.GamePaddle.X + _state.GamePaddle.Width / 2, _state.GamePaddle.Y - 30);
            }
        }

        _state.GameBall.BounceOffWalls((float)GameView.Width);

        _state.GameBall.BounceOffPaddle(_state.GamePaddle);

        foreach (Brick brick in _state.Bricks)
        {
            if (_state.GameBall.IsTouching(brick))
            {
                _state.GameBall.BounceOffBrick(brick);
                brick.HitsLeft--;

                if (brick.HitsLeft <= 0)
                {
                    _state.Score += brick.Points;
                    _state.Bricks.Remove(brick);
                }

                break;
            }
        }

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
        if (_state.IsPaused)
        {
            return;
        }

        float fingerX = e.Touches[0].X;
        _state.GamePaddle.MoveTo(fingerX, (float)GameView.Width);
    }


    private async void OnMenuClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    private void OnPlayAgainClicked(object sender, EventArgs e)
    {
        _state = new GameState(); // 1. brand new game: fresh ball, paddle, 3 lives, score 0
        _drawable.State = _state; // 2. tell the drawable to look at the NEW game
        _levelSetUp = false; // 3. next tick, place the paddle and build the bricks again
        EndButtons.IsVisible = false; // 4. hide the Play Again / Menu buttons
    }

    private void OnPauseClicked(object sender, EventArgs e)
    {
        if (_state.IsPaused)
        {
            _stopwatch.Restart();
            _gameTimer.Start();
            PauseButton.Text = "Pause";
        }
        else
        {
             _stopwatch.Stop();
            _gameTimer.Stop();
            PauseButton.Text = "Resume";
        }
        _state.IsPaused = !_state.IsPaused;
        GameView.Invalidate();
    }

    private void OnNextLevelClicked(object sender, EventArgs e)
    {
        _state.Level++;
        _state.GameBall.BallSpeed += 40;  
        _state.GameBall.Reset((float)GameView.Width / 2, (float)GameView.Height - 70);
        _levelSetUp = false;
        EndButtons.IsVisible = false;
    }

    private void SaveProgress()
    {
        SaveData data = SaveService.Load();

        if (_state.Score > data.HighScore)
            data.HighScore = _state.Score;

        if (_state.Level > data.HighestLevel)
            data.HighestLevel = _state.Level;

        SaveService.Save(data);
    }
}

