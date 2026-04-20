using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using exam.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Linq;

namespace exam.ViewModels
{
    public partial class CreateOrEditViewModel : ViewModelBase
    {
        [ObservableProperty]
        private Book _book;

        [ObservableProperty]
        private ObservableCollection<Genre> _genres;

        [ObservableProperty]
        private Genre _selectedGenre;

        [ObservableProperty]
        private string _windowTitle = "Добавление книги";


        private bool _isEdit = false;

        public CreateOrEditViewModel(int bookId)
        {
            LoadData();
            var bookFromDb = db.Books
                .Include(x => x.IdGenreNavigation)
                .FirstOrDefault(x => x.Id == bookId);

            if (bookFromDb != null)
            {
                Book = bookFromDb;
                SelectedGenre = Book.IdGenreNavigation;
                _isEdit = true;
                WindowTitle = "Редактирование книги";
            }

            if (string.IsNullOrEmpty(Book.CoverUrl))
            {
                Book.CoverUrl = string.Empty;
            }
        }

        public CreateOrEditViewModel()
        {
            LoadData();
            Book = new Book();
            Book.CoverUrl = string.Empty; 
            _isEdit = false;
            WindowTitle = "Добавление новой книги";
        }

        private void LoadData()
        {
            Genres = new ObservableCollection<Genre>(db.Genres.ToList());
        }



        partial void OnSelectedGenreChanged(Genre value)
        {
            if (value != null && Book != null)
            {
                Book.IdGenre = value.Id;
            }
        }

        [RelayCommand]
        private void SaveButton()
        {
            // Устанавливаем выбранный жанр
            if (SelectedGenre != null)
            {
                Book.IdGenre = SelectedGenre.Id;
            }

            // Валидация
            if (string.IsNullOrWhiteSpace(Book.Title))
            {
                ShowError("Введите название книги");
                return;
            }

            if (string.IsNullOrWhiteSpace(Book.Author))
            {
                ShowError("Введите автора книги");
                return;
            }

            if (Book.Price <= 0)
            {
                ShowError("Цена должна быть больше 0");
                return;
            }

            if (Book.CountShop < 0)
            {
                ShowError("Количество в магазине не может быть отрицательным");
                return;
            }

            if (Book.CountStock < 0)
            {
                ShowError("Количество на складе не может быть отрицательным");
                return;
            }

            if (SelectedGenre == null)
            {
                ShowError("Выберите жанр");
                return;
            }

            if (!_isEdit)
            {
                Create();
            }
            else
            {
                Update();
            }

            db.SaveChanges();

            // Возвращаемся к списку книг
            MainWindowViewModel.Instance.CurrentViewModel = new MainScreenAdminViewModel(currentUser);
        }

        private void Create()
        {
            db.Books.Add(Book);
        }

        private void Update()
        {
            var existingBook = db.Books.Find(Book.Id);
            if (existingBook != null)
            {
                existingBook.Title = Book.Title;
                existingBook.Description = Book.Description;
                existingBook.Author = Book.Author;
                existingBook.Price = Book.Price;
                existingBook.CountShop = Book.CountShop;
                existingBook.CountStock = Book.CountStock;
                existingBook.IdGenre = Book.IdGenre;
                existingBook.CoverUrl = Book.CoverUrl;
                db.Books.Update(existingBook);
            }
        }

        private void ShowError(string message)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка: {message}");
            // TODO: Добавить нормальное отображение ошибок
        }

        [RelayCommand]
        private void CancelButton()
        {
            // Отмена и возврат к списку
            MainWindowViewModel.Instance.CurrentViewModel = new MainScreenAdminViewModel(currentUser);
        }
    }
}