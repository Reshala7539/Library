using Library.Model;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;

namespace Library
{
    public partial class EditBook : Window
    {
        private LibraryEntities _context = new LibraryEntities();
        private Books _book;
        private readonly MainWindow _mainWindow;

        public EditBook(Books book, MainWindow owner = null)
        {
            InitializeComponent();
            _mainWindow = owner;

            statusCombo.ItemsSource = _context.Statuses.ToList();

            if (book == null)
            {
                _book = new Books();
                DeleteButton.Visibility = Visibility.Collapsed;
                Title = "Добавление книги";
            }
            else
            {
                _book = _context.Books
                    .Include(b => b.Authors)
                    .Include(b => b.Genres)
                    .Include(b => b.Statuses)
                    .FirstOrDefault(b => b.Id == book.Id);

                nameTxt.Text = _book.Name;
                authorTxt.Text = _book.Authors?.Name;
                yearTxt.Text = _book.Publicated?.Year.ToString();
                genreTxt.Text = _book.Genres?.Name;
                statusCombo.SelectedItem =
                    _context.Statuses.FirstOrDefault(s => s.Id == _book.StatusId);
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameTxt.Text) ||
                string.IsNullOrWhiteSpace(authorTxt.Text) ||
                string.IsNullOrWhiteSpace(yearTxt.Text) ||
                string.IsNullOrWhiteSpace(genreTxt.Text) ||
                statusCombo.SelectedItem == null)
            {
                MessageBox.Show("Все поля обязательны для заполнения");
                return;
            }

            if (!int.TryParse(yearTxt.Text, out int year))
            {
                MessageBox.Show("Год должен быть числом");
                return;
            }

            string authorName = authorTxt.Text.Trim();
            var author = _context.Authors.FirstOrDefault(a => a.Name == authorName);
            if (author == null)
            {
                author = new Authors { Name = authorName };
                _context.Authors.Add(author);
                _context.SaveChanges();
            }

            string genreName = genreTxt.Text.Trim();
            var genre = _context.Genres.FirstOrDefault(g => g.Name == genreName);
            if (genre == null)
            {
                genre = new Genres { Name = genreName };
                _context.Genres.Add(genre);
                _context.SaveChanges();
            }

            var status = statusCombo.SelectedItem as Statuses;

            _book.Name = nameTxt.Text.Trim();
            _book.AuthorId = author.Id;
            _book.GenreId = genre.Id;
            _book.StatusId = status.Id;
            _book.Publicated = new DateTime(year, 1, 1);

            if (_book.Id == 0)
                _context.Books.Add(_book);

            _context.SaveChanges();

            DialogResult = true;
            _mainWindow?.RefreshBookList();
            Close();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить книгу?", "Подтверждение",
                MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                _context.Books.Remove(_book);
                _context.SaveChanges();

                DialogResult = true;
                _mainWindow?.RefreshBookList();
                Close();
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
