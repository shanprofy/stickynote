using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows.Input;
using System.Windows.Media;
using stickynote.Models;

namespace stickynote.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private const string SaveFileName = "stickytasks.json";

        public ObservableCollection<TaskItem> Tasks { get; } = new ObservableCollection<TaskItem>();
        public ObservableCollection<string> PredefinedColors { get; } = new ObservableCollection<string>
        {
            "#FFFDEFA8",
            "#FFFFF9C4",
            "#FFFFF59D",
            "#FFFFE082",
            "#FFFFCC80",
            "#FFFFAB91",
            "#FFE1BEE7",
            "#FFB3E5FC",
            "#FFC8E6C9",
            "#FFFFCDD2"
        };

        private string _backgroundHex = "#FFFDEFA8";
        public string BackgroundHex
        {
            get => _backgroundHex;
            set
            {
                if (_backgroundHex == value) return;
                _backgroundHex = value;
                OnPropertyChanged(nameof(BackgroundHex));
                OnPropertyChanged(nameof(BackgroundBrush));
            }
        }

        public Brush BackgroundBrush => (Brush)new SolidColorBrush((Color)ColorConverter.ConvertFromString(BackgroundHex));

        public ICommand AddTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand SelectColorCommand { get; }
        public ICommand AddHeadingCommand { get; }

        public MainViewModel()
        {
            AddTaskCommand = new RelayCommand(_ => AddTask());
            DeleteTaskCommand = new RelayCommand(p => DeleteTask(p as TaskItem));
            SelectColorCommand = new RelayCommand(p => SelectColor(p as string));
            AddHeadingCommand = new RelayCommand(_ => AddHeading());

            Load();

            // save when items change
            Tasks.CollectionChanged += (s, e) => Save();
        }

        private void AddTask(string? text = null, bool heading = false)
        {
            var item = new TaskItem { Text = text ?? string.Empty, IsCompleted = false, IsHeading = heading };
            item.PropertyChanged += (s, e) => Save();
            Tasks.Add(item);
        }

        private void AddHeading()
        {
            AddTask(string.Empty, heading: true);
        }

        private void DeleteTask(TaskItem? item)
        {
            if (item == null) return;
            Tasks.Remove(item);
            Save();
        }

        private void SelectColor(string? hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return;
            BackgroundHex = hex;
            Save();
        }

        public void Load()
        {
            try
            {
                if (!File.Exists(SaveFileName)) return;
                var json = File.ReadAllText(SaveFileName);
                var doc = JsonSerializer.Deserialize<PersistDocument>(json);
                if (doc == null) return;
                Tasks.Clear();
                if (doc.Tasks != null)
                {
                    foreach (var it in doc.Tasks)
                    {
                        it.PropertyChanged += (s, e) => Save();
                        Tasks.Add(it);
                    }
                }

                if (!string.IsNullOrWhiteSpace(doc.BackgroundHex))
                {
                    BackgroundHex = doc.BackgroundHex;
                }
            }
            catch
            {
                // ignore load errors
            }
        }

        public void Save()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                var doc = new PersistDocument
                {
                    Tasks = new TaskItem[Tasks.Count],
                    BackgroundHex = BackgroundHex
                };
                Tasks.CopyTo(doc.Tasks, 0);
                File.WriteAllText(SaveFileName, JsonSerializer.Serialize(doc, options));
            }
            catch
            {
                // ignore save errors
            }
        }

        private class PersistDocument
        {
            public TaskItem[]? Tasks { get; set; }
            public string? BackgroundHex { get; set; }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string? name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
