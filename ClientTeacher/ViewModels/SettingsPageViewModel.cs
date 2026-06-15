using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using ClientTeacher.Models;
using ClientTeacher.Views;

namespace ClientTeacher.ViewModels
{
    public class SettingsPageViewModel : ViewModelBase
    {
        private string _userInfo;
        private string _currentDate;
        private string _searchText = string.Empty;
        private ObservableCollection<User> _users;
        private ObservableCollection<UserWithStats> _filteredUsers;
        private bool _isLoading;
        private int _adminsCount;
        private int _mentorsCount;
        private int _totalStaffCount;
        public bool IsAdmin
        {
            get
            {
                var user = MainWindowViewModel.CurrentUser;
                return user?.Role?.Name == "admin";
            }
        }

        public SettingsPageViewModel()
        {
            LogoutCommand = ReactiveCommand.Create(Logout);
            NavigateToDashboardCommand = ReactiveCommand.Create(NavigateToDashboard);
            NavigateToCoursesCommand = ReactiveCommand.Create(NavigateToCourses);
            NavigateToStudentsCommand = ReactiveCommand.Create(NavigateToStudents);
            NavigateToLessonsCommand = ReactiveCommand.Create(NavigateToLessons);
            NavigateToMessagesCommand = ReactiveCommand.Create(NavigateToMessages);
            NavigateToSettingsCommand = ReactiveCommand.Create(NavigateToSettings);
            NavigateToAnalyticsCommand = ReactiveCommand.Create(NavigateToAnalytics);

            CreateUserCommand = ReactiveCommand.CreateFromTask(CreateUserAsync);
            EditUserCommand = ReactiveCommand.CreateFromTask<UserWithStats>(EditUserAsync);
            DeleteUserCommand = ReactiveCommand.CreateFromTask<UserWithStats>(DeleteUserAsync);

            this.WhenAnyValue(x => x.SearchText).Subscribe(_ => FilterUsers());

            _ = LoadDataAsync();
        }

        #region Properties
        public string UserInfo { get => _userInfo; set => this.RaiseAndSetIfChanged(ref _userInfo, value); }
        public string CurrentDate { get => _currentDate; set => this.RaiseAndSetIfChanged(ref _currentDate, value); }
        public string SearchText { get => _searchText; set => this.RaiseAndSetIfChanged(ref _searchText, value); }
        public bool IsLoading { get => _isLoading; set => this.RaiseAndSetIfChanged(ref _isLoading, value); }
        public int AdminsCount { get => _adminsCount; set => this.RaiseAndSetIfChanged(ref _adminsCount, value); }
        public int MentorsCount { get => _mentorsCount; set => this.RaiseAndSetIfChanged(ref _mentorsCount, value); }
        public int TotalStaffCount { get => _totalStaffCount; set => this.RaiseAndSetIfChanged(ref _totalStaffCount, value); }

        public ObservableCollection<UserWithStats> FilteredUsers
        {
            get => _filteredUsers;
            set => this.RaiseAndSetIfChanged(ref _filteredUsers, value);
        }
        #endregion

        #region Commands
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToDashboardCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToCoursesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToStudentsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToLessonsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToMessagesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToSettingsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToAnalyticsCommand { get; }
        public ReactiveCommand<Unit, Unit> CreateUserCommand { get; }
        public ReactiveCommand<UserWithStats, Unit> EditUserCommand { get; }
        public ReactiveCommand<UserWithStats, Unit> DeleteUserCommand { get; }
        #endregion

        private void NavigateToDashboard() => MainWindowViewModel.Instance.Uc = new MainPage();
        private void NavigateToCourses() => MainWindowViewModel.Instance.Uc = new CoursePage();
        private void NavigateToStudents() => MainWindowViewModel.Instance.Uc = new StudentsPage();
        private void NavigateToLessons() => MainWindowViewModel.Instance.Uc = new LessonsPage();
        private void NavigateToMessages() => MainWindowViewModel.Instance.Uc = new MessagePage();
        private void NavigateToSettings() => MainWindowViewModel.Instance.Uc = new SettingsPage();
        private void NavigateToAnalytics() { /* TODO */ }

        private async Task LoadDataAsync()
        {
            IsLoading = true;
            try
            {
                var currentUser = MainWindowViewModel.CurrentUser;
                UserInfo = currentUser != null ? $"{currentUser.FullName} ({currentUser.Role?.Name ?? "пользователь"})" : "Гость";
                CurrentDate = DateTime.Now.ToString("dd MMMM yyyy, HH:mm");

                var users = await client.GetUsersAsync();
                var roles = await client.GetRolesAsync();

                // Исключаем студентов (RoleId == 3)
                var staffUsers = users.Where(u => u.RoleId != 3).ToList();

                _users = new ObservableCollection<User>(staffUsers);

                AdminsCount = staffUsers.Count(u => u.RoleId == 1);
                MentorsCount = staffUsers.Count(u => u.RoleId == 2);
                TotalStaffCount = staffUsers.Count;

                FilterUsers();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void FilterUsers()
        {
            if (_users == null) return;

            var filtered = _users.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(u =>
                    u.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    u.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    (u.Role?.Name != null && u.Role.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                );
            }

            var usersWithStats = filtered.Select(u => new UserWithStats
            {
                Id = u.Id,
                Email = u.Email,
                FullName = u.FullName,
                RoleId = u.RoleId,
                IsActive = u.IsActive ?? true,
                CreatedAt = u.CreatedAt,
                UpdatedAt = u.UpdatedAt,
                Role = u.Role,
                Initials = GetInitials(u.FullName),
                RoleName = u.Role?.Name == "admin" ? "Администратор" : (u.Role?.Name == "mentor" ? "Наставник" : u.Role?.Name ?? "Пользователь"),
                RoleColor = u.Role?.Name == "admin" ? "#6366F1" : (u.Role?.Name == "mentor" ? "#10B981" : "#F59E0B"),
                AvatarColor = GetAvatarColor(u.Id)
            }).ToList();

            FilteredUsers = new ObservableCollection<UserWithStats>(usersWithStats);
        }

        private async Task CreateUserAsync()
        {
            MainWindowViewModel.Instance.Uc = new AddEditStaffPage();
        }

        private async Task EditUserAsync(UserWithStats user)
        {
            var editPage = new AddEditStaffPage();
            var originalUser = _users.FirstOrDefault(u => u.Id == user.Id);
            if (originalUser != null)
            {
                editPage.DataContext = new AddEditStaffPageViewModel(originalUser);
            }
            MainWindowViewModel.Instance.Uc = editPage;
        }

        private async Task DeleteUserAsync(UserWithStats user)
        {
            await client.DeleteUserAsync(user.Id);
            await LoadDataAsync();
        }

        private string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "??";
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
        }

        private string GetAvatarColor(int id)
        {
            var colors = new[] { "#6366F1", "#10B981", "#F59E0B", "#EF4444", "#8B5CF6", "#EC4899", "#14B8A6" };
            return colors[id % colors.Length];
        }

        private void Logout() => MainWindowViewModel.Instance.Uc = new AuthPage();
    }

    public class UserWithStats
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Role? Role { get; set; }
        public string Initials { get; set; } = string.Empty;
        public string RoleName { get; set; } = string.Empty;
        public string RoleColor { get; set; } = string.Empty;
        public string AvatarColor { get; set; } = string.Empty;
    }
}