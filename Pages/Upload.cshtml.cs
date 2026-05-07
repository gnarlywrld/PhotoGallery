using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using PhotoGallery.Data;
using PhotoGallery.Models;

namespace PhotoGallery.Pages;

public class UploadModel : PageModel
{
    private static readonly HashSet<string> AllowedExtensions =
        new(StringComparer.OrdinalIgnoreCase) { ".jpg", ".jpeg", ".png", ".gif", ".webp" };

    private const long MaxFileSizeBytes = 10 * 1024 * 1024; // 10 MB

    private readonly AppDbContext _db;
    private readonly IWebHostEnvironment _env;

    public UploadModel(AppDbContext db, IWebHostEnvironment env)
    {
        _db = db;
        _env = env;
    }

    // ── Bound properties ────────────────────────────────────────────────────

    [BindProperty]
    [Required(ErrorMessage = "Název fotografie je povinný.")]
    [MaxLength(100, ErrorMessage = "Název může mít nejvýše 100 znaků.")]
    [Display(Name = "Název")]
    public string Title { get; set; } = string.Empty;

    [BindProperty]
    [MaxLength(1000, ErrorMessage = "Popis může mít nejvýše 1 000 znaků.")]
    [Display(Name = "Popis")]
    public string? Description { get; set; }

    [BindProperty]
    [Display(Name = "Kategorie")]
    public string? Category { get; set; }

    [BindProperty]
    [Display(Name = "Fotografie")]
    public IFormFile? Photo { get; set; }

    // ── Static data ─────────────────────────────────────────────────────────

    public static readonly IReadOnlyList<string> Categories =
        ["Příroda", "Architektura", "Lidé", "Sport", "Ostatní"];

    // ── Handlers ────────────────────────────────────────────────────────────

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        ValidateFile();

        if (!ModelState.IsValid)
            return Page();

        // Generate a collision-free filename
        var ext = Path.GetExtension(Photo!.FileName).ToLowerInvariant();
        var savedName = $"{Guid.NewGuid()}{ext}";
        var uploadsDir = Path.Combine(_env.WebRootPath, "uploads");
        Directory.CreateDirectory(uploadsDir);

        await using (var stream = new FileStream(Path.Combine(uploadsDir, savedName), FileMode.Create))
            await Photo.CopyToAsync(stream);

        var photo = new Photo
        {
            Title       = Title.Trim(),
            Description = string.IsNullOrWhiteSpace(Description) ? null : Description.Trim(),
            FileName    = savedName,
            FileSize    = Photo.Length,
            Category    = string.IsNullOrWhiteSpace(Category) ? null : Category,
            UploadedAt  = DateTime.UtcNow,
        };

        _db.Photos.Add(photo);
        await _db.SaveChangesAsync();

        TempData["SuccessMessage"] = $"Fotografie \"{photo.Title}\" byla úspěšně nahrána.";
        return RedirectToPage("/Gallery/Index");
    }

    // ── Helpers ─────────────────────────────────────────────────────────────

    private void ValidateFile()
    {
        if (Photo is null || Photo.Length == 0)
        {
            ModelState.AddModelError(nameof(Photo), "Vyberte prosím fotografii.");
            return;
        }

        var ext = Path.GetExtension(Photo.FileName);
        if (!AllowedExtensions.Contains(ext))
            ModelState.AddModelError(nameof(Photo),
                "Nepodporovaný formát souboru. Povolené formáty: JPEG, PNG, GIF, WebP.");

        if (Photo.Length > MaxFileSizeBytes)
            ModelState.AddModelError(nameof(Photo),
                $"Soubor je příliš velký ({Photo.Length / 1_048_576.0:F1} MB). Maximální povolená velikost je 10 MB.");
    }
}
