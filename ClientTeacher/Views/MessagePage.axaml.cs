using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using ClientTeacher.ViewModels;
using System.Threading.Tasks;

namespace ClientTeacher.Views;

public partial class MessagePage : UserControl
{
    public MessagePage()
    {
        InitializeComponent();
        var viewModel = new MessagePageViewModel();
        DataContext = viewModel;

        viewModel.MessagesUpdated += () =>
        {
            Dispatcher.UIThread.InvokeAsync(async () =>
            {
                await Task.Delay(50);
                var scrollViewer = this.FindControl<ScrollViewer>("ChatScrollViewer");
                scrollViewer?.ScrollToEnd();
            });
        };
    }

    private void OnKeyUp(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && !e.KeyModifiers.HasFlag(KeyModifiers.Shift))
        {
            if (DataContext is MessagePageViewModel viewModel &&
                viewModel.SendMessageCommand is System.Windows.Input.ICommand command)
            {
                if (command.CanExecute(null))
                {
                    command.Execute(null);
                }
            }
            e.Handled = true;
        }
    }
}