using Library.Data;

using Library.Domain.Entities;

using Library.Domain.Exceptions;

namespace Library.ConsoleApp;

/// <summary>

/// Бизнес-логика библиотеки: список книг, добавление, выдача, возврат.

/// В упрощённой версии живёт прямо в ConsoleApp — без отдельного проекта Services.

/// </summary>

public class LibraryService

{

    private readonly LibraryDbContext _context;

    /// <summary>Создаёт сервис с переданным контекстом БД.</summary>

    /// <param name="context">Контекст EF Core.</param>

    public LibraryService(LibraryDbContext context)

    {

        _context = context;

    }

    /// <summary>Возвращает все книги из БД.</summary>

    public List<Book> GetBooks()

    {

        // EXPLAIN: ToList() выполняет SELECT и материализует все строки.

        // TERM: Материализация — превращение строк БД в C#-объекты.

        return _context.Books.ToList();

    }

    /// <summary>Добавляет новую книгу.</summary>

    /// <param name="title">Название.</param>

    /// <param name="authorName">Имя автора.</param>

    /// <param name="isbn">ISBN (должен быть уникальным).</param>

    /// <param name="copiesTotal">Всего экземпляров.</param>

    /// <returns>Созданная книга с присвоенным Id.</returns>

    public Book AddBook(string title, string authorName, string isbn, int copiesTotal)

    {

        var book = new Book

        {

            Title = title,

            AuthorName = authorName,

            Isbn = isbn,

            CopiesTotal = copiesTotal,

            CopiesAvailable = copiesTotal

        };

        _context.Books.Add(book);

        // EXPLAIN: SaveChanges() фиксирует изменения в БД в одной транзакции.

        // После вызова EF присваивает book.Id (IDENTITY из SQLite).

        // PITFALL: без SaveChanges() книга останется только в памяти

        //          и исчезнет после закрытия приложения.

        _context.SaveChanges();

        return book;

    }

    /// <summary>

    /// Выдаёт книгу читателю. Создаёт запись выдачи и уменьшает CopiesAvailable.

    /// </summary>

    /// <exception cref="DomainException">Если книга не найдена или недоступна.</exception>

    public Loan IssueBook(int bookId, string readerName)

    {

        var book = _context.Books.FirstOrDefault(b => b.Id == bookId)

            ?? throw new DomainException($"Книга с Id={bookId} не найдена.");

        book.TryIssue();

        var loan = new Loan

        {

            BookId = bookId,

            ReaderName = readerName,

            IssuedAt = DateTime.Now,

            DueAt = DateTime.Now.AddDays(14)

        };

        _context.Loans.Add(loan);

        _context.SaveChanges();

        return loan;

    }

    /// <summary>

    /// Возвращает книгу по идентификатору выдачи.

    /// </summary>

    /// <exception cref="DomainException">Если выдача не найдена или уже возвращена.</exception>

    public void ReturnBook(int loanId)

    {

        var loan = _context.Loans.FirstOrDefault(l => l.Id == loanId)

            ?? throw new DomainException($"Выдача с Id={loanId} не найдена.");

        loan.MarkReturned(DateTime.Now);

        var book = _context.Books.FirstOrDefault(b => b.Id == loan.BookId)

            ?? throw new DomainException($"Книга с Id={loan.BookId} не найдена.");

        book.ReturnCopy();

        _context.SaveChanges();

    }

    /// <summary>Возвращает активные (не возвращённые) выдачи.</summary>

    public List<Loan> GetActiveLoans()

    {

        // EXPLAIN: Where фильтрует на стороне БД (SQL WHERE).

        // PITFALL: если написать _context.Loans.ToList().Where(...) — фильтрация

        //          пойдёт в памяти после загрузки всей таблицы. Это медленнее.

        return _context.Loans.Where(loan => loan.ReturnedAt == null).ToList();

    }

}