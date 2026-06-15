using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher.Views;

public partial class SettingsPage : UserControl
{
    public SettingsPage()
    {
        InitializeComponent();
        DataContext = new SettingsPageViewModel();
    }
}