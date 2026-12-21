namespace Library.Domain.Exceptions;

/// <summary>

/// Исключение, сигнализирующее о нарушении бизнес-правила предметной области.

/// UI ловит это исключение и печатает сообщение пользователю.

/// </summary>

public class DomainException : Exception

{

    /// <summary>Создаёт исключение с русским сообщением.</summary>

    public DomainException(string message) : base(message) { }

}