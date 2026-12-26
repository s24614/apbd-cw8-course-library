using CourseLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseLibrary.Services;

/// <summary>
/// Implementacja serwisu bibliotecznego.
/// Tu mieszkają reguły biznesowe (np. "wypożyczenie tylko dla istniejącej książki").
/// Serwis jest rejestrowany jako Scoped — korzysta z tego samego instancji DbContext
/// co kontroler w ramach jednego żądania HTTP.
/// </summary>
public class LibraryService : ILibraryService
{
    private const int MinPublishedYear = 1901; // rok musi być większy niż 1900

    private readonly LibraryDbContext _db;

    public LibraryService(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Book>> GetBooksAsync()
    {
        // Include(Author) dołącza autora do każdej książki (efektywnie 1 zapytanie JOIN).
        return await _db.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .OrderBy(b => b.Author.LastName)
            .ThenBy(b => b.Title)
            .ToListAsync();
    }

    public async Task<Book?> GetBookAsync(int id)
    {
        // Ze szczegółami: autor + pełna historia wypożyczeń.
        // Uwaga: nie dodajemy tu ThenInclude(x => x.Book) — ścieżka
        // Book -> Borrowings -> Book tworzyłaby cykl, który EF Core
        // zabrania w zapytaniach AsNoTracking.
        return await _db.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.Borrowings)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<IReadOnlyList<Author>> GetAuthorsAsync()
    {
        return await _db.Authors
            .AsNoTracking()
            .Include(a => a.Books)
            .OrderBy(a => a.LastName)
            .ToListAsync();
    }

    public async Task<ServiceResult> AddBookAsync(string title, string isbn, int publishedYear, int authorId)
    {
        // Reguły biznesowe niezależne od walidacji atrybutowej w formularzu —
        // serwis musi być bezpieczny także przy wywołaniach spoza MVC.
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(title))
        {
            errors.Add("Tytuł jest wymagany.");
        }

        if (string.IsNullOrWhiteSpace(isbn))
        {
            errors.Add("ISBN jest wymagane.");
        }

        if (publishedYear <= 1900)
        {
            errors.Add("Rok wydania musi być większy niż 1900.");
        }

        var authorExists = await _db.Authors.AnyAsync(a => a.Id == authorId);
        if (!authorExists)
        {
            errors.Add("Wybrany autor nie istnieje w bibliotece.");
        }

        if (errors.Count > 0)
        {
            return ServiceResult.Fail([.. errors]);
        }

        var book = new Book
        {
            Title = title.Trim(),
            Isbn = isbn.Trim(),
            PublishedYear = publishedYear,
            AuthorId = authorId
        };

        _db.Books.Add(book);
        await _db.SaveChangesAsync();

        return ServiceResult.Ok();
    }

    public async Task<ServiceResult> AddBorrowingAsync(int bookId, string borrowerName)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(borrowerName))
        {
            errors.Add("Imię i nazwisko wypożyczającego jest wymagane.");
        }

        // Reguła biznesowa: wypożyczenie tylko dla ISTNIEJĄCEJ książki.
        var bookExists = await _db.Books.AnyAsync(b => b.Id == bookId);
        if (!bookExists)
        {
            errors.Add("Nie można dodać wypożyczenia — wybrana książka nie istnieje w bibliotece.");
        }

        if (errors.Count > 0)
        {
            return ServiceResult.Fail([.. errors]);
        }

        var borrowing = new Borrowing
        {
            BookId = bookId,
            BorrowerName = borrowerName.Trim(),
            BorrowedAt = DateTime.Now
        };

        _db.Borrowings.Add(borrowing);
        await _db.SaveChangesAsync();

        return ServiceResult.Ok();
    }
}
