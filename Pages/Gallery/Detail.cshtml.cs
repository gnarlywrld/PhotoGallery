using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoGallery.Data;
using PhotoGallery.Models;

namespace PhotoGallery.Pages.Gallery;

public class DetailModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public DetailModel(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public Photo Photo { get; private set; } = default!;
    public bool HasFile { get; private set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var photo = await _db.Photos.FindAsync(id);
        if (photo is null)
            return NotFound();

        Photo = photo;
        HasFile = !string.IsNullOrEmpty(photo.FileName)
                  && System.IO.File.Exists(Path.Combine(_env.WebRootPath, "uploads", photo.FileName));

        return Page();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var photo = await _db.Photos.FindAsync(id);
        if (photo is null)
            return NotFound();

        if (!string.IsNullOrEmpty(photo.FileName))
        {
            var filePath = Path.Combine(_env.WebRootPath, "uploads", photo.FileName);
            if (System.IO.File.Exists(filePath))
                System.IO.File.Delete(filePath);
        }

        _db.Photos.Remove(photo);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Fotografie \"{photo.Title}\" byla úspěšně smazána.";
        return RedirectToPage("/Gallery/Index");
    }

    public static string FormatFileSize(long bytes) => bytes switch
    {
        0 => "–",
        < 1_024 => $"{bytes} B",
        < 1_048_576 => $"{bytes / 1024.0:F1} KB",
        _ => $"{bytes / 1_048_576.0:F1} MB"
    };
}
