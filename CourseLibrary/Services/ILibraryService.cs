using CourseLibrary.Models;

namespace CourseLibrary.Services;

/// <summary>
/// Interfejs serwisu bibliotecznego — reguły biznesowe trzymamy tutaj,
/// a nie w kontrolerach (kontrolery tylko zbierają dane i pokazują widoki).
/// </summary>
public interface ILibraryService
{
    /// <summary>Lista wszystkich książek z autorem (do widoku /Books).</summary>
    Task<IReadOnlyList<Book>> GetBooksAsync();

    /// <summary>
    /// Książka ze szczegółami: autor + historia wypożyczeń.
    /// Zwraca null, jeśli książka o podanym identyfikatorze nie istnieje.
    /// </summary>
    Task<Book?> GetBookAsync(int id);

    /// <summary>Lista autorów z ich książkami (do widoku /Authors).</summary>
    Task<IReadOnlyList<Author>> GetAuthorsAsync();

    /// <summary>
    /// Dodaje książkę. Sprawdza reguły biznesowe:
    /// tytuł/ISBN niepuste, rok &gt; 1900, autor musi istnieć.
    /// </summary>
    Task<ServiceResult> AddBookAsync(string title, string isbn, int publishedYear, int authorId);

    /// <summary>
    /// Dodaje wypożyczenie. Sprawdza reguły biznesowe:
    /// nazwa wypożyczającego niepusta, książka musi istnieć.
    /// </summary>
    Task<ServiceResult> AddBorrowingAsync(int bookId, string borrowerName);
}
