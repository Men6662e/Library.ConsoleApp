using Library.Domain.Entities;

using Microsoft.EntityFrameworkCore;

namespace Library.Data;

/// <summary>Контекст БД EF Core для библиотеки.</summary>

// EXPLAIN: DbContext — «мост» между C#-объектами и таблицами БД.

// Он отслеживает изменения и превращает их в SQL при SaveChanges().

// TERM: DbContext — класс EF Core для запросов и сохранения.

// PITFALL: DbContext не потокобезопасен. Один контекст — один поток.

public class LibraryDbContext : DbContext

{

    /// <summary>Создаёт контекст с параметрами подключения.</summary>

    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options) { }

    /// <summary>Таблица книг.</summary>

    public DbSet<Book> Books => Set<Book>();

    /// <summary>Таблица выдач.</summary>

    public DbSet<Loan> Loans => Set<Loan>();

    /// <summary>Настройка модели: индексы, связи, seed-данные.</summary>

    // EXPLAIN: OnModelCreating вызывается EF Core один раз при построении модели.

    // TERM: Fluent API — настройка модели кодом, а не атрибутами.

    protected override void OnModelCreating(ModelBuilder modelBuilder)

    {

        base.OnModelCreating(modelBuilder);

        // Уникальный индекс по ISBN: две книги с одним ISBN недопустимы.

        // TERM: Индекс — структура ускорения поиска; уникальный — ещё и запрет дублей.

        // PITFALL: без уникального индекса поиск по ISBN вернёт несколько строк.

        modelBuilder.Entity<Book>()

            .HasIndex(book => book.Isbn)

            .IsUnique();

        // Связь Book 1—* Loan. Restrict: книгу с выдачами удалить нельзя.

        // TERM: Restrict — запрет удаления родителя, пока есть зависимые строки.

        modelBuilder.Entity<Loan>()

            .HasOne(loan => loan.Book)

            .WithMany(book => book.Loans)

            .HasForeignKey(loan => loan.BookId)

            .OnDelete(DeleteBehavior.Restrict);

        // Seed через HasData. Данные попадают в БД при миграции.

        // EXPLAIN: HasData вызывается в OnModelCreating и EF генерирует INSERT

        // в миграции InitialCreate. Идемпотентно — повторный запуск не дублирует.

        // PITFALL: если поменять seed после применения миграции, EF создаст

        //          новую миграцию с DELETE/INSERT — это нормально.

        modelBuilder.Entity<Book>().HasData(

            new Book { Id = 1, Title = "Война и мир", AuthorName = "Лев Толстой", Isbn = "978-5-17-000001-1", CopiesTotal = 3, CopiesAvailable = 3 },

            new Book { Id = 2, Title = "Преступление и наказание", AuthorName = "Фёдор Достоевский", Isbn = "978-5-17-000002-2", CopiesTotal = 4, CopiesAvailable = 4 },

            new Book { Id = 3, Title = "Вишнёвый сад", AuthorName = "Антон Чехов", Isbn = "978-5-17-000003-3", CopiesTotal = 2, CopiesAvailable = 2 }

        );

    }

}
