using Avalonia.Controls;
using ReactiveUI;
using ClientTeacher.Models;
using ClientTeacher.Views;

namespace ClientTeacher.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        public static MainWindowViewModel Instance;
        private UserControl _uc;
        private User? _currentUser;

        public MainWindowViewModel()
        {
            Instance = this;
            _uc = new AuthPage();
        }
        public static User? CurrentUser { get; set; }

        public UserControl Uc
        {
            get => _uc;
            set => this.RaiseAndSetIfChanged(ref _uc, value);
        }
    }
}