using CourseLibrary.Models;
using CourseLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseLibrary.Controllers;

/// <summary>
/// Kontroler wypożyczeń: dodawanie wypożyczenia dla wybranej książki.
/// </summary>
public class BorrowingsController : Controller
{
    private readonly ILibraryService _libraryService;

    public BorrowingsController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    // GET: /Borrowings/Create  (opcjonalnie /Borrowings/Create?bookId=5)
    public async Task<IActionResult> Create(int? bookId = null)
    {
        var model = new BorrowingForm { BookId = bookId ?? 0 };
        ViewData["Books"] = new SelectList(await _libraryService.GetBooksAsync(), "Id", "Title");
        return View(model);
    }

    // POST: /Borrowings/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BorrowingForm model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Books"] = new SelectList(await _libraryService.GetBooksAsync(), "Id", "Title");
            return View(model);
        }

        var result = await _libraryService.AddBorrowingAsync(model.BookId, model.BorrowerName);

        if (!result.IsSuccess)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            ViewData["Books"] = new SelectList(await _libraryService.GetBooksAsync(), "Id", "Title");
            return View(model);
        }

        TempData["SuccessMessage"] = $"Zarejestrowano wypożyczenie dla książki o identyfikatorze {model.BookId}.";
        return RedirectToAction("Index", "Books");
    }
}
