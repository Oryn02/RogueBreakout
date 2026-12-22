using System.ComponentModel;

namespace RogueBreakout
{
    /// <summary>
    /// Sits between the settings page and the save data. The sliders bind to these properties,
    /// and PropertyChanged tells the page when a value changes so the labels update.
    /// </summary>
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private readonly SaveData _data = SaveService.Load();

        /// <summary>Raised when a setting changes, so the page knows to update.</summary>
        public event PropertyChangedEventHandler? PropertyChanged;

        /// <summary>Starting lives. Rounded, because sliders give decimals.</summary>
        public double StartingLives
        {
            get => _data.StartingLives;
            set
            {
                _data.StartingLives = (int)Math.Round(value);
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StartingLives)));
            }
        }

        /// <summary>Ball speed on level 1.</summary>
        public double BallSpeed
        {
            get => _data.BallSpeed;
            set
            {
                _data.BallSpeed = (float)value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(BallSpeed)));
            }
        }

        /// <summary>The paddle's width.</summary>
        public double PaddleWidth
        {
            get => _data.PaddleWidth;
            set
            {
                _data.PaddleWidth = (float)value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PaddleWidth)));
            }
        }

        /// <summary>Remembers where the ball picture is. Empty means the plain ball.</summary>
        /// <param name="path">Path to the picture.</param>
        public void SetBallImage(string path) => _data.BallImagePath = path;

        /// <summary>Writes the settings to the save file.</summary>
        public void Save() => SaveService.Save(_data);
    }
}