using Library.Data;
using Library.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Library.Web.Pages;

public class ArchiveModel : PageModel
{
    private readonly LibraryDbContext _context;

    public ArchiveModel(LibraryDbContext context) => _context = context;

    public List<Book> ArchivedBooks { get; set; } = new();

    [TempData]
    public string? Message { get; set; }

    public void OnGet()
    {
        ArchivedBooks = _context.Books.Where(b => b.IsArchived).OrderBy(b => b.Id).ToList();
    }

    public IActionResult OnPostRestore(int bookId)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == bookId);
        if (book == null)
        {
            return new JsonResult(new { success = false, message = Lang.T("MsgBookNotFound") });
        }

        book.IsArchived = false;
        _context.SaveChanges();

        return new JsonResult(new
        {
            success = true,
            message = Lang.T("MsgRestored", Lang.BookText(book.Title)),
            remainingCount = _context.Books.Count(b => b.IsArchived)
        });
    }

    public IActionResult OnPostDeleteForever(int bookId)
    {
        var book = _context.Books.FirstOrDefault(b => b.Id == bookId);
        if (book == null)
        {
            return new JsonResult(new { success = false, message = Lang.T("MsgBookNotFound") });
        }

        if (_context.Loans.Any(l => l.BookId == bookId && l.ReturnedAt == null))
        {
            return new JsonResult(new { success = false, message = Lang.T("MsgCannotDeleteLoaned", Lang.BookText(book.Title)) });
        }

        var completedLoans = _context.Loans.Where(l => l.BookId == bookId).ToList();
        if (completedLoans.Count > 0)
        {
            _context.Loans.RemoveRange(completedLoans);
        }

        _context.Books.Remove(book);
        _context.SaveChanges();

        return new JsonResult(new
        {
            success = true,
            message = Lang.T("MsgDeletedForever", Lang.BookText(book.Title)),
            remainingCount = _context.Books.Count(b => b.IsArchived)
        });
    }
}
