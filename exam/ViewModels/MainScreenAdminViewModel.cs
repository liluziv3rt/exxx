using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using exam.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Reflection.Metadata.BlobBuilder;

namespace exam.ViewModels
{
    public partial class MainScreenAdminViewModel : ViewModelBase
    {
        [ObservableProperty]
        private ObservableCollection<Book> _books = new();

        [ObservableProperty]
        private string _search = "";

        [ObservableProperty]
        private string _selectedSort = "По возрастанию";

        [ObservableProperty]
        private ObservableCollection<string> _selectedSorts = new() { "По возрастанию", "По убыванию" };

        [ObservableProperty]
        private Book _selectedBook; 

        public MainScreenAdminViewModel(User user)
        {
            LoadBooks();
        }

        public void LoadBooks()
        {
            var query = db.Books
                .Include(x => x.IdGenreNavigation)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(Search))
            {
                query = query.Where(x => x.Title.Contains(Search) || x.Description.Contains(Search));
            }

            Books = new ObservableCollection<Book>(SelectedSort == "По возрастанию"
                ? query.OrderBy(x => x.Author)
                : query.OrderByDescending(x => x.Author));
        }

        partial void OnSearchChanged(string value)
        {
            LoadBooks();
        }

        partial void OnSelectedSortChanged(string value)
        {
            LoadBooks();
        }

        [RelayCommand]
        private void SortAscending()
        {
            SelectedSort = "По возрастанию";
        }

        [RelayCommand]
        private void SortDescending()
        {
            SelectedSort = "По убыванию";
        }

        [RelayCommand]
        private void toAuth()
        {
            currentUser = null;
            MainWindowViewModel.Instance.CurrentViewModel = new AuthViewModel();
        }

        [RelayCommand]
        private void toEdit(int id)
        {
            MainWindowViewModel.Instance.CurrentViewModel = new CreateOrEditViewModel(id);
        }

        [RelayCommand]
        private void toCreate()
        {
            MainWindowViewModel.Instance.CurrentViewModel = new CreateOrEditViewModel();
        }

    }
}
