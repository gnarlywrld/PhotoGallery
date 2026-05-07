using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using PhotoGallery.Data;
using PhotoGallery.Models;

namespace PhotoGallery.Pages.Gallery;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public IndexModel(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    public IReadOnlyList<PhotoViewModel> Photos { get; private set; } = [];
    public IReadOnlyList<string> Categories { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var photos = await _db.Photos
            .OrderByDescending(p => p.UploadedAt)
            .ToListAsync();

        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");

        Photos = photos
            .Select(p => new PhotoViewModel(
                p,
                HasFile: !string.IsNullOrEmpty(p.FileName)
                         && System.IO.File.Exists(Path.Combine(uploadsDir, p.FileName))))
            .ToList();

        Categories = photos
            .Where(p => !string.IsNullOrWhiteSpace(p.Category))
            .Select(p => p.Category!)
            .Distinct()
            .OrderBy(c => c)
            .ToList();
    }

    public static string FormatFileSize(long bytes) => bytes switch
    {
        0 => "–",
        < 1_024 => $"{bytes} B",
        < 1_048_576 => $"{bytes / 1024.0:F1} KB",
        _ => $"{bytes / 1_048_576.0:F1} MB"
    };
}

public record PhotoViewModel(Photo Photo, bool HasFile);
