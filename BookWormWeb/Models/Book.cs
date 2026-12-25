using BookWormWeb.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BookWormWeb.Models;

public class Book : ITrackable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [Required, StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string Author { get; set; } = string.Empty;

    [StringLength(50)]
    public string Genre { get; set; } = string.Empty;
    public int? PublishedYear { get; set; }          
    public string? Publisher { get; set; }
    [Display(Name = "Формат")]
    public BookFormat Format { get; set; } = BookFormat.None;
    public string? Description { get; set; }         

    public int? TotalPages { get; set; }

    public string? CoverUrl { get; set; }
    public byte[]? CoverImage { get; set; }
    public string? CoverImageType { get; set; }

    public List<UserBook> UserBooks { get; set; } = new();
}


