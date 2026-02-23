# Управление библиотекой книг

WPF-приложение для управления небольшой библиотекой с использованием Entity Framework Core.

## Требования

- .NET 8.0 SDK
- Windows (для WPF)

## Запуск

```bash
cd LibraryManager
dotnet run
```

Или откройте `LibraryManager.sln` в Visual Studio и нажмите F5.

## Структура проекта

- **Models/** — сущности: Book, Author, Genre
- **Data/** — DbContext, конфигурация Fluent API, инициализация БД
- **MainWindow.xaml** — главное окно с DataGrid и фильтрами
- **BookEditWindow.xaml** — окно добавления/редактирования книги

## База данных

Используется SQLite, файл `library.db` создаётся в папке приложения при первом запуске. При первом запуске добавляются тестовые данные (авторы, жанры, книги).
