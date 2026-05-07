using Microsoft.EntityFrameworkCore;
using PhotoGallery.Data;
using PhotoGallery.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// Apply migrations and seed data on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();

    if (!db.Photos.Any())
    {
        db.Photos.AddRange(
            new Photo
            {
                Title = "Západ slunce nad Vltavou",
                Description = "Nádherný západ slunce zachycený z Karlova mostu v Praze.",
                FileName = "zapad-slunce-vltava.jpg",
                FileSize = 2_457_600,
                UploadedAt = new DateTime(2024, 6, 15, 19, 30, 0, DateTimeKind.Utc),
                Category = "Krajina"
            },
            new Photo
            {
                Title = "Pražský hrad v zimě",
                Description = "Zimní pohled na Pražský hrad pokrytý sněhem.",
                FileName = "prazsky-hrad-zima.jpg",
                FileSize = 3_145_728,
                UploadedAt = new DateTime(2024, 1, 20, 10, 0, 0, DateTimeKind.Utc),
                Category = "Architektura"
            },
            new Photo
            {
                Title = "Šumavský les na podzim",
                Description = "Barevný podzimní les v Národním parku Šumava.",
                FileName = "sumavsky-les-podzim.jpg",
                FileSize = 1_835_008,
                UploadedAt = new DateTime(2024, 10, 5, 14, 15, 0, DateTimeKind.Utc),
                Category = "Příroda"
            }
        );
        db.SaveChanges();
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapRazorPages();

app.Run();
