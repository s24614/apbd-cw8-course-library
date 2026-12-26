using CourseLibrary.Services;
using Microsoft.AspNetCore.Mvc;

namespace CourseLibrary.Controllers;

/// <summary>
/// Kontroler autorów: lista.
/// </summary>
public class AuthorsController : Controller
{
    private readonly ILibraryService _libraryService;

    public AuthorsController(ILibraryService libraryService)
    {
        _libraryService = libraryService;
    }

    // GET: /Authors
    public async Task<IActionResult> Index()
    {
        var authors = await _libraryService.GetAuthorsAsync();
        return View(authors);
    }
}
