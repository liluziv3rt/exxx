using CommunityToolkit.Mvvm.ComponentModel;
using exam.Models;

namespace exam.ViewModels
{
    public abstract class ViewModelBase : ObservableObject
    {
        public static PostgresContext db = new PostgresContext();
        public User currentUser;
    }
}
