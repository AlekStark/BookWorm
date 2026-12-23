namespace BookWormWeb.Models;

public class Book : ITrackable
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Genre { get; set; } = string.Empty;
    public int? TotalPages { get; set; }

    // Новые поля для «Моей Библиотеки»
    public string? CoverUrl { get; set; }              // ссылка на обложку, может отсутствовать
    public byte[]? CoverImage { get; set; }            // сами данные картинки
    public string? CoverImageType { get; set; }        // MIME-тип, например image/png
    public int PagesRead { get; set; }                 // сколько страниц уже прочитано
    public BookStatus Status { get; set; } = BookStatus.WantToRead; // статус по умолчанию

    // Владелец книги (связь с пользователем)
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser? User { get; set; }
}

public enum BookStatus
{
    WantToRead,   // хочу прочитать
    Reading,      // в процессе
    Read          // прочитано
}
