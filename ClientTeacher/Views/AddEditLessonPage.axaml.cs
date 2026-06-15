using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher.Views;

public partial class AddEditLessonPage : UserControl
{
    public AddEditLessonPage()
    {
        InitializeComponent();
        DataContext = new AddEditLessonPageViewModel();
    }
}