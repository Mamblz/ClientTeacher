using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher.Views;

public partial class AddEditCoursePage : UserControl
{
    public AddEditCoursePage()
    {
        InitializeComponent();
        DataContext = new AddEditCoursePageViewModel();
    }
}