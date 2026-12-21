using Library.Domain.Exceptions;

namespace Library.Domain.Entities;

/// <summary>Книга в библиотеке.</summary>
public class Book
{
    /// <summary>Уникальный идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Название книги.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Имя автора (в упрощённой версии — строка).</summary>
    public string AuthorName { get; set; } = string.Empty;

    /// <summary>ISBN — международный идентификатор книги.</summary>
    public string Isbn { get; set; } = string.Empty;

    /// <summary>Сколько экземпляров книги всего в фонде.</summary>
    public int CopiesTotal { get; set; }

    /// <summary>Сколько экземпляров сейчас свободно.</summary>
    public int CopiesAvailable { get; set; }

    /// <summary>Находится ли книга в архиве.</summary>
    public bool IsArchived { get; set; } = false;

    /// <summary>История выдач этой книги.</summary>
    public List<Loan> Loans { get; set; } = new List<Loan>();

    /// <summary>
    /// Пытается выдать один экземпляр книги.
    /// </summary>
    /// <exception cref="DomainException">Если свободных экземпляров нет.</exception>
    public void TryIssue()
    {
        if (CopiesAvailable <= 0 || CopiesTotal <= 0)
        {
            throw new DomainException($"Книга «{Title}» недоступна: свободных экземпляров нет.");
        }
        CopiesAvailable--;
        CopiesTotal--;
    }

    /// <summary>
    /// Возвращает один экземпляр книги обратно в фонд.
    /// </summary>
    /// <exception cref="DomainException">Если вернуть больше, чем есть всего.</exception>
    public void ReturnCopy()
    {
        CopiesAvailable++;
        CopiesTotal++;
    }
}
