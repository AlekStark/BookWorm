using BookWormWeb.Models.Enums;

namespace BookWormWeb.ViewModels.Library;

public class BookDetailsViewModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string? Genre { get; set; }
    public int? TotalPages { get; set; }
    public int? PublishedYear { get; set; }
    public string? Publisher { get; set; }
    public BookFormat Format { get; set; }
    public string? Description { get; set; }
    public string? CoverUrl { get; set; }
    public byte[]? CoverImage { get; set; }
    public string? CoverImageType { get; set; }
    public int AddedCount { get; set; }

    public bool IsInLibrary { get; set; }
    public int? UserBookId { get; set; }
    public int PagesRead { get; set; }
    public BookStatus Status { get; set; } = BookStatus.WantToRead;

    public string FormatText => string.Join(", ",
        Enum.GetValues<BookFormat>()
            .Cast<BookFormat>()
            .Where(f => f != BookFormat.None && Format.HasFlag(f))
            .Select(f => f switch
            {
                BookFormat.Paper => "бумажная",
                BookFormat.Electronic => "электронная",
                BookFormat.Audio => "аудио",
                _ => f.ToString()
            }));
}
