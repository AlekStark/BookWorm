using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BookWormWeb.Models;

public class ApplicationUser : IdentityUser, ITrackable
{
    // --- Профиль ---
    [MaxLength(100)]
    public string? DisplayName { get; set; }

    [MaxLength(500)]
    public string? Bio { get; set; }

    [Display(Name = "Аватар")]
    [MaxLength(2048)]
    public string? AvatarUrl { get; set; }

    // --- Трекинг (из ITrackable) ---
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // --- Связи ---
    public ICollection<ReadingProgress> ReadingProgress { get; set; } = [];
}
