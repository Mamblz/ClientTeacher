using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher.Views;

public partial class AddEditExercisePage : UserControl
{
    public AddEditExercisePage()
    {
        InitializeComponent();
        DataContext = new AddEditExercisePageViewModel();
    }
}