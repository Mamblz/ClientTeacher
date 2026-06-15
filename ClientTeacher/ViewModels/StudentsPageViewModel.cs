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
    public class StudentsPageViewModel : ViewModelBase
    {
        private string _userInfo;
        private string _currentDate;
        private string _searchText = string.Empty;
        private Group _selectedGroup;
        private ObservableCollection<User> _students;
        private ObservableCollection<Group> _groups;
        private ObservableCollection<StudentWithStats> _filteredStudents;
        private bool _isLoading;
        public bool IsAdmin
        {
            get
            {
                var user = MainWindowViewModel.CurrentUser;
                return user?.Role?.Name == "admin";
            }
        }

        public StudentsPageViewModel()
        {
            LogoutCommand = ReactiveCommand.Create(Logout);
            NavigateToDashboardCommand = ReactiveCommand.Create(NavigateToDashboard);
            NavigateToCoursesCommand = ReactiveCommand.Create(NavigateToCourses);
            NavigateToStudentsCommand = ReactiveCommand.Create(NavigateToStudents);
            NavigateToAssignmentsCommand = ReactiveCommand.Create(NavigateToLessons);
            NavigateToMessagesCommand = ReactiveCommand.Create(NavigateToMessages);
            NavigateToSettingsCommand = ReactiveCommand.Create(NavigateToSettings);
            NavigateToLessonsCommand = ReactiveCommand.Create(NavigateToLessons);

            CreateStudentCommand = ReactiveCommand.CreateFromTask(CreateStudentAsync);
            EditStudentCommand = ReactiveCommand.CreateFromTask<StudentWithStats>(EditStudentAsync);
            DeleteStudentCommand = ReactiveCommand.CreateFromTask<StudentWithStats>(DeleteStudentAsync);

            this.WhenAnyValue(x => x.SearchText).Subscribe(_ => FilterStudents());
            this.WhenAnyValue(x => x.SelectedGroup).Subscribe(_ => FilterStudents());

            _ = LoadDataAsync();
        }

        #region Properties
        public string UserInfo { get => _userInfo; set => this.RaiseAndSetIfChanged(ref _userInfo, value); }
        public string CurrentDate { get => _currentDate; set => this.RaiseAndSetIfChanged(ref _currentDate, value); }
        public string SearchText { get => _searchText; set => this.RaiseAndSetIfChanged(ref _searchText, value); }
        public Group SelectedGroup { get => _selectedGroup; set => this.RaiseAndSetIfChanged(ref _selectedGroup, value); }
        public bool IsLoading { get => _isLoading; set => this.RaiseAndSetIfChanged(ref _isLoading, value); }

        public ObservableCollection<User> Students
        {
            get => _students;
            set => this.RaiseAndSetIfChanged(ref _students, value);
        }

        public ObservableCollection<Group> Groups
        {
            get => _groups;
            set => this.RaiseAndSetIfChanged(ref _groups, value);
        }

        public ObservableCollection<StudentWithStats> FilteredStudents
        {
            get => _filteredStudents;
            set => this.RaiseAndSetIfChanged(ref _filteredStudents, value);
        }
        #endregion

        #region Commands
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToDashboardCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToCoursesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToStudentsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToAssignmentsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToMessagesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToSettingsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToLessonsCommand { get; }
        public ReactiveCommand<Unit, Unit> CreateStudentCommand { get; }
        public ReactiveCommand<StudentWithStats, Unit> EditStudentCommand { get; }
        public ReactiveCommand<StudentWithStats, Unit> DeleteStudentCommand { get; }
        #endregion

        private void NavigateToDashboard() => MainWindowViewModel.Instance.Uc = new MainPage();
        private void NavigateToCourses() => MainWindowViewModel.Instance.Uc = new CoursePage();
        private void NavigateToStudents() => MainWindowViewModel.Instance.Uc = new StudentsPage();
        private void NavigateToLessons() => MainWindowViewModel.Instance.Uc = new LessonsPage();
        private void NavigateToMessages() => MainWindowViewModel.Instance.Uc = new MessagePage();
        private void NavigateToSettings() => MainWindowViewModel.Instance.Uc = new SettingsPage();

        private async Task LoadDataAsync()
        {
            IsLoading = true;
            try
            {
                var currentUser = MainWindowViewModel.CurrentUser;
                UserInfo = currentUser != null ? $"{currentUser.FullName} ({currentUser.Role?.Name ?? "пользователь"})" : "Гость";
                CurrentDate = DateTime.Now.ToString("dd MMMM yyyy, HH:mm");

                var users = await client.GetUsersAsync();
                var groups = await client.GetGroupsAsync();

                var students = users.Where(u => u.RoleId == 3).ToList();

                Students = new ObservableCollection<User>(students);
                Groups = new ObservableCollection<Group>(groups);
                Groups.Insert(0, new Group { Id = 0, Name = "Все группы" });

                FilterStudents();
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

        private void FilterStudents()
        {
            if (Students == null) return;

            var filtered = Students.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filtered = filtered.Where(s =>
                    s.FullName.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    s.Email.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    (s.Group?.Name != null && s.Group.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
                );
            }

            if (SelectedGroup != null && SelectedGroup.Id > 0)
            {
                filtered = filtered.Where(s => s.GroupId == SelectedGroup.Id);
            }

            var studentsWithStats = filtered.Select(s => new StudentWithStats
            {
                Id = s.Id,
                Email = s.Email,
                FullName = s.FullName,
                RoleId = s.RoleId,
                GroupId = s.GroupId,
                IsActive = s.IsActive ?? true,
                CreatedAt = s.CreatedAt,
                UpdatedAt = s.UpdatedAt,
                Group = s.Group,
                Initials = GetInitials(s.FullName),
                StatusText = (s.IsActive ?? true) ? "Активен" : "Неактивен",
                GroupName = s.Group?.Name
            }).ToList();

            FilteredStudents = new ObservableCollection<StudentWithStats>(studentsWithStats);
        }

        private async Task CreateStudentAsync()
        {
            MainWindowViewModel.Instance.Uc = new AddEditStudentPage();
        }

        private async Task EditStudentAsync(StudentWithStats student)
        {
            var user = new User
            {
                Id = student.Id,
                Email = student.Email,
                FullName = student.FullName,
                RoleId = student.RoleId,
                GroupId = student.GroupId,
                IsActive = student.IsActive,
                CreatedAt = student.CreatedAt,
                UpdatedAt = student.UpdatedAt
            };

            var editPage = new AddEditStudentPage();
            editPage.DataContext = new AddEditStudentPageViewModel(user);
            MainWindowViewModel.Instance.Uc = editPage;
        }

        private async Task DeleteStudentAsync(StudentWithStats student)
        {
            await client.DeleteUserAsync(student.Id);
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

        private void Logout() => MainWindowViewModel.Instance.Uc = new AuthPage();
    }

    public class StudentWithStats
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public int RoleId { get; set; }
        public int? GroupId { get; set; }
        public bool IsActive { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public Group? Group { get; set; }
        public string Initials { get; set; } = string.Empty;
        public string StatusText { get; set; } = string.Empty;
        public string GroupName { get; set; } = string.Empty;
    }
}