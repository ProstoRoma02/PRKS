using System.Windows;
using LibraryManager.Models;

namespace LibraryManager;

public partial class BookEditWindow : Window
{
    private readonly Book? _book;
    private readonly Action<Book> _onSave;

    public BookEditWindow(Book? book, IEnumerable<Author> authors, IEnumerable<Genre> genres, Action<Book> onSave)
    {
        InitializeComponent();
        _book = book;
        _onSave = onSave;

        AuthorComboBox.ItemsSource = authors.ToList();
        GenreComboBox.ItemsSource = genres.ToList();

        if (book != null)
        {
            Title = "Редактировать книгу";
            TitleTextBox.Text = book.Title;
            AuthorComboBox.SelectedItem = authors.FirstOrDefault(a => a.Id == book.AuthorId);
            GenreComboBox.SelectedItem = genres.FirstOrDefault(g => g.Id == book.GenreId);
            PublishYearTextBox.Text = book.PublishYear.ToString();
            IsbnTextBox.Text = book.ISBN;
            QuantityTextBox.Text = book.QuantityInStock.ToString();
        }
        else
        {
            Title = "Добавить книгу";
            if (AuthorComboBox.Items.Count > 0) AuthorComboBox.SelectedIndex = 0;
            if (GenreComboBox.Items.Count > 0) GenreComboBox.SelectedIndex = 0;
        }
    }

    private void SaveButton_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
        {
            MessageBox.Show("Введите название книги.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (AuthorComboBox.SelectedItem is not Author author)
        {
            MessageBox.Show("Выберите автора.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (GenreComboBox.SelectedItem is not Genre genre)
        {
            MessageBox.Show("Выберите жанр.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!int.TryParse(PublishYearTextBox.Text, out var year) || year < 1000 || year > 2100)
        {
            MessageBox.Show("Введите корректный год издания.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(IsbnTextBox.Text))
        {
            MessageBox.Show("Введите ISBN.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (!int.TryParse(QuantityTextBox.Text, out var qty) || qty < 0)
        {
            MessageBox.Show("Введите корректное количество на складе.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var book = _book ?? new Book();
        book.Title = TitleTextBox.Text.Trim();
        book.AuthorId = author.Id;
        book.Author = author;
        book.GenreId = genre.Id;
        book.Genre = genre;
        book.PublishYear = year;
        book.ISBN = IsbnTextBox.Text.Trim();
        book.QuantityInStock = qty;

        _onSave(book);
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
