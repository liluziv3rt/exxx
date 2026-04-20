using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam.ViewModels
{
    public partial class AuthViewModel : ViewModelBase
    {
        [ObservableProperty]
        private string _login;

        [ObservableProperty]
        private string _password;

        [ObservableProperty]
        private string _message;

        [RelayCommand]
        private void Enter()
        {
            currentUser = db.Users.Include(x => x.IdRoleNavigation).FirstOrDefault(x => x.Name == Login && x.Password == Password);

            if (currentUser == null)
            {
                Message = "unknown user";
                return;
            }
            if (currentUser.IdRoleNavigation.Id == 2)
            {
                MainWindowViewModel.Instance.CurrentViewModel = new MainScreenAdminViewModel(currentUser);
            }
            else MainWindowViewModel.Instance.CurrentViewModel = new MainScreenViewModel(currentUser);
        }

    }
}
