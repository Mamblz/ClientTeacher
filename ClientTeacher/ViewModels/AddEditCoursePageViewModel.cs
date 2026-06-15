using ReactiveUI;
using System;
using System.Reactive;
using System.Threading.Tasks;
using ClientTeacher.Models;
using ClientTeacher.Views;

namespace ClientTeacher.ViewModels
{
    public class AddEditCoursePageViewModel : ViewModelBase
    {
        private int? _courseId;
        private string _courseTitle = string.Empty;
        private string _courseDescription = string.Empty;
        private bool _isPublished;
        private string _titleText = "Создание курса";
        private string _errorMessage = string.Empty;

        public AddEditCoursePageViewModel()
        {
            SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync);
            CancelCommand = ReactiveCommand.Create(Cancel);
        }

        public AddEditCoursePageViewModel(Course course) : this()
        {
            _courseId = course.Id;
            CourseTitle = course.Title;
            CourseDescription = course.Description ?? string.Empty;
            IsPublished = course.IsPublished ?? false;
            TitleText = "Редактирование курса";
        }

        public string TitleText { get => _titleText; set => this.RaiseAndSetIfChanged(ref _titleText, value); }
        public string CourseTitle { get => _courseTitle; set => this.RaiseAndSetIfChanged(ref _courseTitle, value); }
        public string CourseDescription { get => _courseDescription; set => this.RaiseAndSetIfChanged(ref _courseDescription, value); }
        public bool IsPublished { get => _isPublished; set => this.RaiseAndSetIfChanged(ref _isPublished, value); }
        public string ErrorMessage { get => _errorMessage; set => this.RaiseAndSetIfChanged(ref _errorMessage, value); }

        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(CourseTitle))
            {
                ErrorMessage = "Введите название курса";
                return;
            }
            if (string.IsNullOrWhiteSpace(CourseDescription))
            {
                ErrorMessage = "Введите описание курса";
                return;
            }

            try
            {
                var course = new Course
                {
                    Id = _courseId ?? 0,
                    Title = CourseTitle,
                    Description = CourseDescription,
                    IsPublished = IsPublished,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                if (_courseId.HasValue) await client.UpdateCourseAsync(course);
                else await client.CreateCourseAsync(course);

                MainWindowViewModel.Instance.Uc = new CoursePage();
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка: {ex.Message}";
            }
        }

        private void Cancel() => MainWindowViewModel.Instance.Uc = new CoursePage();
    }
}