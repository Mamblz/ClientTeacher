using ClientTeacher.Models;
using ClientTeacher.Views;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using ReactiveUI;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Pipelines;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;

namespace ClientTeacher.ViewModels
{
    public class MainPageViewModel : ViewModelBase
    {
        private string _userInfo;
        private string _currentDate;
        private string _userInitials;
        private int _totalCourses;
        private int _totalStudents;
        private int _pendingAssignments;
        private string _averageScore;
        private ObservableCollection<RecentAssignment> _recentAssignments;
        private ObservableCollection<ActiveCourse> _activeCourses;
        private ObservableCollection<RecentMessage> _recentMessages;
        private ObservableCollection<NotificationItem> _notifications;
        private ObservableCollection<CourseStat> _courseStats;
        private bool _isLoading;
        public bool IsAdmin
        {
            get
            {
                var user = MainWindowViewModel.CurrentUser;
                return user?.Role?.Name == "admin";
            }
        }
        private ISeries[] _studentActivitySeries;
        private ISeries[] _gradeDistributionSeries;


        public MainPageViewModel()
        {
            LogoutCommand = ReactiveCommand.Create(Logout);
            NavigateToDashboardCommand = ReactiveCommand.Create(NavigateToDashboard);
            NavigateToCoursesCommand = ReactiveCommand.Create(NavigateToCourses);
            NavigateToStudentsCommand = ReactiveCommand.Create(NavigateToStudents);
            NavigateToAssignmentsCommand = ReactiveCommand.Create(NavigateToLessons);
            NavigateToMessagesCommand = ReactiveCommand.Create(NavigateToMessages);
            NavigateToSettingsCommand = ReactiveCommand.Create(NavigateToSettings);

            LoadDataAsync();
        }

        #region Properties

        public string UserInfo
        {
            get => _userInfo;
            set => this.RaiseAndSetIfChanged(ref _userInfo, value);
        }

        public string CurrentDate
        {
            get => _currentDate;
            set => this.RaiseAndSetIfChanged(ref _currentDate, value);
        }

        public string UserInitials
        {
            get => _userInitials;
            set => this.RaiseAndSetIfChanged(ref _userInitials, value);
        }

        public int TotalCourses
        {
            get => _totalCourses;
            set => this.RaiseAndSetIfChanged(ref _totalCourses, value);
        }

        public int TotalStudents
        {
            get => _totalStudents;
            set => this.RaiseAndSetIfChanged(ref _totalStudents, value);
        }

        public int PendingAssignments
        {
            get => _pendingAssignments;
            set => this.RaiseAndSetIfChanged(ref _pendingAssignments, value);
        }

        public string AverageScore
        {
            get => _averageScore;
            set => this.RaiseAndSetIfChanged(ref _averageScore, value);
        }

        public ObservableCollection<RecentAssignment> RecentAssignments
        {
            get => _recentAssignments;
            set => this.RaiseAndSetIfChanged(ref _recentAssignments, value);
        }

        public ObservableCollection<ActiveCourse> ActiveCourses
        {
            get => _activeCourses;
            set => this.RaiseAndSetIfChanged(ref _activeCourses, value);
        }

        public ObservableCollection<RecentMessage> RecentMessages
        {
            get => _recentMessages;
            set => this.RaiseAndSetIfChanged(ref _recentMessages, value);
        }

        public ObservableCollection<NotificationItem> Notifications
        {
            get => _notifications;
            set => this.RaiseAndSetIfChanged(ref _notifications, value);
        }

        public ObservableCollection<CourseStat> CourseStats
        {
            get => _courseStats;
            set => this.RaiseAndSetIfChanged(ref _courseStats, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => this.RaiseAndSetIfChanged(ref _isLoading, value);
        }

        public ISeries[] StudentActivitySeries
        {
            get => _studentActivitySeries;
            set => this.RaiseAndSetIfChanged(ref _studentActivitySeries, value);
        }

        public ISeries[] GradeDistributionSeries
        {
            get => _gradeDistributionSeries;
            set => this.RaiseAndSetIfChanged(ref _gradeDistributionSeries, value);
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

        #endregion

        #region Navigation Logic

        private void NavigateToDashboard() => MainWindowViewModel.Instance.Uc = new MainPage();
        private void NavigateToCourses() => MainWindowViewModel.Instance.Uc = new CoursePage();
        private void NavigateToStudents() => MainWindowViewModel.Instance.Uc = new StudentsPage();
        private void NavigateToLessons() => MainWindowViewModel.Instance.Uc = new LessonsPage();
        private void NavigateToMessages() => MainWindowViewModel.Instance.Uc = new MessagePage();
        private void NavigateToSettings() => MainWindowViewModel.Instance.Uc = new SettingsPage();
        private void Logout() => MainWindowViewModel.Instance.Uc = new AuthPage();
        private Axis[] _xAxes;
        private Axis[] _yAxes;

        public Axis[] XAxes
        {
            get => _xAxes;
            set => this.RaiseAndSetIfChanged(ref _xAxes, value);
        }

        public Axis[] YAxes
        {
            get => _yAxes;
            set => this.RaiseAndSetIfChanged(ref _yAxes, value);
        }

        #endregion

        private async void LoadDataAsync()
        {
            IsLoading = true;
            try
            {
                var currentUser = MainWindowViewModel.CurrentUser;
                UserInfo = currentUser != null ? $"{currentUser.FullName} ({currentUser.Role?.Name ?? "пользователь"})" : "Гость";
                CurrentDate = DateTime.Now.ToString("dd MMMM yyyy, HH:mm");
                UserInitials = GetInitials(currentUser?.FullName);

                var courses = await client.GetCoursesAsync();
                TotalCourses = courses.Count;

                var users = await client.GetUsersAsync();
                TotalStudents = users.Count(u => u.RoleId == 3);

                var submissions = await client.GetSubmissionsAsync();
                PendingAssignments = submissions.Count(s => s.Status == "pending");

                var completedSubmissions = submissions.Where(s => s.Score.HasValue && s.Status == "approved").ToList();
                AverageScore = completedSubmissions.Any() ? completedSubmissions.Average(s => s.Score.Value).ToString("F1") : "0";

                var recentSubmissions = submissions
                    .Where(s => s.Status == "pending")
                    .OrderByDescending(s => s.SubmittedAt)
                    .Take(10)
                    .ToList();

                RecentAssignments = new ObservableCollection<RecentAssignment>();
                foreach (var sub in recentSubmissions)
                {
                    var student = users.FirstOrDefault(u => u.Id == sub.StudentId);
                    var assignment = await client.GetAssignmentByIdAsync(sub.AssignmentId);

                    RecentAssignments.Add(new RecentAssignment
                    {
                        Title = assignment?.Title ?? "Задание",
                        StudentName = student?.FullName ?? "Студент",
                        Status = "На проверке",
                        StatusColor = "#F59E0B"
                    });
                }

                var publishedCourses = courses.Where(c => c.IsPublished == true).Take(5).ToList();
                ActiveCourses = new ObservableCollection<ActiveCourse>();
                var allAssignments = await client.GetAssignmentsAsync();

                foreach (var course in publishedCourses)
                {
                    var assignmentsForCourse = allAssignments.Where(a => a.CourseId == course.Id).ToList();
                    var courseSubmissions = submissions.Where(s => assignmentsForCourse.Any(a => a.Id == s.AssignmentId)).ToList();
                    var uniqueStudents = courseSubmissions.Select(s => s.StudentId).Distinct().Count();
                    var completedCount = courseSubmissions.Count(s => s.Status == "approved");
                    var completionRate = courseSubmissions.Any() ? (int)((double)completedCount / courseSubmissions.Count() * 100) : 0;

                    ActiveCourses.Add(new ActiveCourse
                    {
                        Title = course.Title.Length > 25 ? course.Title.Substring(0, 25) + "..." : course.Title,
                        Progress = $"{courseSubmissions.Count} заданий, {completionRate}%",
                        ProgressValue = completionRate,
                        StudentsCount = $"{uniqueStudents} чел."
                    });
                }

                if (currentUser != null)
                {
                    await LoadSocialData(currentUser.Id, users);
                }

                await CreateChartsAsync(courses, submissions, users);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки данных: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task LoadSocialData(int userId, List<User> users)
        {
            try
            {
                var messages = await client.GetConversationAsync(userId, 0);
                RecentMessages = new ObservableCollection<RecentMessage>(messages.OrderByDescending(m => m.CreatedAt).Take(5).Select(m => new RecentMessage
                {
                    SenderName = users.FirstOrDefault(u => u.Id == m.SenderId)?.FullName ?? "Пользователь",
                    Initials = GetInitials(users.FirstOrDefault(u => u.Id == m.SenderId)?.FullName),
                    Message = m.Message1?.Length > 50 ? m.Message1.Substring(0, 50) + "..." : m.Message1,
                    Time = m.CreatedAt?.ToString("HH:mm") ?? ""
                }));

                var notifications = await client.GetNotificationsByUserAsync(userId);
                Notifications = new ObservableCollection<NotificationItem>(notifications.OrderByDescending(n => n.CreatedAt).Take(8).Select(n => new NotificationItem
                {
                    Icon = GetNotificationIcon(n.Type),
                    Title = n.Title,
                    Message = n.Message?.Length > 60 ? n.Message.Substring(0, 60) + "..." : n.Message,
                    Time = n.CreatedAt?.ToString("dd.MM.yyyy") ?? ""
                }));
            }
            catch { }
        }


        private async Task CreateChartsAsync(List<Course> courses, List<Submission> submissions, List<User> users)
        {
            try
            {
                var scatterPoints = new ObservableCollection<ObservablePoint>();

                var lastSubmissions = submissions
                    .Where(s => s.Score.HasValue)
                    .OrderByDescending(s => s.SubmittedAt)
                    .Take(20)
                    .Reverse()
                    .ToList();

                for (int i = 0; i < lastSubmissions.Count; i++)
                {
                    scatterPoints.Add(new ObservablePoint(i + 1, lastSubmissions[i].Score.Value));
                }

                StudentActivitySeries = new ISeries[]
                {
            new LineSeries<ObservablePoint>
            {
                Name = "Результаты тестов",
                Values = scatterPoints,

                Stroke = new SolidColorPaint(SKColor.Parse("#6366F1")) { StrokeThickness = 3 },

                GeometrySize = 12,
                GeometryFill = new SolidColorPaint(SKColor.Parse("#6366F1")),
                GeometryStroke = new SolidColorPaint(SKColor.Parse("#FFFFFF")) { StrokeThickness = 2 },

                LineSmoothness = 0.5,

                Fill = new SolidColorPaint(SKColor.Parse("#6366F1").WithAlpha(15)),

                YToolTipLabelFormatter = point => $"{point.Coordinate.PrimaryValue} баллов"
            }
                };

                XAxes = new Axis[]
                {
            new Axis { Name = "Порядковый номер работы", SeparatorsPaint = null }
                };

                YAxes = new Axis[]
                {
            new Axis
            {
                Name = "Баллы",
                MinLimit = 0,
                MaxLimit = 100,
                SeparatorsPaint = new SolidColorPaint(SKColor.Parse("#F1F5F9")) { StrokeThickness = 1 }
            }
                };

                var grades = submissions
                    .Where(s => s.Score.HasValue && s.Status == "approved")
                    .Select(s => s.Score.Value)
                    .ToList();

                var gradeCounts = new int[5];
                foreach (var g in grades)
                {
                    if (g < 60) gradeCounts[0]++;
                    else if (g < 70) gradeCounts[1]++;
                    else if (g < 80) gradeCounts[2]++;
                    else if (g < 90) gradeCounts[3]++;
                    else gradeCounts[4]++;
                }

                var gradeLabels = new[] { "Неуд.", "Удовл.", "Хорошо", "Очень хорошо", "Отлично" };
                var gradeColors = new[] { "#EF4444", "#F59E0B", "#FBBF24", "#10B981", "#6366F1" };

                GradeDistributionSeries = gradeCounts.Select((count, index) => new PieSeries<int>
                {
                    Values = new[] { count },
                    Name = gradeLabels[index],
                    Fill = new SolidColorPaint(SKColor.Parse(gradeColors[index])),
                    InnerRadius = 45,
                    ToolTipLabelFormatter = point => $"{point.Context.Series.Name}"
                }).ToArray();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка графиков: {ex.Message}");
            }
        }

        private string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "??";
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            return parts.Length >= 2
                ? $"{parts[0][0]}{parts[1][0]}".ToUpper()
                : parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
        }

        private string GetNotificationIcon(string type) => type?.ToLower() switch
        {
            "success" => "✅",
            "warning" => "⚠️",
            "error" => "❌",
            _ => "📢"
        };
    }

    #region Helper Classes

    public class RecentAssignment { public string Title { get; set; } public string StudentName { get; set; } public string Status { get; set; } public string StatusColor { get; set; } }
    public class ActiveCourse { public string Title { get; set; } public string Progress { get; set; } public double ProgressValue { get; set; } public string StudentsCount { get; set; } }
    public class RecentMessage { public string SenderName { get; set; } public string Initials { get; set; } public string Message { get; set; } public string Time { get; set; } }
    public class NotificationItem { public string Icon { get; set; } public string Title { get; set; } public string Message { get; set; } public string Time { get; set; } }
    public class CourseStat { public string Title { get; set; } public string StudentsCount { get; set; } public string AssignmentsCount { get; set; } public string CompletedCount { get; set; } public string CompletionRate { get; set; } }

    #endregion
}