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
    public class CoursePageViewModel : ViewModelBase
    {
        private string _userInfo;
        private string _currentDate;
        private string _userInitials;
        private string _courseSearchText = string.Empty;
        private string _groupSearchText = string.Empty;

        private ObservableCollection<CourseWithStats> _courses;
        private ObservableCollection<GroupWithStats> _groups;
        private ObservableCollection<CourseWithStats> _filteredCourses;
        private ObservableCollection<GroupWithStats> _filteredGroups;
        private bool _isLoading;

        public bool IsAdmin
        {
            get
            {
                var user = MainWindowViewModel.CurrentUser;
                return user?.Role?.Name == "admin";
            }
        }

        public CoursePageViewModel()
        {
            LogoutCommand = ReactiveCommand.Create(Logout);
            NavigateToDashboardCommand = ReactiveCommand.Create(NavigateToDashboard);
            NavigateToCoursesCommand = ReactiveCommand.Create(NavigateToCourses);
            NavigateToStudentsCommand = ReactiveCommand.Create(NavigateToStudents);
            NavigateToAssignmentsCommand = ReactiveCommand.Create(NavigateToLessons);
            NavigateToMessagesCommand = ReactiveCommand.Create(NavigateToMessages);
            NavigateToSettingsCommand = ReactiveCommand.Create(NavigateToSettings);

            CreateCourseCommand = ReactiveCommand.CreateFromTask(CreateCourseAsync);
            EditCourseCommand = ReactiveCommand.CreateFromTask<CourseWithStats>(EditCourseAsync);
            DeleteCourseCommand = ReactiveCommand.CreateFromTask<CourseWithStats>(DeleteCourseAsync);
            CreateGroupCommand = ReactiveCommand.CreateFromTask(CreateGroupAsync);
            EditGroupCommand = ReactiveCommand.CreateFromTask<GroupWithStats>(EditGroupAsync);
            DeleteGroupCommand = ReactiveCommand.CreateFromTask<GroupWithStats>(DeleteGroupAsync);

            this.WhenAnyValue(x => x.CourseSearchText).Subscribe(_ => FilterCourses());
            this.WhenAnyValue(x => x.GroupSearchText).Subscribe(_ => FilterGroups());

            _ = LoadDataAsync();
        }

        #region Properties
        public string UserInfo { get => _userInfo; set => this.RaiseAndSetIfChanged(ref _userInfo, value); }
        public string CurrentDate { get => _currentDate; set => this.RaiseAndSetIfChanged(ref _currentDate, value); }
        public string UserInitials { get => _userInitials; set => this.RaiseAndSetIfChanged(ref _userInitials, value); }
        public string CourseSearchText { get => _courseSearchText; set => this.RaiseAndSetIfChanged(ref _courseSearchText, value); }
        public string GroupSearchText { get => _groupSearchText; set => this.RaiseAndSetIfChanged(ref _groupSearchText, value); }
        public bool IsLoading { get => _isLoading; set => this.RaiseAndSetIfChanged(ref _isLoading, value); }

        public ObservableCollection<CourseWithStats> FilteredCourses { get => _filteredCourses; set => this.RaiseAndSetIfChanged(ref _filteredCourses, value); }
        public ObservableCollection<GroupWithStats> FilteredGroups { get => _filteredGroups; set => this.RaiseAndSetIfChanged(ref _filteredGroups, value); }
        #endregion

        #region Commands
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToDashboardCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToCoursesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToStudentsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToAssignmentsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToMessagesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToSettingsCommand { get; }
        public ReactiveCommand<Unit, Unit> CreateCourseCommand { get; }
        public ReactiveCommand<CourseWithStats, Unit> EditCourseCommand { get; }
        public ReactiveCommand<CourseWithStats, Unit> DeleteCourseCommand { get; }
        public ReactiveCommand<Unit, Unit> CreateGroupCommand { get; }
        public ReactiveCommand<GroupWithStats, Unit> EditGroupCommand { get; }
        public ReactiveCommand<GroupWithStats, Unit> DeleteGroupCommand { get; }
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
                UserInitials = GetInitials(currentUser?.FullName);

                var courses = await client.GetCoursesAsync();
                var groups = await client.GetGroupsAsync();
                var users = await client.GetUsersAsync();
                var modules = await client.GetModulesAsync();
                var assignments = await client.GetAssignmentsAsync();

                var coursesWithStats = courses.Select(c => new CourseWithStats
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    IsPublished = c.IsPublished,
                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt,
                    ModulesCount = modules.Count(m => m.CourseId == c.Id),
                    AssignmentsCount = assignments.Count(a => a.CourseId == c.Id)
                }).ToList();

                var groupsWithStats = groups.Select(g => new GroupWithStats
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description,
                    CreatedAt = g.CreatedAt,
                    StudentsCount = users.Count(u => u.GroupId == g.Id)
                }).ToList();

                _courses = new ObservableCollection<CourseWithStats>(coursesWithStats);
                _groups = new ObservableCollection<GroupWithStats>(groupsWithStats);

                FilterCourses();
                FilterGroups();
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

        private void FilterCourses()
        {
            if (_courses == null) return;
            var filtered = string.IsNullOrWhiteSpace(CourseSearchText)
                ? _courses
                : new ObservableCollection<CourseWithStats>(_courses.
                Where(c => c.Title.Contains(CourseSearchText, StringComparison.OrdinalIgnoreCase)));
            FilteredCourses = filtered;
        }

        private void FilterGroups()
        {
            if (_groups == null) return;
            var filtered = string.IsNullOrWhiteSpace(GroupSearchText)
                ? _groups
                : new ObservableCollection<GroupWithStats>(_groups.Where(g => g.Name.Contains(GroupSearchText, StringComparison.OrdinalIgnoreCase)));
            FilteredGroups = filtered;
        }

        private async Task CreateCourseAsync()
        {
            MainWindowViewModel.Instance.Uc = new AddEditCoursePage();
        }

        private async Task EditCourseAsync(CourseWithStats course)
        {
            var editPage = new AddEditCoursePage();
            editPage.DataContext = new AddEditCoursePageViewModel(course);
            MainWindowViewModel.Instance.Uc = editPage;
        }

        private async Task DeleteCourseAsync(CourseWithStats course)
        {
            await client.DeleteCourseAsync(course.Id);
            await LoadDataAsync();
        }

        private async Task CreateGroupAsync()
        {
            MainWindowViewModel.Instance.Uc = new AddEditGroupPage();
        }

        private async Task EditGroupAsync(GroupWithStats group)
        {
            var editPage = new AddEditGroupPage();
            editPage.DataContext = new AddEditGroupPageViewModel(group);
            MainWindowViewModel.Instance.Uc = editPage;
        }

        private async Task DeleteGroupAsync(GroupWithStats group)
        {
            await client.DeleteGroupAsync(group.Id);
            await LoadDataAsync();
        }

        private string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "JD";
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
        }

        private void Logout() => MainWindowViewModel.Instance.Uc = new AuthPage();
    }

    public class CourseWithStats : Course
    {
        public int ModulesCount { get; set; }
        public int AssignmentsCount { get; set; }
    }

    public class GroupWithStats : Group
    {
        public int StudentsCount { get; set; }
    }
}