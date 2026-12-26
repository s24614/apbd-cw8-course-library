using System.ComponentModel.DataAnnotations;

namespace CourseLibrary.Models;

/// <summary>
/// Model formularza dodawania wypożyczenia.
/// </summary>
public class BorrowingForm
{
    [Required(ErrorMessage = "Wybierz książkę.")]
    [Display(Name = "Książka")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Imię i nazwisko wypożyczającego jest wymagane.")]
    [StringLength(200, ErrorMessage = "Nazwa wypożyczającego może mieć maksymalnie 200 znaków.")]
    [Display(Name = "Wypożyczający")]
    public string BorrowerName { get; set; } = null!;
}
