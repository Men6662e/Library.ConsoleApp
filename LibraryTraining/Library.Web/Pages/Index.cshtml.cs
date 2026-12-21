using Library.Data;
using Library.Domain.Entities;
using Library.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace Library.Web.Pages;

public class IndexModel : PageModel
{
    private readonly LibraryDbContext _context;

    public IndexModel(LibraryDbContext context) => _context = context;

    public List<Book> Books { get; set; } = new();
    public List<Loan> ActiveLoans { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    public void OnGet()
    {
        Books = _context.Books.Where(b => !b.IsArchived).OrderBy(b => b.Id).ToList();
        ActiveLoans = _context.Loans.Where(l => l.ReturnedAt == null).ToList();
    }

    public IActionResult OnPostAdd(string title, string authorName, string isbn, int copiesTotal)
    {
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(isbn) || copiesTotal <= 0)
        {
            Message = Lang.T("MsgInvalidInput");
            return RedirectToPage();
        }

        try
        {
            var book = new Book
            {
                Title = title,
                AuthorName = authorName,
                Isbn = isbn,
                CopiesTotal = copiesTotal,
                CopiesAvailable = copiesTotal,
                IsArchived = false
            };
            _context.Books.Add(book);
            _context.SaveChanges();
            Message = Lang.T("MsgBookAdded", Lang.BookText(book.Title));
        }
        catch (DbUpdateException)
        {
            Message = Lang.T("MsgDuplicateIsbn");
        }

        return RedirectToPage();
    }

    // Кнопка «Удалить» перемещает книгу в архив без перезагрузки
    public IActionResult OnPostDelete(int bookId)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == bookId);
        if (book == null)
        {
            return new JsonResult(new { success = false, message = Lang.T("MsgBookNotFound") });
        }

        if (_context.Loans.Any(l => l.BookId == bookId && l.ReturnedAt == null))
        {
            return new JsonResult(new { success = false, message = Lang.T("MsgCannotArchiveLoaned", Lang.BookText(book.Title)) });
        }

        book.IsArchived = true;
        _context.SaveChanges();

        return new JsonResult(new
        {
            success = true,
            message = Lang.T("MsgMovedToArchive", Lang.BookText(book.Title)),
            inCollection = _context.Books.Count(b => !b.IsArchived),
            totalCopies = _context.Books.Where(b => !b.IsArchived).Sum(b => b.CopiesTotal),
            issuedCopies = _context.Books.Where(b => !b.IsArchived).Sum(b => b.CopiesTotal - b.CopiesAvailable)
        });
    }

    public IActionResult OnPostIssue(int bookId, string readerName)
    {
        try
        {
            var book = _context.Books.FirstOrDefault(b => b.Id == bookId && !b.IsArchived)
                ?? throw new DomainException(Lang.T("MsgBookNotFound"));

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
            Message = Lang.T("MsgBookIssued", Lang.BookText(book.Title), loan.DueAt.ToString("dd.MM.yyyy"));
        }
        catch (DomainException ex)
        {
            Message = ex.Message;
        }

        return RedirectToPage();
    }

    public IActionResult OnPostReturn(int loanId)
    {
        try
        {
            var loan = _context.Loans.FirstOrDefault(l => l.Id == loanId)
                ?? throw new DomainException($"ID={loanId}");

            loan.MarkReturned(DateTime.Now);

            var book = _context.Books.FirstOrDefault(b => b.Id == loan.BookId)
                ?? throw new DomainException(Lang.T("MsgBookNotFound"));

            book.ReturnCopy();
            _context.SaveChanges();
            Message = Lang.T("MsgBookReturned");
        }
        catch (DomainException ex)
        {
            Message = ex.Message;
        }

        return RedirectToPage(new { culture = RouteData.Values["culture"] });
    }
}
