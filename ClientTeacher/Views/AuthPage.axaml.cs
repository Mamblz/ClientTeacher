using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher;

public partial class AuthPage : UserControl
{
    public AuthPage()
    {
        InitializeComponent();
        DataContext = new AuthPageViewModel();
    }
}