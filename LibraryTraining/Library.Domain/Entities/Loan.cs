using Library.Domain.Exceptions;

namespace Library.Domain.Entities;

/// <summary>Выдача книги читателю.</summary>

public class Loan

{

    /// <summary>Уникальный идентификатор.</summary>

    public int Id { get; set; }

    /// <summary>Идентификатор книги (внешний ключ).</summary>

    public int BookId { get; set; }

    /// <summary>Навигационное свойство к книге.</summary>

    public Book? Book { get; set; }

    /// <summary>Имя читателя (в упрощённой версии — строка).</summary>

    public string ReaderName { get; set; } = string.Empty;

    /// <summary>Когда книгу выдали.</summary>

    public DateTime IssuedAt { get; set; }

    /// <summary>Когда книгу нужно вернуть (IssuedAt + 14 дней).</summary>

    public DateTime DueAt { get; set; }

    /// <summary>Когда книгу фактически вернули. Null — ещё не возвращена.</summary>

    public DateTime? ReturnedAt { get; set; }

    /// <summary>Признак, что книгу уже вернули.</summary>

    public bool IsReturned => ReturnedAt.HasValue;

    /// <summary>

    /// Отмечает выдачу как возвращённую.

    /// </summary>

    /// <param name="returnedAt">Момент возврата.</param>

    /// <exception cref="DomainException">Если книга уже возвращена.</exception>

    // PITFALL: без проверки IsReturned повторный возврат перезапишет

    //          ReturnedAt, а CopiesAvailable вырастет дважды.

    public void MarkReturned(DateTime returnedAt)

    {

        if (IsReturned)

        {

            throw new DomainException("Выдача уже возвращена: повторный возврат невозможен.");

        }

        ReturnedAt = returnedAt;

    }

}

