using System.ComponentModel;

namespace RogueBreakout
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private readonly SaveData _data = SaveService.Load();

        public event PropertyChangedEventHandler? PropertyChanged;

        public double StartingLives
        {
            get => _data.StartingLives;
            set
            {
                _data.StartingLives = (int)Math.Round(value);
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StartingLives)));
            }
        }

        public double BallSpeed
        {
            get => _data.BallSpeed;
            set
            {
                _data.BallSpeed = (float)value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(BallSpeed)));
            }
        }

        public double PaddleWidth
        {
            get => _data.PaddleWidth;
            set
            {
                _data.PaddleWidth = (float)value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PaddleWidth)));
            }
        }

        public void SetBallImage(string path) => _data.BallImagePath = path;
        public void Save() => SaveService.Save(_data);
    }
}