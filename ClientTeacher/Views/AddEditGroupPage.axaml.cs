using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using ClientTeacher.ViewModels;

namespace ClientTeacher.Views;

public partial class AddEditGroupPage : UserControl
{
    public AddEditGroupPage()
    {
        InitializeComponent();
        DataContext = new AddEditGroupPageViewModel();
    }
}