using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel;

namespace exam.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        public static MainWindowViewModel Instance { get; set; }

        [ObservableProperty]
        ViewModelBase currentViewModel = new AuthViewModel();

        public MainWindowViewModel()
        {
            Instance = this;
        }
    }
}
