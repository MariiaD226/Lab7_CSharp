using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Lab7_DateNormalizer.Models;
using Lab7_DateNormalizer.Services;

namespace Lab7_DateNormalizer.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DateParserService _parserService = new DateParserService();

        private string _inputText =
            "Operation 5.May amount=1200 UAH\n" +
            "Date: may-5; operator=ivan\n" +
            "Operation Jul 16 amount=75.50 USD\n" +
            "Operation 5.Moy amount=100 UAH\n" +
            "Operation Jule 16 amount=50 USD\n" +
            "Operation Febuary 28 amount=20 USD\n" +
            "Operation 31-Feb amount=100 UAH\n" +
            "Operation 0-May amount=50 UAH\n" +
            "Operation 15-Unknown\n" +
            "Operation Julyfiyfuy16\n" +
            "Some random text without date";

        private string _processedText = string.Empty;

        public ObservableCollection<DateResult> Results { get; } =
            new ObservableCollection<DateResult>();

        public string InputText
        {
            get => _inputText;
            set
            {
                _inputText = value;
                OnPropertyChanged();
            }
        }

        public string ProcessedText
        {
            get => _processedText;
            set
            {
                _processedText = value;
                OnPropertyChanged();
            }
        }

        public RelayCommand ProcessCommand { get; }

        public MainViewModel()
        {
            ProcessCommand = new RelayCommand(ProcessText);
        }

        private void ProcessText()
        {
            Results.Clear();

            string[] lines = InputText.Split(
                new[] { "\r\n", "\n" },
                System.StringSplitOptions.None);

            System.Collections.Generic.List<string> normalizedLines =
                new System.Collections.Generic.List<string>();

            foreach (string line in lines)
            {
                var lineResults = _parserService.ProcessLine(
                    line,
                    out string normalizedLine);

                foreach (DateResult result in lineResults)
                {
                    Results.Add(result);
                }

                normalizedLines.Add(normalizedLine);
            }

            ProcessedText = string.Join(
                System.Environment.NewLine,
                normalizedLines);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        private void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}

