using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore.Design;

namespace Library.Data;

/// <summary>

/// Фабрика контекста для инструмента <c>dotnet ef</c> (design-time).

/// Без неё команды миграций падают с ошибкой «Unable to create a DbContext».

/// </summary>

// EXPLAIN: dotnet ef запускает код без Program.cs-хоста. Он ищет класс,

// реализующий IDesignTimeDbContextFactory<TContext>, и вызывает CreateDbContext.

// TERM: Design-time — время проектирования, а не runtime.

public class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>

{

    /// <summary>Создаёт контекст для миграций.</summary>

    public LibraryDbContext CreateDbContext(string[] args)

    {

        var databasePath = DatabasePath.Resolve();

        var optionsBuilder = new DbContextOptionsBuilder<LibraryDbContext>();

        optionsBuilder.UseSqlite($"Data Source={databasePath}");

        return new LibraryDbContext(optionsBuilder.Options);

    }

}
