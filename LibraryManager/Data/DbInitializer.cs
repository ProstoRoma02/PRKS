using LibraryManager.Models;

namespace LibraryManager.Data;

public static class DbInitializer
{
    public static void Initialize(LibraryDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Authors.Any())
            return;

        var authors = new[]
        {
            new Author { FirstName = "Лев", LastName = "Толстой", BirthDate = new DateTime(1828, 9, 9), Country = "Россия" },
            new Author { FirstName = "Фёдор", LastName = "Достоевский", BirthDate = new DateTime(1821, 11, 11), Country = "Россия" },
            new Author { FirstName = "Александр", LastName = "Пушкин", BirthDate = new DateTime(1799, 6, 6), Country = "Россия" }
        };
        context.Authors.AddRange(authors);
        context.SaveChanges();

        var genres = new[]
        {
            new Genre { Name = "Роман", Description = "Крупное повествовательное произведение" },
            new Genre { Name = "Драма", Description = "Литературный род, предназначенный для сценического воплощения" },
            new Genre { Name = "Поэзия", Description = "Стихотворные произведения" }
        };
        context.Genres.AddRange(genres);
        context.SaveChanges();

        var books = new[]
        {
            new Book { Title = "Война и мир", AuthorId = 1, GenreId = 1, PublishYear = 1869, ISBN = "978-5-17-090123-4", QuantityInStock = 10 },
            new Book { Title = "Анна Каренина", AuthorId = 1, GenreId = 1, PublishYear = 1877, ISBN = "978-5-17-090124-1", QuantityInStock = 8 },
            new Book { Title = "Преступление и наказание", AuthorId = 2, GenreId = 1, PublishYear = 1866, ISBN = "978-5-17-090125-8", QuantityInStock = 12 },
            new Book { Title = "Евгений Онегин", AuthorId = 3, GenreId = 3, PublishYear = 1833, ISBN = "978-5-17-090126-5", QuantityInStock = 15 }
        };
        context.Books.AddRange(books);
        context.SaveChanges();
    }
}
