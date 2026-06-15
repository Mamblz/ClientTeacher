using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher.Views;

public partial class AddEditStudentPage : UserControl
{
    public AddEditStudentPage()
    {
        InitializeComponent();
        DataContext = new AddEditStudentPageViewModel();
    }
}