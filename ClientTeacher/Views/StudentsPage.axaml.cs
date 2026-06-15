using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher.Views;

public partial class StudentsPage : UserControl
{
    public StudentsPage()
    {
        InitializeComponent();
        DataContext = new StudentsPageViewModel();
    }
}