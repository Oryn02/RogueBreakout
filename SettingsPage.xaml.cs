namespace RogueBreakout;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsViewModel _viewModel = new SettingsViewModel();
	public SettingsPage()
	{
		InitializeComponent();
        BindingContext = _viewModel;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.Save();
    }

    private async void OnChooseImageClicked(object sender, EventArgs e)
    {
        try
        {
            FileResult? file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Choose a ball image",
                FileTypes = FilePickerFileType.Images
            });

            if (file == null) return;

            string newPath = Path.Combine(FileSystem.AppDataDirectory, "ball.png");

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

    private async void OnResetBallClicked(object sender, EventArgs e)
    {
        _viewModel.SetBallImage("");
        await DisplayAlertAsync("Done", "Ball is back to normal.", "OK");
    }
}