using BookWormWeb.Models.Enums;

namespace BookWormWeb.ViewModels.Library
{
    public class UserBookViewModel
    {
        public int UserBookId { get; set; }
        public int BookId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string? CoverUrl { get; set; }
        public byte[]? CoverImage { get; set; }
        public string? CoverImageType { get; set; }
        public int? TotalPages { get; set; }
        public int PagesRead { get; set; }
        public BookStatus Status { get; set; }
    }
}
