namespace RogueBreakout
{
    /// <summary>
    /// The app's navigation. The menu is set as the start page in AppShell.xaml,
    /// and the other pages are registered here by name.
    /// </summary>
    public partial class AppShell : Shell
    {
        /// <summary>
        /// Registers a name for each page, so GoToAsync("game") knows which page to open.
        /// </summary>
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("game", typeof(MainPage));
            Routing.RegisterRoute("settings", typeof(SettingsPage));
            Routing.RegisterRoute("levels", typeof(LevelsPage));
        }
    }
}
