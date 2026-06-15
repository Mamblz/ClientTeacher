using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher.Views;

public partial class LessonsPage : UserControl
{
    public LessonsPage()
    {
        InitializeComponent();
        DataContext = new LessonsPageViewModel();
    }
}