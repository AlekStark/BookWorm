using Microsoft.AspNetCore.Identity;

namespace BookWormWeb.Models;

public class ApplicationUser : IdentityUser, ITrackable
{
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<ReadingProgress> ReadingProgress { get; set; } = [];
}
