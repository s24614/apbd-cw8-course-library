using System.ComponentModel.DataAnnotations;

namespace CourseLibrary.Models;

/// <summary>
/// Encja Książka. Książka należy do jednego autora i może mieć wiele wypożyczeń.
/// </summary>
public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tytuł jest wymagany.")]
    [StringLength(200, ErrorMessage = "Tytuł może mieć maksymalnie 200 znaków.")]
    [Display(Name = "Tytuł")]
    public string Title { get; set; } = null!;

    [Required(ErrorMessage = "ISBN jest wymagane.")]
    [StringLength(20, ErrorMessage = "ISBN może mieć maksymalnie 20 znaków.")]
    [Display(Name = "ISBN")]
    public string Isbn { get; set; } = null!;

    [Required(ErrorMessage = "Rok wydania jest wymagany.")]
    [Range(1901, 2100, ErrorMessage = "Rok wydania musi być większy niż 1900.")]
    [Display(Name = "Rok wydania")]
    public int PublishedYear { get; set; }

    // Klucz obcy do Autora (relacja N:1, konfiguracja Fluent API w LibraryDbContext).
    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    // Nawigacja: książka -> jej wypożyczenia (relacja 1:N).
    public ICollection<Borrowing> Borrowings { get; set; } = new List<Borrowing>();
}
