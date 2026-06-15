using ClientTeacher.Models;
using ClientTeacher.Views;
using ReactiveUI;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Threading.Tasks;

namespace ClientTeacher.ViewModels
{
    public class MessagePageViewModel : ViewModelBase
    {
        private string _userInfo;
        private string _currentDate;
        private string _searchText = string.Empty;
        private ChatItem _selectedChat;
        private ObservableCollection<ChatItem> _chats;
        private ObservableCollection<ChatItem> _filteredChats;
        private ObservableCollection<MessageItem> _messages;
        private string _newMessage = string.Empty;
        private bool _isLoading;

        private System.Timers.Timer _pollingTimer;
        private bool _isPollingActive;

        public event Action MessagesUpdated;

        public bool IsAdmin
        {
            get
            {
                var user = MainWindowViewModel.CurrentUser;
                return user?.Role?.Name == "admin";
            }
        }

        public MessagePageViewModel()
        {
            LogoutCommand = ReactiveCommand.Create(Logout);
            NavigateToDashboardCommand = ReactiveCommand.Create(NavigateToDashboard);
            NavigateToCoursesCommand = ReactiveCommand.Create(NavigateToCourses);
            NavigateToStudentsCommand = ReactiveCommand.Create(NavigateToStudents);
            NavigateToLessonsCommand = ReactiveCommand.Create(NavigateToLessons);
            NavigateToMessagesCommand = ReactiveCommand.Create(NavigateToMessages);
            NavigateToSettingsCommand = ReactiveCommand.Create(NavigateToSettings);

            SendMessageCommand = ReactiveCommand.CreateFromTask(SendMessageAsync);
            SelectChatCommand = ReactiveCommand.Create<ChatItem>(SelectChat);
            BackToChatsCommand = ReactiveCommand.Create(BackToChats);

            this.WhenAnyValue(x => x.SearchText).Subscribe(_ => FilterChats());
            this.WhenAnyValue(x => x.SelectedChat).Subscribe(async _ => await LoadMessagesAsync());

            _ = LoadDataAsync();
        }

        #region Properties
        public string UserInfo { get => _userInfo; set => this.RaiseAndSetIfChanged(ref _userInfo, value); }
        public string CurrentDate { get => _currentDate; set => this.RaiseAndSetIfChanged(ref _currentDate, value); }
        public string SearchText { get => _searchText; set => this.RaiseAndSetIfChanged(ref _searchText, value); }
        public bool IsLoading { get => _isLoading; set => this.RaiseAndSetIfChanged(ref _isLoading, value); }
        public string NewMessage { get => _newMessage; set => this.RaiseAndSetIfChanged(ref _newMessage, value); }

        public ChatItem SelectedChat
        {
            get => _selectedChat;
            set => this.RaiseAndSetIfChanged(ref _selectedChat, value);
        }

        public ObservableCollection<ChatItem> FilteredChats
        {
            get => _filteredChats;
            set => this.RaiseAndSetIfChanged(ref _filteredChats, value);
        }

        public ObservableCollection<MessageItem> Messages
        {
            get => _messages;
            set => this.RaiseAndSetIfChanged(ref _messages, value);
        }
        #endregion

        #region Commands
        public ReactiveCommand<Unit, Unit> LogoutCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToDashboardCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToCoursesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToStudentsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToLessonsCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToMessagesCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToSettingsCommand { get; }
        public ReactiveCommand<Unit, Unit> SendMessageCommand { get; }
        public ReactiveCommand<ChatItem, Unit> SelectChatCommand { get; }
        public ReactiveCommand<Unit, Unit> BackToChatsCommand { get; }
        #endregion

        private void NavigateToDashboard() => MainWindowViewModel.Instance.Uc = new MainPage();
        private void NavigateToCourses() => MainWindowViewModel.Instance.Uc = new CoursePage();
        private void NavigateToStudents() => MainWindowViewModel.Instance.Uc = new StudentsPage();
        private void NavigateToLessons() => MainWindowViewModel.Instance.Uc = new LessonsPage();
        private void NavigateToMessages() => MainWindowViewModel.Instance.Uc = new MessagePage();
        private void NavigateToSettings() => MainWindowViewModel.Instance.Uc = new SettingsPage();

        private void SelectChat(ChatItem chat)
        {
            if (chat == null) return;

            if (_chats != null)
            {
                foreach (var c in _chats)
                {
                    c.IsSelected = false;
                }
            }

            chat.IsSelected = true;
            SelectedChat = chat;

            Messages = new ObservableCollection<MessageItem>();

            StartPolling();
        }

        private void BackToChats()
        {
            SelectedChat = null;
            StopPolling();
            _ = LoadDataAsync();
        }

        private void StartPolling()
        {
            StopPolling();
            _isPollingActive = true;

            _pollingTimer = new System.Timers.Timer(5000);
            _pollingTimer.Elapsed += (s, e) =>
            {
                if (!_isPollingActive || SelectedChat == null) return;

                RxApp.MainThreadScheduler.ScheduleAsync((scheduler, ct) =>
                {
                    if (SelectedChat != null)
                    {
                        _ = LoadMessagesAsync();
                    }
                    return Task.CompletedTask;
                });
            };
            _pollingTimer.AutoReset = true;
            _pollingTimer.Start();
        }

        private void StopPolling()
        {
            _isPollingActive = false;
            _pollingTimer?.Stop();
            _pollingTimer?.Dispose();
            _pollingTimer = null;
        }

        private async Task LoadDataAsync()
        {
            IsLoading = true;
            try
            {
                var currentUser = MainWindowViewModel.CurrentUser;
                UserInfo = currentUser != null ? $"{currentUser.FullName} ({currentUser.Role?.Name ?? "пользователь"})" : "Гость";
                CurrentDate = DateTime.Now.ToString("dd MMMM yyyy, HH:mm");

                var users = await client.GetUsersAsync();
                var currentUserId = currentUser?.Id ?? 0;

                var otherUsers = users.Where(u => u.Id != currentUserId).ToList();

                var chats = new ObservableCollection<ChatItem>();
                foreach (var user in otherUsers)
                {
                    var messages = await client.GetConversationAsync(currentUserId, user.Id);
                    var lastMessage = messages.OrderByDescending(m => m.CreatedAt).FirstOrDefault();

                    int unreadCount = messages.Count(m => (m.IsRead == false || m.IsRead == null) && m.RecipientId == currentUserId);

                    chats.Add(new ChatItem
                    {
                        UserId = user.Id,
                        Name = user.FullName,
                        Initials = GetInitials(user.FullName),
                        Role = user.Role?.Name ?? "Пользователь",
                        AvatarColor = GetAvatarColor(user.Id),
                        LastMessage = lastMessage?.Message1 ?? "Нет сообщений",
                        LastMessageTime = lastMessage?.CreatedAt?.ToString("HH:mm") ?? "",
                        UnreadCount = unreadCount,
                        IsSelected = false
                    });
                }

                _chats = chats;
                FilterChats();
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

        private void FilterChats()
        {
            if (_chats == null) return;

            var filtered = string.IsNullOrWhiteSpace(SearchText)
                ? _chats
                : new ObservableCollection<ChatItem>(_chats.Where(c =>
                    c.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                    c.Role.Contains(SearchText, StringComparison.OrdinalIgnoreCase)));

            FilteredChats = filtered;
        }

        private async Task LoadMessagesAsync()
        {
            if (SelectedChat == null) return;

            try
            {
                var currentUser = MainWindowViewModel.CurrentUser;
                var dbMessages = await client.GetConversationAsync(currentUser?.Id ?? 0, SelectedChat.UserId);

                if (Messages == null) Messages = new ObservableCollection<MessageItem>();

                bool addedNew = false;

                if (dbMessages.Count > Messages.Count)
                {
                    var newMsgs = dbMessages.Skip(Messages.Count).ToList();
                    foreach (var msg in newMsgs)
                    {
                        var isCurrentUser = msg.SenderId == currentUser?.Id;
                        Messages.Add(new MessageItem
                        {
                            Text = msg.Message1 ?? "",
                            Time = msg.CreatedAt?.ToString("HH:mm") ?? "",
                            Alignment = isCurrentUser ? "Right" : "Left",
                            BubbleColor = isCurrentUser ? "#6366F1" : "#F1F5F9",
                            TextColor = isCurrentUser ? "White" : "#1E293B",
                            CornerRadius = isCurrentUser ? "16 16 4 16" : "16 16 16 4"
                        });

                        if ((msg.IsRead == false || msg.IsRead == null) && msg.RecipientId == currentUser?.Id)
                        {
                            await client.MarkMessageAsReadAsync(msg.Id);
                        }
                    }
                    addedNew = true;
                }

                var lastMsg = dbMessages.OrderByDescending(m => m.CreatedAt).FirstOrDefault();
                if (lastMsg != null)
                {
                    SelectedChat.LastMessage = lastMsg.Message1 ?? "";
                    SelectedChat.LastMessageTime = lastMsg.CreatedAt?.ToString("HH:mm") ?? "";
                }
                SelectedChat.UnreadCount = 0;

                var chatToUpdate = _chats?.FirstOrDefault(c => c.UserId == SelectedChat.UserId);
                if (chatToUpdate != null)
                {
                    chatToUpdate.UnreadCount = 0;
                    if (lastMsg != null)
                    {
                        chatToUpdate.LastMessage = lastMsg.Message1 ?? "";
                        chatToUpdate.LastMessageTime = lastMsg.CreatedAt?.ToString("HH:mm") ?? "";
                    }
                }
                FilterChats();

                if (addedNew)
                {
                    MessagesUpdated?.Invoke();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки сообщений: {ex.Message}");
            }
        }

        private async Task SendMessageAsync()
        {
            if (string.IsNullOrWhiteSpace(NewMessage) || SelectedChat == null) return;

            var currentUser = MainWindowViewModel.CurrentUser;
            var textToSend = NewMessage;
            NewMessage = string.Empty;

            var message = new Message
            {
                SenderId = currentUser?.Id ?? 0,
                RecipientId = SelectedChat.UserId,
                Message1 = textToSend,
                CreatedAt = DateTime.Now,
                IsRead = false
            };

            await client.CreateMessageAsync(message);

            Messages.Add(new MessageItem
            {
                Text = textToSend,
                Time = DateTime.Now.ToString("HH:mm"),
                Alignment = "Right",
                BubbleColor = "#6366F1",
                TextColor = "White",
                CornerRadius = "16 16 4 16"
            });

            SelectedChat.LastMessage = textToSend;
            SelectedChat.LastMessageTime = DateTime.Now.ToString("HH:mm");

            MessagesUpdated?.Invoke();
        }

        private string GetInitials(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName)) return "??";
            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[1][0]}".ToUpper();
            return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
        }

        private string GetAvatarColor(int id)
        {
            var colors = new[] { "#6366F1", "#10B981", "#F59E0B", "#EF4444", "#8B5CF6", "#EC4899", "#14B8A6" };
            return colors[id % colors.Length];
        }

        private void Logout() => MainWindowViewModel.Instance.Uc = new AuthPage();
    }

    public class ChatItem : ReactiveObject
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Initials { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string AvatarColor { get; set; } = string.Empty;

        private string _lastMessage = string.Empty;
        public string LastMessage { get => _lastMessage; set => this.RaiseAndSetIfChanged(ref _lastMessage, value); }

        private string _lastMessageTime = string.Empty;
        public string LastMessageTime { get => _lastMessageTime; set => this.RaiseAndSetIfChanged(ref _lastMessageTime, value); }

        private int _unreadCount;
        public int UnreadCount { get => _unreadCount; set => this.RaiseAndSetIfChanged(ref _unreadCount, value); }

        private bool _isSelected;
        public bool IsSelected { get => _isSelected; set => this.RaiseAndSetIfChanged(ref _isSelected, value); }
    }

    public class MessageItem
    {
        public string Text { get; set; } = string.Empty;
        public string Time { get; set; } = string.Empty;
        public string Alignment { get; set; } = "Left";
        public string BubbleColor { get; set; } = "#F1F5F9";
        public string TextColor { get; set; } = "#1E293B";
        public string CornerRadius { get; set; } = "16 16 16 4";
    }
}