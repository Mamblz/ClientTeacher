using ReactiveUI;
using ClientTeacher.Services;

namespace ClientTeacher.ViewModels
{
    public class ViewModelBase : ReactiveObject
    {
        protected RestClient client = new RestClient("https://localhost:7113");
    }
}