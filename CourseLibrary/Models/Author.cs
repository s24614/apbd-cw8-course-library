using System.ComponentModel.DataAnnotations;

namespace CourseLibrary.Models;

/// <summary>
/// Encja Autor. Jeden autor może mieć wiele książek (relacja 1:N).
/// </summary>
public class Author
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Imię autora jest wymagane.")]
    [StringLength(100, ErrorMessage = "Imię może mieć maksymalnie 100 znaków.")]
    [Display(Name = "Imię")]
    public string FirstName { get; set; } = null!;

    [Required(ErrorMessage = "Nazwisko autora jest wymagane.")]
    [StringLength(100, ErrorMessage = "Nazwisko może mieć maksymalnie 100 znaków.")]
    [Display(Name = "Nazwisko")]
    public string LastName { get; set; } = null!;

    /// <summary>
    /// Nazwa wyświetlana, używana m.in. w listach i formularzach.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}";

    // Nawigacja: autor -> jego książki (konfigurowana Fluent API w LibraryDbContext).
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
