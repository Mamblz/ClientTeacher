using ClientTeacher.Models;
using ClientTeacher.Views;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Threading.Tasks;
using BCrypt.Net;


namespace ClientTeacher.ViewModels
{
    public class AddEditStudentPageViewModel : ViewModelBase
    {
        private int? _studentId;
        private string _fullName = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _newPassword = string.Empty;
        private Group _selectedGroup;
        private bool _isActive = true;
        private string _titleText = "Добавление студента";
        private string _errorMessage = string.Empty;
        private ObservableCollection<Group> _groups;
        private bool _isEditMode;

        public AddEditStudentPageViewModel()
        {
            SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync);
            CancelCommand = ReactiveCommand.Create(Cancel);
            _ = LoadGroupsAsync();
        }

        public AddEditStudentPageViewModel(User student) : this()
        {
            _studentId = student.Id;
            FullName = student.FullName;
            Email = student.Email;
            IsActive = student.IsActive ?? true;
            IsEditMode = true;
            TitleText = "Редактирование студента";

            if (student.GroupId.HasValue)
            {
                _ = LoadGroupsAsync().ContinueWith(async _ =>
                {
                    SelectedGroup = Groups?.FirstOrDefault(g => g.Id == student.GroupId);
                });
            }
        }

        public string TitleText
        {
            get => _titleText;
            set => this.RaiseAndSetIfChanged(ref _titleText, value);
        }

        public string FullName
        {
            get => _fullName;
            set => this.RaiseAndSetIfChanged(ref _fullName, value);
        }

        public string Email
        {
            get => _email;
            set => this.RaiseAndSetIfChanged(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set => this.RaiseAndSetIfChanged(ref _password, value);
        }

        public string NewPassword
        {
            get => _newPassword;
            set => this.RaiseAndSetIfChanged(ref _newPassword, value);
        }

        public Group SelectedGroup
        {
            get => _selectedGroup;
            set => this.RaiseAndSetIfChanged(ref _selectedGroup, value);
        }

        public bool IsActive
        {
            get => _isActive;
            set => this.RaiseAndSetIfChanged(ref _isActive, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public ObservableCollection<Group> Groups
        {
            get => _groups;
            set => this.RaiseAndSetIfChanged(ref _groups, value);
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set => this.RaiseAndSetIfChanged(ref _isEditMode, value);
        }

        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private async Task LoadGroupsAsync()
        {
            try { var groups = await client.GetGroupsAsync(); Groups = new ObservableCollection<Group>(groups); }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(FullName)) { ErrorMessage = "Введите ФИО"; return; }
            if (string.IsNullOrWhiteSpace(Email)) { ErrorMessage = "Введите email"; return; }
            if (SelectedGroup == null) { ErrorMessage = "Выберите группу"; return; }

            if (!IsEditMode && string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введите пароль";
                return;
            }

            try
            {
                var user = new User
                {
                    Id = _studentId ?? 0,
                    FullName = FullName,
                    Email = Email,
                    RoleId = 3,
                    GroupId = SelectedGroup.Id,
                    IsActive = IsActive,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                if (IsEditMode && _studentId.HasValue)
                {
                    var existingUser = await client.GetUserByIdAsync(_studentId.Value);
                    if (existingUser != null)
                    {
                        user.PasswordHash = !string.IsNullOrWhiteSpace(NewPassword)
                            ? BCrypt.Net.BCrypt.HashPassword(NewPassword)
                            : existingUser.PasswordHash;
                    }
                    await client.UpdateUserAsync(user);
                }
                else
                {
                    user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(Password);
                    await client.CreateUserAsync(user);
                }

                MainWindowViewModel.Instance.Uc = new StudentsPage();
            }
            catch (Exception ex) { ErrorMessage = ex.Message.Contains("duplicate") ? "Email уже занят" : $"Ошибка: {ex.Message}"; }
        }

        private void Cancel() => MainWindowViewModel.Instance.Uc = new StudentsPage();
    }
}