namespace RogueBreakout
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("game", typeof(MainPage));
            Routing.RegisterRoute("settings", typeof(SettingsPage));
        }
    }
}
