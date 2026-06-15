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
    public class LessonsPageViewModel : ViewModelBase
    {
        private string _userInfo;
        private string _currentDate;
        private ObservableCollection<Course> _courses;
        private Course _selectedCourse;
        private ObservableCollection<Lesson> _lessons;
        private ObservableCollection<Assignment> _assignments;
        private ObservableCollection<Lesson> _filteredLessons;
        private ObservableCollection<Assignment> _filteredAssignments;
        private ObservableCollection<SubmissionWithInfo> _pendingSubmissions;
        private string _lessonSearchText = string.Empty;
        private string _assignmentSearchText = string.Empty;
        private bool _isLoading;

        public bool CanManageContent => IsAdmin || IsTeacher;
        public bool IsAdmin => MainWindowViewModel.CurrentUser?.Role?.Name == "admin";
        public bool IsTeacher => MainWindowViewModel.CurrentUser?.Role?.Name is "teacher" or "mentor";

        public LessonsPageViewModel()
        {
            LogoutCommand = ReactiveCommand.Create(Logout);
            NavigateToDashboardCommand = ReactiveCommand.Create(NavigateToDashboard);
            NavigateToCoursesCommand = ReactiveCommand.Create(NavigateToCourses);
            NavigateToStudentsCommand = ReactiveCommand.Create(NavigateToStudents);
            NavigateToLessonsCommand = ReactiveCommand.Create(NavigateToLessons);
            NavigateToMessagesCommand = ReactiveCommand.Create(NavigateToMessages);
            NavigateToSettingsCommand = ReactiveCommand.Create(NavigateToSettings);

            CreateLessonCommand = ReactiveCommand.CreateFromTask(CreateLessonAsync);
            EditLessonCommand = ReactiveCommand.CreateFromTask<Lesson>(EditLessonAsync);
            DeleteLessonCommand = ReactiveCommand.CreateFromTask<Lesson>(DeleteLessonAsync);
            CreateAssignmentCommand = ReactiveCommand.CreateFromTask(CreateAssignmentAsync);
            EditAssignmentCommand = ReactiveCommand.CreateFromTask<Assignment>(EditAssignmentAsync);
            DeleteAssignmentCommand = ReactiveCommand.CreateFromTask<Assignment>(DeleteAssignmentAsync);

            ApproveSubmissionCommand = ReactiveCommand.CreateFromTask<SubmissionWithInfo>(ApproveSubmissionAsync);

            this.WhenAnyValue(x => x.SelectedCourse).Subscribe(_ =>
            {
                LoadLessonsAndAssignments();
                LoadSubmissions();
            });
            this.WhenAnyValue(x => x.LessonSearchText).Subscribe(_ => FilterLessons());
            this.WhenAnyValue(x => x.AssignmentSearchText).Subscribe(_ => FilterAssignments());

            _ = LoadDataAsync();
        }

        public string UserInfo { get => _userInfo; set => this.RaiseAndSetIfChanged(ref _userInfo, value); }
        public string CurrentDate { get => _currentDate; set => this.RaiseAndSetIfChanged(ref _currentDate, value); }
        public bool IsLoading { get => _isLoading; set => this.RaiseAndSetIfChanged(ref _isLoading, value); }
        public string LessonSearchText { get => _lessonSearchText; set => this.RaiseAndSetIfChanged(ref _lessonSearchText, value); }
        public string AssignmentSearchText { get => _assignmentSearchText; set => this.RaiseAndSetIfChanged(ref _assignmentSearchText, value); }

        public ObservableCollection<Course> Courses { get => _courses; set => this.RaiseAndSetIfChanged(ref _courses, value); }
        public Course SelectedCourse { get => _selectedCourse; set => this.RaiseAndSetIfChanged(ref _selectedCourse, value); }
        public ObservableCollection<Lesson> FilteredLessons { get => _filteredLessons; set => this.RaiseAndSetIfChanged(ref _filteredLessons, value); }
        public ObservableCollection<Assignment> FilteredAssignments { get => _filteredAssignments; set => this.RaiseAndSetIfChanged(ref _filteredAssignments, value); }
        public ObservableCollection<SubmissionWithInfo> PendingSubmissions { get => _pendingSubmissions; set => this.RaiseAndSetIfChanged(ref _pendingSubmissions, value); }

        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToDashboardCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToCoursesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToStudentsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToLessonsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToMessagesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToSettingsCommand { get; }
        public ReactiveCommand<Unit, Unit> CreateLessonCommand { get; }
        public ReactiveCommand<Lesson, Unit> EditLessonCommand { get; }
        public ReactiveCommand<Lesson, Unit> DeleteLessonCommand { get; }
        public ReactiveCommand<Unit, Unit> CreateAssignmentCommand { get; }
        public ReactiveCommand<Assignment, Unit> EditAssignmentCommand { get; }
        public ReactiveCommand<Assignment, Unit> DeleteAssignmentCommand { get; }
        public ReactiveCommand<SubmissionWithInfo, Unit> ApproveSubmissionCommand { get; }

        private void NavigateToDashboard() => MainWindowViewModel.Instance.Uc = new MainPage();
        private void NavigateToCourses() => MainWindowViewModel.Instance.Uc = new CoursePage();
        private void NavigateToStudents() => MainWindowViewModel.Instance.Uc = new StudentsPage();
        private void NavigateToLessons() => MainWindowViewModel.Instance.Uc = new LessonsPage();
        private void NavigateToMessages() => MainWindowViewModel.Instance.Uc = new MessagePage();
        private void NavigateToSettings() => MainWindowViewModel.Instance.Uc = new SettingsPage();
        private void Logout() => MainWindowViewModel.Instance.Uc = new AuthPage();

        private async Task LoadDataAsync()
        {
            IsLoading = true;
            try
            {
                var currentUser = MainWindowViewModel.CurrentUser;
                UserInfo = currentUser != null ? $"{currentUser.FullName} ({currentUser.Role?.Name ?? "пользователь"})" : "Гость";
                CurrentDate = DateTime.Now.ToString("dd MMMM yyyy, HH:mm");

                var courses = await client.GetCoursesAsync();
                Courses = new ObservableCollection<Course>(courses);
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { IsLoading = false; }
        }

        private async void LoadLessonsAndAssignments()
        {
            if (SelectedCourse == null) return;
            IsLoading = true;
            try
            {
                var allLessons = await client.GetLessonsAsync();
                var allModules = await client.GetModulesAsync();
                var courseModules = allModules.Where(m => m.CourseId == SelectedCourse.Id).ToList();

                _lessons = new ObservableCollection<Lesson>(allLessons.Where(l => courseModules.Any(m => m.Id == l.ModuleId)).ToList());

                var allAssignments = await client.GetAssignmentsAsync();
                _assignments = new ObservableCollection<Assignment>(allAssignments.Where(a => a.CourseId == SelectedCourse.Id).ToList());

                FilterLessons();
                FilterAssignments();
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { IsLoading = false; }
        }

        private void FilterLessons()
        {
            if (_lessons == null) return;
            FilteredLessons = string.IsNullOrWhiteSpace(LessonSearchText) ? _lessons :
                new ObservableCollection<Lesson>(_lessons.Where(l => l.Title.Contains(LessonSearchText, StringComparison.OrdinalIgnoreCase)));
        }

        private void FilterAssignments()
        {
            if (_assignments == null) return;
            FilteredAssignments = string.IsNullOrWhiteSpace(AssignmentSearchText) ? _assignments :
                new ObservableCollection<Assignment>(_assignments.Where(a => a.Title.Contains(AssignmentSearchText, StringComparison.OrdinalIgnoreCase)));
        }

        private async void LoadSubmissions()
        {
            if (SelectedCourse == null) return;

            IsLoading = true;
            try
            {
                var allSubmissions = await client.GetSubmissionsAsync();
                var allAssignments = await client.GetAssignmentsAsync();
                var allUsers = await client.GetUsersAsync();

                var courseAssignments = allAssignments.Where(a => a.CourseId == SelectedCourse.Id).ToList();
                var submissionsList = allSubmissions.Where(s => courseAssignments.Any(a => a.Id == s.AssignmentId)).ToList();

                var pendingSubmissionsWithInfo = new ObservableCollection<SubmissionWithInfo>();

                foreach (var sub in submissionsList)
                {
                    var assignment = courseAssignments.FirstOrDefault(a => a.Id == sub.AssignmentId);
                    var student = allUsers.FirstOrDefault(u => u.Id == sub.StudentId);

                    if (sub.Status == "pending")
                    {
                        pendingSubmissionsWithInfo.Add(new SubmissionWithInfo
                        {
                            Id = sub.Id,
                            AssignmentTitle = assignment?.Title ?? "Задание",
                            StudentName = student?.FullName ?? "Студент",
                            SubmittedAt = sub.SubmittedAt,
                            RawAnswer = sub.Answer ?? "",
                            Status = sub.Status,
                            NewScore = sub.Score?.ToString() ?? ""
                        });
                    }
                }
                PendingSubmissions = pendingSubmissionsWithInfo;
            }
            catch (Exception ex) { Console.WriteLine(ex.Message); }
            finally { IsLoading = false; }
        }

        private async Task ApproveSubmissionAsync(SubmissionWithInfo sub)
        {
            if (sub == null) return;

            if (!int.TryParse(sub.NewScore, out int score) || score < 0)
            {
                Console.WriteLine("Неверный формат оценки");
                return;
            }

            IsLoading = true;
            try
            {
                var existingSubmission = await client.GetSubmissionByIdAsync(sub.Id);
                if (existingSubmission != null)
                {
                    existingSubmission.Score = score;
                    existingSubmission.Status = "approved";
                    existingSubmission.Feedback = sub.TeacherComment;
                    existingSubmission.ReviewedAt = DateTime.Now;
                    existingSubmission.ReviewedBy = MainWindowViewModel.CurrentUser?.Id;

                    await client.UpdateSubmissionAsync(existingSubmission);
                    LoadSubmissions();
                    Console.WriteLine($"Работа оценена на {score} баллов");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при оценке: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task CreateLessonAsync()
        {
            if (SelectedCourse == null) return;
            var addPage = new AddEditLessonPage();
            addPage.DataContext = new AddEditLessonPageViewModel();
            MainWindowViewModel.Instance.Uc = addPage;
        }

        private async Task EditLessonAsync(Lesson lesson)
        {
            if (lesson == null) return;
            var allModules = await client.GetModulesAsync();
            var module = allModules.FirstOrDefault(m => m.Id == lesson.ModuleId);
            var course = module != null ? await client.GetCourseByIdAsync(module.CourseId) : null;

            var editPage = new AddEditLessonPage();
            editPage.DataContext = new AddEditLessonPageViewModel(lesson, lesson.ModuleId, course?.Id);
            MainWindowViewModel.Instance.Uc = editPage;
        }

        private async Task DeleteLessonAsync(Lesson l)
        {
            if (l == null) return;
            await client.DeleteLessonAsync(l.Id);
            LoadLessonsAndAssignments();
        }

        private async Task CreateAssignmentAsync()
        {
            if (SelectedCourse == null) return;
            var addPage = new AddEditExercisePage();
            addPage.DataContext = new AddEditExercisePageViewModel();
            MainWindowViewModel.Instance.Uc = addPage;
        }

        private async Task EditAssignmentAsync(Assignment assignment)
        {
            if (assignment == null) return;
            var editPage = new AddEditExercisePage();
            editPage.DataContext = new AddEditExercisePageViewModel(assignment);
            MainWindowViewModel.Instance.Uc = editPage;
        }

        private async Task DeleteAssignmentAsync(Assignment a)
        {
            if (a == null) return;
            await client.DeleteAssignmentAsync(a.Id);
            LoadLessonsAndAssignments();
        }
    }

    public class SubmissionWithInfo : ReactiveObject
    {
        public int Id { get; set; }
        public string AssignmentTitle { get; set; } = string.Empty;
        public string StudentName { get; set; } = string.Empty;
        public DateTime? SubmittedAt { get; set; }
        public string RawAnswer { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        private string _newScore;
        public string NewScore
        {
            get => _newScore;
            set => this.RaiseAndSetIfChanged(ref _newScore, value);
        }

        private string _teacherComment;
        public string TeacherComment
        {
            get => _teacherComment;
            set => this.RaiseAndSetIfChanged(ref _teacherComment, value);
        }

        public string FormattedAnswer
        {
            get
            {
                if (string.IsNullOrWhiteSpace(RawAnswer)) return "Ответ отсутствует";
                return RawAnswer;
            }
        }

        public string StatusIcon => Status == "pending" ? "⏳" : (Status == "approved" ? "✓" : "✗");
        public string StatusColor => Status == "pending" ? "#F59E0B" : (Status == "approved" ? "#10B981" : "#EF4444");
    }
}