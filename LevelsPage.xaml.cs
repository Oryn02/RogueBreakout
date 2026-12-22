namespace RogueBreakout;

/// <summary>
/// Lets the player pick any level they've unlocked, and shows their best score on each.
/// </summary>
public partial class LevelsPage : ContentPage
{
    /// <summary>Creates the level select page.</summary>
    public LevelsPage()
    {
        InitializeComponent();
    }

    /// <summary>Builds the list every time the page is shown, so new unlocks appear.</summary>
    protected override void OnAppearing()
    {
        base.OnAppearing();

        SaveData data = SaveService.Load();
        List<LevelInfo> levels = new List<LevelInfo>();

        for (int i = 1; i <= data.HighestLevel; i++)
        {
            levels.Add(new LevelInfo { Number = i, BestScore = data.BestLevelScores.GetValueOrDefault(i) });
        }

        LevelList.ItemsSource = levels;
    }

    /// <summary>Starts the game on the level that was clicked.</summary>
    private async void OnLevelClicked(object sender, EventArgs e)
    {
        // Each button's BindingContext is the LevelInfo it was made from
        if (sender is Button button && button.BindingContext is LevelInfo level)
        {
            await Shell.Current.GoToAsync($"game?level={level.Number}");
        }
    }
}