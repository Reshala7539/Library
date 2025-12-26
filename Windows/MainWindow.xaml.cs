using Library.Model;
using System;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Library
{
    public partial class MainWindow : Window
    {
        private LibraryEntities _context = new LibraryEntities();
        private ObservableCollection<Books> _books = new ObservableCollection<Books>();
        private bool _isDark = true;

        public MainWindow()
        {
            InitializeComponent();
            booksGrid.ItemsSource = _books;

            LoadStatuses();
            LoadBooks();
        }

        private void LoadStatuses()
        {
            var statuses = _context.Statuses.ToList();
            statuses.Insert(0, new Statuses { Id = 0, Name = "Все" });
            statusFilter.ItemsSource = statuses;
            statusFilter.SelectedIndex = 0;
        }

        private void LoadBooks(string name = null, string author = null, int? year = null, int? statusId = null)
        {
            _books.Clear();

            var query = _context.Books
                .Include(b => b.Authors)
                .Include(b => b.Genres)
                .Include(b => b.Statuses)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(b => b.Name.Contains(name));

            if (!string.IsNullOrWhiteSpace(author))
                query = query.Where(b => b.Authors.Name.Contains(author));

            if (year.HasValue)
                query = query.Where(b => b.Publicated.Value.Year == year.Value);

            if (statusId.HasValue && statusId.Value != 0)
                query = query.Where(b => b.StatusId == statusId.Value);

            foreach (var book in query.ToList())
                _books.Add(book);
        }

        private void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            int? year = int.TryParse(yearFilter.Text, out int y) ? (int?)y : null;
            var status = statusFilter.SelectedItem as Statuses;

            LoadBooks(
                nameFilter.Text,
                authorFilter.Text,
                year,
                status?.Id
            );
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            new EditBook(null, this).ShowDialog();
        }

        private void booksGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (booksGrid.SelectedItem is Books book)
                new EditBook(book, this).ShowDialog();
        }

        public void RefreshBookList()
        {
            LoadBooks();
        }
        private void ChangeTheme_Click(object sender, RoutedEventArgs e)
        {
            _isDark = !_isDark;
            App.ChangeTheme(_isDark ? "Dark" : "Light");
        }



    }
}
