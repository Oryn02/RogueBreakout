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
}