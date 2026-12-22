namespace BookWormWeb.Models;

public class ReadingProgress : ITrackable
{
    public int Id { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    // Связь с книгой
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;

    // Связь с пользователем
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }

    public int CurrentPage { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime? FinishedAt { get; set; }
}
