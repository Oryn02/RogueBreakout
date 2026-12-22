namespace RogueBreakout;

/// <summary>
/// The start page. Shows the high score and leads to the game and the settings.
/// </summary>
public partial class MenuPage : ContentPage
{
    /// <summary>Creates the menu page.</summary>
    public MenuPage()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Updates the high score every time the menu is shown,
    /// so it's right after coming back from a game.
    /// </summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SaveData data = SaveService.Load();
        HighScoreLabel.Text = $"High Score: {data.HighScore}";
    }

    /// <summary>Opens the game.</summary>
    private async void OnPlayClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("game");
    }

    /// <summary>Opens the level select page.</summary>
    private async void OnLevelsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("levels");
    }

    /// <summary>Opens the settings page.</summary>
    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("settings");
    }

    /// <summary>Closes the app. The button is only shown on Windows.</summary>
    private void OnExitClicked(object sender, EventArgs e)
    {
        Application.Current?.Quit();
    }
}