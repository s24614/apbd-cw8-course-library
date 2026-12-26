using System.ComponentModel.DataAnnotations;

namespace CourseLibrary.Models;

/// <summary>
/// Model formularza dodawania książki.
/// </summary>
public class BookForm
{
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

    [Required(ErrorMessage = "Wybierz autora.")]
    [Display(Name = "Autor")]
    public int AuthorId { get; set; }
}
