using CourseLibrary.Models;

namespace CourseLibrary.Data;

/// <summary>
/// Własny, IDEMPOTENTNY seeder danych startowych.
/// Uzupełnia bazę dopiero, gdy jest pusta — ponowne uruchomienie aplikacji
/// NIE tworzy duplikatów (sprawdzenie `Any()` na początku).
/// </summary>
public static class DbSeeder
{
    public static void Seed(LibraryDbContext context)
    {
        // Idempotentność: jeśli autorzy już istnieją, nic nie robimy.
        if (context.Authors.Any())
        {
            return;
        }

        var szczepanski = new Author { FirstName = "Stefan", LastName = "Szczepański" };
        var reymont = new Author { FirstName = "Władysław", LastName = "Reymont" };
        var sienkiewicz = new Author { FirstName = "Henryk", LastName = "Sienkiewicz" };

        context.Authors.AddRange(szczepanski, reymont, sienkiewicz);

        // Minimum 5 książek startowych.
        var kamienie = new Book
        {
            Title = "Kamienie na szaniec",
            Isbn = "978-83-07-03105-7",
            PublishedYear = 1945,
            Author = szczepanski
        };
        var poslaniec = new Book
        {
            Title = "Posłaniec",
            Isbn = "978-83-07-03043-2",
            PublishedYear = 1950,
            Author = szczepanski
        };
        var chlop = new Book
        {
            Title = "Chłopie",
            Isbn = "978-83-7391-477-3",
            PublishedYear = 1904,
            Author = reymont
        };
        var pustynia = new Book
        {
            Title = "W pustyni i w puszczy",
            Isbn = "978-83-7391-696-8",
            PublishedYear = 1911,
            Author = sienkiewicz
        };
        var wzgorza = new Book
        {
            Title = "Na wzgórzach Mae",
            Isbn = "978-83-7391-834-4",
            PublishedYear = 1912,
            Author = sienkiewicz
        };

        context.Books.AddRange(kamienie, poslaniec, chlop, pustynia, wzgorza);

        // Przykładowa historia wypożyczeń (jedno zwrócone, jedno aktywne).
        var zwracone = new Borrowing
        {
            Book = kamienie,
            BorrowerName = "Anna Kowalska",
            BorrowedAt = new DateTime(2026, 1, 10),
            ReturnedAt = new DateTime(2026, 1, 24)
        };
        var aktywne = new Borrowing
        {
            Book = chlop,
            BorrowerName = "Piotr Nowak",
            BorrowedAt = new DateTime(2026, 12, 1)
        };

        context.Borrowings.AddRange(zwracone, aktywne);

        context.SaveChanges();
    }
}
