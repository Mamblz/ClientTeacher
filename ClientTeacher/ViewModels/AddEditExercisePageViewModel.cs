using ClientTeacher.Models;
using ClientTeacher.Views;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;

namespace ClientTeacher.ViewModels
{
    public class AddEditExercisePageViewModel : ViewModelBase
    {
        private int? _assignmentId;
        private Course _selectedCourse;
        private string _assignmentTitle = string.Empty;
        private string _description = string.Empty;
        private string _selectedAssignmentType = "test";
        private string _maxScore = "100";
        private string _timeLimit = string.Empty;
        private string _titleText = "Добавление задания";
        private string _errorMessage = string.Empty;
        private ObservableCollection<Course> _courses;
        private ObservableCollection<string> _assignmentTypes;
        private bool _isEditMode;

        public AddEditExercisePageViewModel()
        {
            AssignmentTypes = new ObservableCollection<string> { "test", "code_task" };
            SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync);
            CancelCommand = ReactiveCommand.Create(Cancel);
            _ = LoadCoursesAsync();
        }

        public AddEditExercisePageViewModel(Assignment assignment) : this()
        {
            _assignmentId = assignment.Id;
            AssignmentTitle = assignment.Title;
            Description = assignment.Description ?? string.Empty;
            SelectedAssignmentType = assignment.AssignmentType;
            MaxScore = assignment.MaxScore.ToString();
            TimeLimit = assignment.TimeLimitMinutes?.ToString() ?? string.Empty;
            IsEditMode = true;
            TitleText = "Редактирование задания";

            _ = LoadCoursesAsync().ContinueWith(async _ =>
            {
                SelectedCourse = Courses?.FirstOrDefault(c => c.Id == assignment.CourseId);
            });
        }

        public string TitleText
        {
            get => _titleText;
            set => this.RaiseAndSetIfChanged(ref _titleText, value);
        }

        public string AssignmentTitle
        {
            get => _assignmentTitle;
            set => this.RaiseAndSetIfChanged(ref _assignmentTitle, value);
        }

        public string Description
        {
            get => _description;
            set => this.RaiseAndSetIfChanged(ref _description, value);
        }

        public string SelectedAssignmentType
        {
            get => _selectedAssignmentType;
            set => this.RaiseAndSetIfChanged(ref _selectedAssignmentType, value);
        }

        public string MaxScore
        {
            get => _maxScore;
            set => this.RaiseAndSetIfChanged(ref _maxScore, value);
        }

        public string TimeLimit
        {
            get => _timeLimit;
            set => this.RaiseAndSetIfChanged(ref _timeLimit, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public Course SelectedCourse
        {
            get => _selectedCourse;
            set => this.RaiseAndSetIfChanged(ref _selectedCourse, value);
        }

        public ObservableCollection<Course> Courses
        {
            get => _courses;
            set => this.RaiseAndSetIfChanged(ref _courses, value);
        }

        public ObservableCollection<string> AssignmentTypes
        {
            get => _assignmentTypes;
            set => this.RaiseAndSetIfChanged(ref _assignmentTypes, value);
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set => this.RaiseAndSetIfChanged(ref _isEditMode, value);
        }

        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private async Task LoadCoursesAsync()
        {
            try
            {
                var courses = await client.GetCoursesAsync();
                Courses = new ObservableCollection<Course>(courses);
            }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
        }

        private async Task SaveAsync()
        {
            if (SelectedCourse == null) { ErrorMessage = "Выберите курс"; return; }
            if (string.IsNullOrWhiteSpace(AssignmentTitle)) { ErrorMessage = "Введите название задания"; return; }
            if (string.IsNullOrWhiteSpace(Description)) { ErrorMessage = "Введите описание задания"; return; }
            if (string.IsNullOrWhiteSpace(SelectedAssignmentType)) { ErrorMessage = "Выберите тип задания"; return; }

            if (!int.TryParse(MaxScore, out int maxScore) || maxScore <= 0)
            {
                ErrorMessage = "Максимальный балл должен быть положительным числом";
                return;
            }

            int? timeLimit = null;
            if (!string.IsNullOrWhiteSpace(TimeLimit))
            {
                if (!int.TryParse(TimeLimit, out int tl) || tl <= 0)
                {
                    ErrorMessage = "Время выполнения должно быть положительным числом";
                    return;
                }
                timeLimit = tl;
            }

            try
            {
                var assignment = new Assignment
                {
                    Id = _assignmentId ?? 0,
                    CourseId = SelectedCourse.Id,
                    Title = AssignmentTitle,
                    Description = Description,
                    AssignmentType = SelectedAssignmentType,
                    MaxScore = maxScore,
                    TimeLimitMinutes = timeLimit,
                    CreatedAt = DateTime.Now
                };

                if (IsEditMode && _assignmentId.HasValue) await client.UpdateAssignmentAsync(assignment);
                else await client.CreateAssignmentAsync(assignment);

                MainWindowViewModel.Instance.Uc = new LessonsPage();
            }
            catch (Exception ex) { ErrorMessage = $"Ошибка: {ex.Message}"; }
        }

        private void Cancel() => MainWindowViewModel.Instance.Uc = new LessonsPage();
    }
}