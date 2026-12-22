namespace RogueBreakout;

/// <summary>
/// The settings page. The sliders are bound to the SettingsViewModel,
/// so they update it by themselves.
/// </summary>
public partial class SettingsPage : ContentPage
{
    private readonly SettingsViewModel _viewModel = new SettingsViewModel();

    /// <summary>Creates the page and tells the bindings where to find their values.</summary>
    public SettingsPage()
    {
        InitializeComponent();
        BindingContext = _viewModel;
    }

    /// <summary>Saves the settings when the player leaves the page.</summary>
    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.Save();
    }

    /// <summary>
    /// Lets the player pick a picture for the ball and copies it into the app's own folder,
    /// so it still works if the original is moved or deleted.
    /// </summary>
    private async void OnChooseImageClicked(object sender, EventArgs e)
    {
        try
        {
            FileResult? file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Choose a ball image",
                FileTypes = FilePickerFileType.Images
            });

            // The player pressed Cancel
            if (file == null) return;

            string newPath = Path.Combine(FileSystem.AppDataDirectory, "ball.png");

            // using closes the files when we're finished with them
            using Stream source = await file.OpenReadAsync();
            using FileStream target = File.Create(newPath);
            await source.CopyToAsync(target);

            _viewModel.SetBallImage(newPath);
            await DisplayAlertAsync("Done", "Ball image saved.", "OK");
        }
        catch (Exception)
        {
            await DisplayAlertAsync("Sorry", "That image couldn't be used.", "OK");
        }
    }

    /// <summary>Goes back to the plain white ball.</summary>
    private async void OnResetBallClicked(object sender, EventArgs e)
    {
        _viewModel.SetBallImage("");
        await DisplayAlertAsync("Done", "Ball is back to normal.", "OK");
    }
}