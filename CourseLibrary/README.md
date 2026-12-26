# Biblioteka kursowa — ASP.NET Core MVC + EF Core (Code First)

Mała aplikacja MVC do obsługi książek w małej bibliotece uczelnianej.
Model: **Autorzy → Książki → Wypożyczenia** (relacje 1:N), baza **SQLite** przez EF Core w podejściu **Code First**.

## Wymagania

- .NET SDK (projekt celuje w `net10.0`; zainstalowany pakiet EF Core `10.0.16`).
- Narzędzie globalne `dotnet-ef` (do migracji).

## Jak uruchomić aplikację

```bash
cd CourseLibrary
dotnet run
```

Aplikacja wystartuje (domyślnie na porcie z `Properties/launchSettings.json`,
np. `https://localhost:xxxx` i `http://localhost:xxxx`).
Aby uruchomić na konkretnym porcie:

```bash
dotnet run --urls "http://localhost:5399"
```

> Przy każdym starcie aplikacja sama upewnia się, że migracje są zaaplikowane
> (`db.Database.Migrate()`) i uzupełnia dane startowe (seeder idempotentny).
> Dlatego wystarczy `dotnet run` — baza powstanie i zyska dane.

## Jak utworzyć / odtworzyć bazę

Baza to plik `library.db` (SQLite) tworzony w katalogu projektu.

**Wariant A — ręcznie przez migracje (klasyczny Code First):**

```bash
cd CourseLibrary
dotnet ef migrations add InitialCreate   # tworzona TYLKO RAZ (już wygenerowana)
dotnet ef database update                # aplikuje migracje -> tworzy/aktualizuje library.db
```

Po `database update` baza ma schemat. Dane startowe dodają się przy pierwszym
uruchomieniu aplikacji (seeder w `Program.cs`).

**Wariant B — w pełni automatycznie:** po prostu `dotnet run`
(migracje + seeding wykonują się przy starcie).

> `Migrations` jest już wygenerowane (`InitialCreate`), więc komendy z wariantu A
> służą głównie do nauki / odtworzenia bazy od zera (usuń `library.db` i uruchom
> ponownie `dotnet ef database update`).

### Zainstalowanie narzędzia `dotnet-ef` (jeśli brak)

```bash
dotnet tool install --global dotnet-ef
```

## Gdzie co jest (mapa projektu)

| Co | Gdzie |
|---|---|
| **DbContext** (`LibraryDbContext`) | `Models/LibraryDbContext.cs` |
| **Encje** (`Author`, `Book`, `Borrowing`) | `Models/Author.cs`, `Models/Book.cs`, `Models/Borrowing.cs` |
| **Konfiguracja relacji (Fluent API)** | `LibraryDbContext.OnModelCreating` (max length, `IsRequired`, `HasOne/WithMany`, `HasForeignKey`, `OnDelete`) |
| **Seeding** (idempotentny) | `Data/DbSeeder.cs` (wywoływane w `Program.cs`) |
| **Reguły biznesowe (serwis)** | `Services/ILibraryService.cs` + `Services/LibraryService.cs` |
| **Rejestracja DbContext + serwisu** | `Program.cs` (`AddDbContext` = Scoped, `AddScoped<ILibraryService, LibraryService>`) |
| **Connection string** | `appsettings.json` → `ConnectionStrings:DefaultConnection` (`Data Source=library.db`) |
| **Migracje** | folder `Migrations/` |
| **Kontrolery** | `Controllers/BooksController.cs`, `AuthorsController.cs`, `BorrowingsController.cs` |
| **Widoki** | `Views/Books/*`, `Views/Authors/*`, `Views/Borrowings/*` |

## Funkcje / ścieżki

- `/Books` — lista książek (tytuł, ISBN, rok, **autor**) + przycisk „Dodaj książkę”.
- `/Books/Create` — dodanie książki z wyborem **autora z listy** (select).
- `/Books/Details/{id}` — szczegóły książki + **historia wypożyczeń**.
- `/Authors` — lista autorów (imię, nazwisko, liczba i tytuły książek).
- `/Borrowings/Create` — dodanie wypożyczenia dla **wybranej książki**.

## Walidacja i reguły biznesowe

Walidacja na dwóch poziomach (zgodnie z wymaganiami):

- **Atrybuty (data annotations)** na modelach `Book` / `Borrowing` + `BookForm` /
  `BorrowingForm` — renderowane w widokach przez `asp-validation-for`:
  - `Title` wymagane,
  - `Isbn` wymagane,
  - `PublishedYear` > 1900 (`[Range(1901, 2100)]`),
  - `BorrowerName` wymagane.
- **Reguły biznesowe w SERWISIE** (`LibraryService`), a nie w kontrolerze:
  - wypożyczenie tylko dla **istniejącej** książki,
  - książka musi mieć **istniejącego** autora,
  - powtórna weryfikacja niepustości i zakresu roku (bezpieczeństwo poza MVC).

Kontrolery są cienkie: pobierają dane z formularza, wywołują serwis i pokazują
widok / przekierowują.

## Lista kontrolna (przetestowane automatycznie, patrz `smoke_test.ps1`)

Wszystkie poniższe ścieżki zostały zweryfikowane skryptem HTTP (z tokenem
anti-forgery pobieranym z formularza):

- [x] `GET /Books` → 200, widać autorów i 5 książek startowych,
- [x] `GET /Authors` → 200, lista autorów,
- [x] `GET /Books/Create` → 200, formularz z selectem autorów + token,
- [x] `GET /Borrowings/Create` → 200, formularz z selectem książek,
- [x] `POST /Books/Create` (poprawne dane) → nowa książka trafia na listę,
- [x] `POST /Books/Create` (błędny formularz: pusty tytuł/ISBN, rok ≤ 1900) → błędy walidacji,
- [x] `POST /Books/Create` (nieistniejący autor) → błąd reguły biznesowej,
- [x] `POST /Borrowings/Create` (poprawne) → wypożyczenie trafia do historii książki,
- [x] `GET /Books/Details/1` → 200, widoczna historia wypożyczeń,
- [x] `POST /Borrowings/Create` (nieistniejąca książka) → błąd reguły biznesowej,
- [x] `GET /Books/Details/999` → 404 (NotFound).

> **Do sprawdzenia ręcznie (w przeglądarce):** interaktywną walidację formularzy
> (podświetlanie pól i komunikaty „na żywo”), dropdowny, przekierowania po
> zapisie oraz wygląd stron. Skrypt HTTP nie renderuje JS, więc walidację
> client-side (jQuery Validation) warto przetestować w przeglądarce.

## Pytania do README (krótkie odpowiedzi)

**1. Co oznacza ORM i jaki problem rozwiązuje EF Core?**
ORM (Object-Relational Mapping) to warstwa, która mapuje obiekty C# na wiersze w bazie
danych i odwrotnie. EF Core rozwiązuje problem ręcznego pisania SQL i ręcznego
przenoszenia danych między modelami obiektowymi a relacyjnym schema — dostarcza
LINQ, śledzenie zmian (change tracking), migracje i generowanie bazy z kodu.

**2. Jaka jest rola DbContext?**
`DbContext` to centralny kontekst dostępu do danych — „most” między kodem a bazą.
Trzyma `DbSet` dla każdej encji, definiuje model (tu częściowo Fluent API), zarządza
połączeniem, cache i change trackerem oraz wykonuje `SaveChanges()` (dodawanie,
aktualizację i usuwanie). To jedyne miejsce, przez które aplikacja rozmawia z bazą.

**3. Czym `DbSet` różni się od zwykłej listy w C#?**
`DbSet<T>` to **leniwe, zapytanie oparte na bazie** (IQueryable), a nie gotowa kolekcja
w pamięci. Do bazy idzie dopiero przy materializacji (`ToList()`, `FirstOrDefault()`,
iteracji), co pozwala EF Core wygenerować wydajny SQL i stosować filtry
(`Where`/`Include`). Zwykła `List<T>` to dane już pobrane do pamięci — operacje na niej
nie generują żadnych zapytań do bazy.

**4. Dlaczego `DbContext` w aplikacji webowej powinien być Scoped?**
W MVC na jedno żądanie HTTP przypisany jest jeden scope. `DbContext` nie jest
wielowątkowy i prowadzi wewnętrzny stan (change tracker, cache). Rejestracja jako
`Scoped` gwarantuje, że w ramach jednego żądania wszystkie komponenty (kontroler,
serwis) dzielą **tę samą** instancję, a po zakończeniu żądania scope jest zamykany i
`DbContext` sprzątany. Unika to przecieków zasobów, konfliktów współbieżności i
przestarzałego stanu między żądaniami.

**5. Co robi migracja EF Core?**
Migracja to skrypt (generowany C#), który opisuje **różnicę** między poprzednim a
nowym modelem i przekłada ją na operacje DDL (CREATE/ALTER TABLE, kolumny, indeksy,
klucze). `dotnet ef database update` odtwarza sekwencję migracji na bazie, pozwalając
ewoluować schemat bez ręcznego SQL i spójnie w każdym środowisku.

**6. Dlaczego seeding powinien być idempotentny?**
Aplikacja może startować wielokrotnie (lokalnie, na CI, po restarcie). Gdyby seeding
dodawiał dane bez sprawdzenia, przy każdym starciu **duplikowałoby** się dane startowe.
Idempotentność (tutaj: `if (context.Authors.Any()) return;`) zapewnia, że dane wstępowe
dodane są co najwyżej raz — ponowne uruchomienie niczego nie zmienia.

**7. Kiedy Code First jest dobry, a kiedy lepiej Database First?**
**Code First** — gdy schema bazy jest wyprowadzana z kodu i chce się, by model C# był
źródłem prawdy: nowe projekty, szybka iteracja, migracje zarządzone przez zespół.
**Database First** — gdy baza już istnieje (np. dziedziczona, zbudowana przez analityków,
legacy), jej schema jest stabilna i nie ma jej łatwo zmieniać — wtedy generuje się model
C# z istniejącej bazy.
