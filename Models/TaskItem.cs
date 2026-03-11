using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace stickynote.Models
{
    public class TaskItem : INotifyPropertyChanged
    {
        private string _text = string.Empty;
        private bool _isCompleted;
        private bool _isHeading;

        public string Text
        {
            get => _text;
            set
            {
                if (_text == value) return;
                _text = value;
                OnPropertyChanged();
            }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set
            {
                if (_isCompleted == value) return;
                _isCompleted = value;
                OnPropertyChanged();
            }
        }

        public bool IsHeading
        {
            get => _isHeading;
            set
            {
                if (_isHeading == value) return;
                _isHeading = value;
                OnPropertyChanged();
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
