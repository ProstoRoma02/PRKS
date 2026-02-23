using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using LibraryManager.Data;
using LibraryManager.Models;

namespace LibraryManager;

public partial class MainWindow : Window
{
    private readonly LibraryDbContext _context;
    private List<Book> _allBooks = new();

    public MainWindow()
    {
        InitializeComponent();
        _context = new LibraryDbContext();
        DbInitializer.Initialize(_context);
        LoadData();
    }

    private void LoadData()
    {
        _allBooks = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .ToList();

        GenreFilterComboBox.ItemsSource = new List<FilterItem<Genre>>
        {
            new() { Display = "Все жанры", Value = null }
        }.Concat(_context.Genres.Select(g => new FilterItem<Genre> { Display = g.Name, Value = g })).ToList();
        GenreFilterComboBox.SelectedIndex = 0;

        AuthorFilterComboBox.ItemsSource = new List<FilterItem<Author>>
        {
            new() { Display = "Все авторы", Value = null }
        }.Concat(_context.Authors.Select(a => new FilterItem<Author> { Display = a.FullName, Value = a })).ToList();
        AuthorFilterComboBox.SelectedIndex = 0;

        ApplyFilters();
    }

    private void ApplyFilters()
    {
        var query = _allBooks.AsEnumerable();

        if (GenreFilterComboBox.SelectedItem is FilterItem<Genre> genreItem && genreItem.Value != null)
            query = query.Where(b => b.GenreId == genreItem.Value.Id);

        if (AuthorFilterComboBox.SelectedItem is FilterItem<Author> authorItem && authorItem.Value != null)
            query = query.Where(b => b.AuthorId == authorItem.Value.Id);

        BooksDataGrid.ItemsSource = query.ToList();
    }

    private void Filter_Changed(object sender, SelectionChangedEventArgs e) => ApplyFilters();

    private void ResetFilters_Click(object sender, RoutedEventArgs e)
    {
        GenreFilterComboBox.SelectedIndex = 0;
        AuthorFilterComboBox.SelectedIndex = 0;
    }

    private void BooksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var hasSelection = BooksDataGrid.SelectedItem != null;
        EditButton.IsEnabled = hasSelection;
        DeleteButton.IsEnabled = hasSelection;
    }

    private void AddButton_Click(object sender, RoutedEventArgs e)
    {
        var authors = _context.Authors.ToList();
        var genres = _context.Genres.ToList();

        var dialog = new BookEditWindow(null, authors, genres, book =>
        {
            _context.Books.Add(book);
            _context.SaveChanges();
        })
        { Owner = this };

        if (dialog.ShowDialog() == true)
        {
            LoadData();
        }
    }

    private void EditButton_Click(object sender, RoutedEventArgs e)
    {
        if (BooksDataGrid.SelectedItem is not Book selected)
            return;

        var book = _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .First(b => b.Id == selected.Id);

        var authors = _context.Authors.ToList();
        var genres = _context.Genres.ToList();

        var dialog = new BookEditWindow(book, authors, genres, updatedBook =>
        {
            _context.SaveChanges();
        })
        { Owner = this };

        if (dialog.ShowDialog() == true)
        {
            LoadData();
        }
    }

    private void DeleteButton_Click(object sender, RoutedEventArgs e)
    {
        if (BooksDataGrid.SelectedItem is not Book selected)
            return;

        var result = MessageBox.Show(
            $"Удалить книгу \"{selected.Title}\"?",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
            return;

        var book = _context.Books.Find(selected.Id);
        if (book != null)
        {
            _context.Books.Remove(book);
            _context.SaveChanges();
            LoadData();
        }
    }
}
