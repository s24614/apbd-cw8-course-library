using Microsoft.EntityFrameworkCore;

namespace CourseLibrary.Models;

/// <summary>
/// Własny DbContext aplikacji (Code First).
/// Trzyma DbSet dla Author, Book i Borrowing oraz konfigurację relacji przez Fluent API.
/// Jest rejestrowany jako Scoped w Program.cs (AddDbContext) — NIE tworzony przez `new` w kontrolerach.
/// </summary>
public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Borrowing> Borrowings => Set<Borrowing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ---------- Author ----------
        modelBuilder.Entity<Author>(entity =>
        {
            entity.ToTable("Authors");

            entity.Property(a => a.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            entity.Property(a => a.LastName)
                .HasMaxLength(100)
                .IsRequired();

            // Przydatny unikalny indeks (np. na wypadek przyszłego formularza dodawania autorów).
            entity.HasIndex(a => new { a.FirstName, a.LastName }).IsUnique();
        });

        // ---------- Book ----------
        modelBuilder.Entity<Book>(entity =>
        {
            entity.ToTable("Books");

            entity.Property(b => b.Title)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(b => b.Isbn)
                .HasMaxLength(20)
                .IsRequired();

            // Relacja: Book -> Author (N:1).
            // Restrict: nie można usunąć autora, który ma w bibliotece książki.
            entity.HasOne(b => b.Author)
                .WithMany(a => a.Books)
                .HasForeignKey(b => b.AuthorId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(b => b.Isbn);
        });

        // ---------- Borrowing ----------
        modelBuilder.Entity<Borrowing>(entity =>
        {
            entity.ToTable("Borrowings");

            entity.Property(x => x.BorrowerName)
                .HasMaxLength(200)
                .IsRequired();

            // Relacja: Borrowing -> Book (N:1).
            // Wypożyczenie musi wskazywać istniejącą książkę (klucz obcy wymagany).
            // Cascade: usunięcie książki usuwa też jej historię wypożyczeń.
            entity.HasOne(x => x.Book)
                .WithMany(b => b.Borrowings)
                .HasForeignKey(x => x.BookId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
