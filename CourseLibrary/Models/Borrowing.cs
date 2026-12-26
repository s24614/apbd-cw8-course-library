using System.ComponentModel.DataAnnotations;

namespace CourseLibrary.Models;

/// <summary>
/// Encja Wypożyczenie. Wypożyczenie zawsze wskazuje istniejącą książkę (klucz obcy BookId).
/// </summary>
public class Borrowing
{
    public int Id { get; set; }

    // Klucz obcy do Książki (relacja N:1, konfiguracja Fluent API w LibraryDbContext).
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    [Required(ErrorMessage = "Imię i nazwisko wypożyczającego jest wymagane.")]
    [StringLength(200, ErrorMessage = "Nazwa wypożyczającego może mieć maksymalnie 200 znaków.")]
    [Display(Name = "Wypożyczający")]
    public string BorrowerName { get; set; } = null!;

    [Display(Name = "Data wypożyczenia")]
    public DateTime BorrowedAt { get; set; }

    [Display(Name = "Data zwrotu")]
    public DateTime? ReturnedAt { get; set; }

    public bool IsReturned => ReturnedAt.HasValue;
}
