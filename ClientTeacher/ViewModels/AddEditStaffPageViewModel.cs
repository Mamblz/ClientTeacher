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
    public class AddEditStaffPageViewModel : ViewModelBase
    {
        private int? _userId;
        private string _fullName = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _newPassword = string.Empty;
        private Role _selectedRole;
        private bool _isActive = true;
        private string _titleText = "Добавление сотрудника";
        private string _errorMessage = string.Empty;
        private ObservableCollection<Role> _roles;
        private bool _isEditMode;

        public AddEditStaffPageViewModel()
        {
            Roles = new ObservableCollection<Role>();
            SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync);
            CancelCommand = ReactiveCommand.Create(Cancel);
            _ = LoadRolesAsync();
        }

        public AddEditStaffPageViewModel(User user) : this()
        {
            _userId = user.Id;
            FullName = user.FullName;
            Email = user.Email;
            IsActive = user.IsActive ?? true;
            IsEditMode = true;
            TitleText = "Редактирование сотрудника";

            _ = LoadRolesAsync().ContinueWith(async _ =>
            {
                SelectedRole = Roles?.FirstOrDefault(r => r.Id == user.RoleId);
            });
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

        public Role SelectedRole
        {
            get => _selectedRole;
            set => this.RaiseAndSetIfChanged(ref _selectedRole, value);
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

        public ObservableCollection<Role> Roles
        {
            get => _roles;
            set => this.RaiseAndSetIfChanged(ref _roles, value);
        }

        public bool IsEditMode
        {
            get => _isEditMode;
            set => this.RaiseAndSetIfChanged(ref _isEditMode, value);
        }

        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private async Task LoadRolesAsync()
        {
            try { var roles = await client.GetRolesAsync(); Roles = new ObservableCollection<Role>(roles.Where(r => r.Id != 3)); }
            catch (Exception ex) { Console.WriteLine($"Ошибка: {ex.Message}"); }
        }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(FullName)) { ErrorMessage = "Введите ФИО"; return; }
            if (string.IsNullOrWhiteSpace(Email)) { ErrorMessage = "Введите email"; return; }
            if (SelectedRole == null) { ErrorMessage = "Выберите роль"; return; }

            if (!IsEditMode && string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введите пароль";
                return;
            }

            try
            {
                var user = new User
                {
                    Id = _userId ?? 0,
                    FullName = FullName,
                    Email = Email,
                    RoleId = SelectedRole.Id,
                    IsActive = IsActive,
                    CreatedAt = DateTime.Now,
                    UpdatedAt = DateTime.Now
                };

                if (IsEditMode && _userId.HasValue)
                {
                    var existingUser = await client.GetUserByIdAsync(_userId.Value);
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

                MainWindowViewModel.Instance.Uc = new SettingsPage();
            }
            catch (Exception ex) { ErrorMessage = ex.Message.Contains("duplicate") ? "Email уже занят" : $"Ошибка: {ex.Message}"; }
        }

        private void Cancel() => MainWindowViewModel.Instance.Uc = new SettingsPage();
    }
}