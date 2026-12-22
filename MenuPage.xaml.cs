namespace RogueBreakout;

public partial class MenuPage : ContentPage
{
	public MenuPage()
	{
		InitializeComponent();
	}

    private async void OnPlayClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("game");
    }

    private async void OnSettingsClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("settings");
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        SaveData data = SaveService.Load();
        HighScoreLabel.Text = $"High Score: {data.HighScore}";
    }
}