using System.Diagnostics;
namespace RogueBreakout;

/// <summary>
/// The main game page. Hosts the GraphicsView, runs the game loop
/// and handles player input (touch on Android, mouse on Windows).
/// </summary>
[QueryProperty(nameof(StartLevel), "level")]
public partial class MainPage : ContentPage
{
    // Longest time one tick can count for, so the ball can't jump through things after a lag spike
    private const float MaxDt = 0.05f;

    // How far the paddle sits above the bottom of the screen
    private const float PaddleGap = 40f;

    // How much faster the ball gets each level
    private const float SpeedPerLevel = 40f;

    private readonly GameDrawable _drawable;
    private readonly IDispatcherTimer _gameTimer;
    private readonly Stopwatch _stopwatch = new Stopwatch();
    private GameState _state = new GameState();

    // Tracks whether the current level has been set up (paddle centred, bricks built).
    // Done in the game loop, because the screen size is 0 when the page first loads.
    private bool _levelSetUp = false;

    private int _startLevel = 1;

    /// <summary>
    /// The level to start on. Set by the level select page, or stays at 1 from the Play button.
    /// </summary>
    public int StartLevel
    {
        get => _startLevel;
        set
        {
            _startLevel = value;
            StartNewGame();
        }
    }

    /// <summary>
    /// Sets up the drawable and the game loop timer.
    /// </summary>
    public MainPage()
    {
        InitializeComponent();

        _drawable = new GameDrawable(_state);
        GameView.Drawable = _drawable;

        _gameTimer = Dispatcher.CreateTimer();

        // 16ms between ticks = about 60 frames per second (1000ms / 60)
        _gameTimer.Interval = TimeSpan.FromMilliseconds(16);
        _gameTimer.Tick += OnGameTick;
    }

    /// <summary>
    /// Starts the game loop when the page is shown, unless the game was left paused.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (!_state.IsPaused)
        {
            _stopwatch.Restart();
            _gameTimer.Start();
        }
    }

    /// <summary>
    /// Stops the game loop when the player leaves the page, so it doesn't keep running in the background.
    /// </summary>
    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _stopwatch.Stop();
        _gameTimer.Stop();
    }

    /// <summary>
    /// The game loop, runs about 60 times a second.
    /// Works out dt, sets up the level if needed, checks if the game has ended,
    /// moves everything, checks for collisions, then asks for a redraw.
    /// </summary>
    /// <param name="sender">The timer (not used).</param>
    /// <param name="e">Event info (not used).</param>
    private void OnGameTick(object? sender, EventArgs e)
    {
        // TIME - seconds since the last tick
        float dt = (float)_stopwatch.Elapsed.TotalSeconds;
        _stopwatch.Restart();

        if (dt >= MaxDt)
        {
            dt = MaxDt;
        }

        // The view has no size yet, so skip this tick and try again on the next one
        if (GameView.Width <= 0 || GameView.Height <= 0)
        {
            return;
        }

        // SET UP - runs once per level
        if (!_levelSetUp)
        {
            _state.GamePaddle.MoveTo((float)GameView.Width / 2, (float)GameView.Width);
            _state.BuildBricks((float)GameView.Width);
            _levelSetUp = true;
        }

        _state.UpdateDisplayedScore(dt);

        // END SCREEN - must come after set up, because no bricks counts as level complete
        if (_state.IsGameOver || _state.IsLevelComplete)
        {
            // The buttons are only hidden the first time through, so this saves once
            if (!EndButtons.IsVisible) SaveProgress();

            NextLevelButton.IsVisible = _state.IsLevelComplete;
            EndButtons.IsVisible = true;
            GameView.Invalidate(); // keep drawing so the score finishes counting up
            return;
        }

        // MOVE
        _state.GamePaddle.Y = (float)GameView.Height - PaddleGap;
        _state.GamePaddle.KeepInBounds((float)GameView.Width);
        _state.GameBall.Move(dt);

        // LOSE A LIFE
        if (_state.GameBall.HasFallenOff((float)GameView.Height))
        {
            _state.Lives--;
            _state.Combo = 0;
            if (_state.Lives <= 0)
            {
                _state.IsGameOver = true;
            }
            else
            {
                // Relaunch the ball from just above the paddle
                _state.GameBall.Reset(_state.GamePaddle.X + _state.GamePaddle.Width / 2, _state.GamePaddle.Y - 30);
            }
        }

        // COLLISIONS
        _state.GameBall.BounceOffWalls((float)GameView.Width);

        if (_state.GameBall.BounceOffPaddle(_state.GamePaddle))
        {
            _state.Combo = 0;
        }

        foreach (Brick brick in _state.Bricks)
        {
            if (_state.GameBall.IsTouching(brick))
            {
                _state.GameBall.BounceOffBrick(brick);
                brick.HitsLeft--;

                if (brick.HitsLeft <= 0)
                {
                    _state.Combo++;
                    _state.Score += brick.Points * _state.Combo;
                    _state.Bricks.Remove(brick);
                }

                // One brick per tick. Also needed because a list can't be changed while looping through it
                break;
            }
        }

        // DRAW - request a redraw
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

    /// <summary>
    /// Goes back to the menu. ".." means back one page.
    /// </summary>
    private async void OnMenuClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    /// <summary>
    /// Starts a fresh game on the chosen level, with the ball speed that level should have.
    /// </summary>
    private void StartNewGame()
    {
        _state = new GameState();
        _state.Level = _startLevel;
        _state.GameBall.BallSpeed += SpeedPerLevel * (_startLevel - 1);
        _drawable.State = _state;     // tell the drawable to look at the NEW game
        _levelSetUp = false;          // next tick, place the paddle and build the bricks
        EndButtons.IsVisible = false;
    }

    /// <summary>Starts again on the same level.</summary>
    private void OnPlayAgainClicked(object sender, EventArgs e)
    {
        StartNewGame();
    }

    /// <summary>
    /// Moves on to the next level. Keeps the same GameState, so the score and lives carry over.
    /// </summary>
    private void OnNextLevelClicked(object sender, EventArgs e)
    {
        _state.Level++;
        _state.Combo = 0;
        _state.LevelStartScore = _state.Score;
        _state.GameBall.BallSpeed += SpeedPerLevel;
        _state.GameBall.Reset((float)GameView.Width / 2, (float)GameView.Height - PaddleGap - 30);
        _levelSetUp = false;
        EndButtons.IsVisible = false;
    }

    /// <summary>
    /// Pauses the game, or carries on if it's already paused.
    /// </summary>
    private void OnPauseClicked(object sender, EventArgs e)
    {
        // Nothing to pause on the end screen
        if (_state.IsGameOver || _state.IsLevelComplete)
        {
            return;
        }

        if (_state.IsPaused)
        {
            _stopwatch.Restart(); // so the time spent paused isn't counted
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
        GameView.Invalidate(); // the timer has stopped, so redraw once to show PAUSED
    }

    /// <summary>
    /// Saves the high score, unlocked levels and best score for this level, but only if they've been beaten.
    /// Loads the old save first, so a bad run can't overwrite a better one.
    /// </summary>
    private void SaveProgress()
    {
        SaveData data = SaveService.Load();

        if (_state.Score > data.HighScore)
            data.HighScore = _state.Score;

        // Clearing a level unlocks the next one
        int unlocked = _state.IsLevelComplete ? _state.Level + 1 : _state.Level;

        if (unlocked > data.HighestLevel)
            data.HighestLevel = unlocked;

        // Only finished levels get a best score
        if (_state.IsLevelComplete)
        {
            int levelScore = _state.Score - _state.LevelStartScore;
            int oldBest = data.BestLevelScores.GetValueOrDefault(_state.Level);

            if (levelScore > oldBest)
                data.BestLevelScores[_state.Level] = levelScore;
        }

        SaveService.Save(data);
    }
}