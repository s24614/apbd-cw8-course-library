using CourseLibrary.Models;
using CourseLibrary.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CourseLibrary.Controllers;

/// <summary>
/// Kontroler książek: lista, dodawanie, szczegóły.
/// Tylko orkiestracja MVC — reguły biznesowe są w <see cref="ILibraryService"/>.
/// </summary>
public class BooksController : Controller
{
    private readonly ILibraryService _libraryService;

    public BooksController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    // GET: /Books
    public async Task<IActionResult> Index()
    {
        var books = await _libraryService.GetBooksAsync();
        return View(books);
    }

    // GET: /Books/Create
    public async Task<IActionResult> Create()
    {
        var model = new BookForm();
        ViewData["Authors"] = new SelectList(await _libraryService.GetAuthorsAsync(), "Id", "FullName");
        return View(model);
    }

    // POST: /Books/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookForm model)
    {
        if (!ModelState.IsValid)
        {
            ViewData["Authors"] = new SelectList(await _libraryService.GetAuthorsAsync(), "Id", "FullName");
            return View(model);
        }

        var result = await _libraryService.AddBookAsync(
            model.Title, model.Isbn, model.PublishedYear, model.AuthorId);

        if (!result.IsSuccess)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error);
            }

            ViewData["Authors"] = new SelectList(await _libraryService.GetAuthorsAsync(), "Id", "FullName");
            return View(model);
        }

        TempData["SuccessMessage"] = $"Dodano książkę „{model.Title}”.";
        return RedirectToAction(nameof(Index));
    }

    // GET: /Books/Details/5
    public async Task<IActionResult> Details(int id)
    {
        var book = await _libraryService.GetBookAsync(id);
        if (book is null)
        {
            return NotFound();
        }

        return View(book);
    }
}
