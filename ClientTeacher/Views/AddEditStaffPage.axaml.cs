using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;
using ClientTeacher.Views;

namespace ClientTeacher.Views;

public partial class AddEditStaffPage : UserControl
{
    public AddEditStaffPage()
    {
        InitializeComponent();
        DataContext = new AddEditStaffPageViewModel();
    }
}