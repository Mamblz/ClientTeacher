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
    public class AddEditLessonPageViewModel : ViewModelBase
    {
        private int? _lessonId;
        private int? _moduleId;
        private Course _selectedCourse;
        private Module _selectedModule;
        private string _lessonTitle = string.Empty;
        private string _selectedContentType = "text";
        private string _content = string.Empty;
        private string _videoUrl = string.Empty;
        private string _orderIndex = "1";
        private string _titleText = "Добавление урока";
        private string _errorMessage = string.Empty;
        private ObservableCollection<Course> _courses;
        private ObservableCollection<Module> _modules;
        private ObservableCollection<string> _contentTypes;
        private bool _isEditMode;
        private bool _isModuleEnabled;

        public AddEditLessonPageViewModel()
        {
            ContentTypes = new ObservableCollection<string> { "text", "video", "code" };
            SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync);
            CancelCommand = ReactiveCommand.Create(Cancel);

            this.WhenAnyValue(x => x.SelectedCourse).Subscribe(async _ => await LoadModulesAsync());

            _ = LoadCoursesAsync();
        }

        public AddEditLessonPageViewModel(Lesson lesson, int? moduleId, int? courseId) : this()
        {
            _lessonId = lesson.Id;
            _moduleId = moduleId;
            LessonTitle = lesson.Title;
            SelectedContentType = lesson.ContentType ?? "text";
            Content = lesson.Content ?? string.Empty;
            VideoUrl = lesson.VideoUrl ?? string.Empty;
            OrderIndex = lesson.OrderIndex.ToString();
            IsEditMode = true;
            TitleText = "Редактирование урока";
            IsModuleEnabled = true;

            _ = LoadCoursesAsync().ContinueWith(async _ =>
            {
                if (courseId.HasValue)
                {
                    SelectedCourse = Courses?.FirstOrDefault(c => c.Id == courseId);
                }
                if (moduleId.HasValue)
                {
                    await LoadModulesAsync();
                    SelectedModule = Modules?.FirstOrDefault(m => m.Id == moduleId);
                }
            });
        }

        public string TitleText
        {
            get => _titleText;
            set => this.RaiseAndSetIfChanged(ref _titleText, value);
        }

        public string LessonTitle
        {
            get => _lessonTitle;
            set => this.RaiseAndSetIfChanged(ref _lessonTitle, value);
        }

        public string SelectedContentType
        {
            get => _selectedContentType;
            set => this.RaiseAndSetIfChanged(ref _selectedContentType, value);
        }

        public string Content
        {
            get => _content;
            set => this.RaiseAndSetIfChanged(ref _content, value);
        }

        public string VideoUrl
        {
            get => _videoUrl;
            set => this.RaiseAndSetIfChanged(ref _videoUrl, value);
        }

        public string OrderIndex
        {
            get => _orderIndex;
            set => this.RaiseAndSetIfChanged(ref _orderIndex, value);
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

        public Module SelectedModule
        {
            get => _selectedModule;
            set => this.RaiseAndSetIfChanged(ref _selectedModule, value);
        }

        public ObservableCollection<Course> Courses
        {
            get => _courses;
            set => this.RaiseAndSetIfChanged(ref _courses, value);
        }

        public ObservableCollection<Module> Modules
        {
            get => _modules;
            set => this.RaiseAndSetIfChanged(ref _modules, value);
        }

        public ObservableCollection<string> ContentTypes
        {
            get => _contentTypes;
            set => this.RaiseAndSetIfChanged(ref _contentTypes, value);
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set => this.RaiseAndSetIfChanged(ref _isEditMode, value);
        }

        public bool IsModuleEnabled
        {
            get => _isModuleEnabled;
            set => this.RaiseAndSetIfChanged(ref _isModuleEnabled, value);
        }

        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private async Task LoadCoursesAsync()
        {
            try { var courses = await client.GetCoursesAsync(); Courses = new ObservableCollection<Course>(courses); }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
        }

        private async Task LoadModulesAsync()
        {
            if (SelectedCourse == null) return;
            try { var modules = await client.GetModulesByCourseIdAsync(SelectedCourse.Id); Modules = new ObservableCollection<Module>(modules); IsModuleEnabled = true; }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); Modules = new ObservableCollection<Module>(); }
        }

        private async Task SaveAsync()
        {
            if (SelectedCourse == null) { ErrorMessage = "Выберите курс"; return; }
            if (SelectedModule == null) { ErrorMessage = "Выберите модуль"; return; }
            if (string.IsNullOrWhiteSpace(LessonTitle)) { ErrorMessage = "Введите название урока"; return; }
            if (string.IsNullOrWhiteSpace(Content)) { ErrorMessage = "Введите содержание урока"; return; }

            if (SelectedContentType == "video" && string.IsNullOrWhiteSpace(VideoUrl))
            {
                ErrorMessage = "Введите ссылку на видео";
                return;
            }

            if (!int.TryParse(OrderIndex, out int orderIndex))
            {
                ErrorMessage = "Порядковый номер должен быть числом";
                return;
            }

            try
            {
                var lesson = new Lesson
                {
                    Id = _lessonId ?? 0,
                    ModuleId = SelectedModule.Id,
                    Title = LessonTitle,
                    ContentType = SelectedContentType,
                    Content = Content,
                    VideoUrl = SelectedContentType == "video" ? VideoUrl : null,
                    OrderIndex = orderIndex,
                    CreatedAt = DateTime.Now
                };

                if (IsEditMode && _lessonId.HasValue) await client.UpdateLessonAsync(lesson);
                else await client.CreateLessonAsync(lesson);

                MainWindowViewModel.Instance.Uc = new LessonsPage();
            }
            catch (Exception ex) { ErrorMessage = $"Ошибка: {ex.Message}"; }
        }

        private void Cancel() => MainWindowViewModel.Instance.Uc = new LessonsPage();
    }
}