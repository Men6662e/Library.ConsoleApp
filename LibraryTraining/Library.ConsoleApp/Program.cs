using System.Text;

using Library.ConsoleApp;

using Library.Data;

using Library.Domain.Exceptions;

using Microsoft.EntityFrameworkCore;

// EXPLAIN: на Windows консоль по умолчанию в кодировке CP866, и русские

// буквы из UTF-8 превращаются в кракозябры. Переключаем вывод в UTF-8.

// TERM: Кодировка — таблица соответствия байтов символам.

// PITFALL: без этой строки «Библиотека» превратится в «Р‘РёР±Р»» на экране.

Console.OutputEncoding = Encoding.UTF8;

// EXPLAIN: строка подключения — константа. Файл library.db лежит в папке

// Library.ConsoleApp. Путь находим через DatabasePath.Resolve(), чтобы

// dotnet run и dotnet ef работали с одним и тем же файлом.

var databasePath = DatabasePath.Resolve();

var options = new DbContextOptionsBuilder<LibraryDbContext>()

    .UseSqlite($"Data Source={databasePath}")

    .Options;

using var context = new LibraryDbContext(options);

var service = new LibraryService(context);

// Главный цикл меню.

while (true)

{

    Console.WriteLine();

    Console.WriteLine("=== Библиотека ===");

    Console.WriteLine("1. Список книг");

    Console.WriteLine("2. Добавить книгу");

    Console.WriteLine("3. Выдать книгу");

    Console.WriteLine("4. Вернуть книгу");

    Console.WriteLine("0. Выход");

    Console.Write("Выбор: ");

    var choice = Console.ReadLine();

    Console.WriteLine();

    try

    {

        switch (choice)

        {

            case "1": ShowBooks(service); break;

            case "2": AddBook(service); break;

            case "3": IssueBook(service); break;

            case "4": ReturnBook(service); break;

            case "0": return;

            default:

                Console.WriteLine("Неизвестный пункт.");

                break;

        }

    }

    catch (DomainException ex)

    {

        // EXPLAIN: ловим именно DomainException — это «ожидаемая» ошибка

        // бизнес-правила. Остальные исключения не ловим, чтобы видеть стек.

        Console.WriteLine($"Ошибка: {ex.Message}");

    }

}

// --- Локальные функции меню ---

static void ShowBooks(LibraryService service)

{

    var books = service.GetBooks();

    if (books.Count == 0)

    {

        Console.WriteLine("Книг пока нет.");

        return;

    }

    foreach (var book in books)

    {

        Console.WriteLine(

            $"  Id={book.Id} | {book.Title} | {book.AuthorName} | ISBN {book.Isbn} | " +

            $"доступно {book.CopiesAvailable}/{book.CopiesTotal}");

    }

}

static void AddBook(LibraryService service)

{

    Console.Write("Название: ");

    var title = Console.ReadLine() ?? string.Empty;

    Console.Write("Автор: ");

    var authorName = Console.ReadLine() ?? string.Empty;

    Console.Write("ISBN: ");

    var isbn = Console.ReadLine() ?? string.Empty;

    Console.Write("Всего экземпляров: ");

    if (!int.TryParse(Console.ReadLine(), out var copiesTotal) || copiesTotal <= 0)

    {

        Console.WriteLine("Некорректное число экземпляров.");

        return;

    }

    try

    {

        var book = service.AddBook(title, authorName, isbn, copiesTotal);

        Console.WriteLine($"Добавлена книга Id={book.Id}.");

    }

    catch (DbUpdateException)

    {

        // PITFALL: сюда попадаем при дубле ISBN — сработал уникальный индекс.

        Console.WriteLine("Книга с таким ISBN уже существует.");

    }

}

static void IssueBook(LibraryService service)

{

    Console.Write("Id книги: ");

    if (!int.TryParse(Console.ReadLine(), out var bookId))

    {

        Console.WriteLine("Некорректный Id.");

        return;

    }

    Console.Write("Имя читателя: ");

    var readerName = Console.ReadLine() ?? string.Empty;

    var loan = service.IssueBook(bookId, readerName);

    Console.WriteLine($"Выдана книга. Id выдачи={loan.Id}, вернуть до {loan.DueAt:dd.MM.yyyy}.");

}

static void ReturnBook(LibraryService service)

{

    var loans = service.GetActiveLoans();

    if (loans.Count == 0)

    {

        Console.WriteLine("Активных выдач нет.");

        return;

    }

    Console.WriteLine("Активные выдачи:");

    foreach (var loan in loans)

    {

        Console.WriteLine(

            $"  Id={loan.Id} | КнигаId={loan.BookId} | {loan.ReaderName} | до {loan.DueAt:dd.MM.yyyy}");

    }

    Console.Write("Id выдачи для возврата: ");

    if (!int.TryParse(Console.ReadLine(), out var loanId))

    {

        Console.WriteLine("Некорректный Id.");

        return;

    }

    service.ReturnBook(loanId);

    Console.WriteLine("Книга возвращена.");

}