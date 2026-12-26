using CourseLibrary.Data;
using CourseLibrary.Models;
using CourseLibrary.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// DbContext rejestrowany przez AddDbContext — zakres życia Scoped (jedna instancja
// na żądanie HTTP). Connection string pochodzi z appsettings.json.
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Brak connection string 'DefaultConnection' w appsettings.json.")));

// Serwis biblioteczny (reguły biznesowe) — też Scoped, dzieli DbContext z kontrolerem.
builder.Services.AddScoped<ILibraryService, LibraryService>();

var app = builder.Build();

// Przy starcie: upewnij się, że migracje są zaaplikowane (baza istnieje),
// a potem uzupełnij dane startowe. Seeder jest idempotentny,
// więc ponowne uruchomienie aplikacji nie dubluje danych.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    db.Database.Migrate();
    DbSeeder.Seed(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
