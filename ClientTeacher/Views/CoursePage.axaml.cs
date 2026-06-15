using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher;

public partial class CoursePage : UserControl
{
    public CoursePage()
    {
        InitializeComponent();
        DataContext = new CoursePageViewModel();
    }
}