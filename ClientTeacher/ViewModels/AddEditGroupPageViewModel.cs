using ReactiveUI;
using System;
using System.Reactive;
using System.Threading.Tasks;
using ClientTeacher.Models;

namespace ClientTeacher.ViewModels
{
    public class AddEditGroupPageViewModel : ViewModelBase
    {
        private int? _groupId;
        private string _groupName = string.Empty;
        private string _groupDescription = string.Empty;
        private string _titleText = "Создание группы";
        private string _errorMessage = string.Empty;

        public AddEditGroupPageViewModel()
        {
            SaveCommand = ReactiveCommand.CreateFromTask(SaveAsync);
            CancelCommand = ReactiveCommand.Create(Cancel);
        }

        public AddEditGroupPageViewModel(Group group) : this()
        {
            _groupId = group.Id;
            GroupName = group.Name;
            GroupDescription = group.Description ?? string.Empty;
            TitleText = "Редактирование группы";
        }

        public string TitleText
        {
            get => _titleText;
            set => this.RaiseAndSetIfChanged(ref _titleText, value);
        }

        public string GroupName
        {
            get => _groupName;
            set => this.RaiseAndSetIfChanged(ref _groupName, value);
        }

        public string GroupDescription
        {
            get => _groupDescription;
            set => this.RaiseAndSetIfChanged(ref _groupDescription, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public ReactiveCommand<Unit, Unit> SaveCommand { get; }
        public ReactiveCommand<Unit, Unit> CancelCommand { get; }

        private async Task SaveAsync()
        {
            if (string.IsNullOrWhiteSpace(GroupName))
            {
                ErrorMessage = "Введите название группы";
                return;
            }
            if (string.IsNullOrWhiteSpace(GroupDescription))
            {
                ErrorMessage = "Введите описание группы";
                return;
            }

            try
            {
                var group = new Group
                {
                    Id = _groupId ?? 0,
                    Name = GroupName,
                    Description = GroupDescription,
                    CreatedAt = DateTime.Now
                };

                if (_groupId.HasValue) await client.UpdateGroupAsync(group);
                else await client.CreateGroupAsync(group);

                MainWindowViewModel.Instance.Uc = new CoursePage();
            }
            catch (Exception ex) { ErrorMessage = $"Ошибка: {ex.Message}"; }
        }

        private void Cancel() => MainWindowViewModel.Instance.Uc = new CoursePage();
    }
}