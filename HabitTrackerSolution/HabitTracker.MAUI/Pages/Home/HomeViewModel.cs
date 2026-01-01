using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using HabitTracker.MAUI.Models;
using HabitTracker.MAUI.Services;
using Microsoft.Maui.Controls;

namespace HabitTracker.MAUI.Pages.Home
{
    public class HomeViewModel : INotifyPropertyChanged
    {
        private readonly HomeService _homeService;

        public event PropertyChangedEventHandler PropertyChanged;
        void OnPropertyChanged([CallerMemberName] string name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        // =========================
        // USER INFO
        // =========================
        public string UserName { get; private set; }
        public string Motivation { get; private set; }

        // =========================
        // STATES
        // =========================
        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set { _isLoading = value; OnPropertyChanged(); }
        }

        private bool _hasError;
        public bool HasError
        {
            get => _hasError;
            set { _hasError = value; OnPropertyChanged(); }
        }

        public string ErrorMessage { get; private set; }

        // =========================
        // DATA
        // =========================
        public ObservableCollection<ActivityItem> Activities { get; } = new();
        public ObservableCollection<TaskSummaryItem> TaskSummary { get; } = new();

        // =========================
        // COMMANDS
        // =========================
        public ICommand RetryCommand { get; }
        public ICommand OpenPersonalTasksCommand { get; }
        public ICommand OpenGroupTasksCommand { get; }
        public ICommand OpenDirectTasksCommand { get; }

        // =========================
        // CONSTRUCTOR
        // =========================
        public HomeViewModel()
        {
            _homeService = new HomeService();

            RetryCommand = new Command(async () => await ReloadAsync());

            OpenPersonalTasksCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//main/personal"));

            OpenGroupTasksCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//main/group"));

            OpenDirectTasksCommand = new Command(async () =>
                await Shell.Current.GoToAsync("//main/direct"));

            _ = ReloadAsync();
        }

        // =========================
        // RELOAD (INITIAL + RETRY)
        // =========================
        private async Task ReloadAsync()
        {
            IsLoading = true;
            HasError = false;

            try
            {
                await LoadHomeDataAsync();
            }
            catch
            {
                HasError = true;
                ErrorMessage = "Couldn’t load Home data. Check your connection.";
                OnPropertyChanged(nameof(ErrorMessage));
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadHomeDataAsync()
        {
            Activities.Clear();
            TaskSummary.Clear();

            UserName = await _homeService.GetUserNameAsync();
            Motivation = await _homeService.GetMotivationAsync();

            OnPropertyChanged(nameof(UserName));
            OnPropertyChanged(nameof(Motivation));

            var activities = await _homeService.GetRecentActivitiesAsync();
            foreach (var item in activities)
                Activities.Add(item);

            var summary = await _homeService.GetTodayTaskSummaryAsync();
            foreach (var item in summary)
                TaskSummary.Add(item);
        }
    }
}
