namespace BookWormWeb.ViewModels.Library
{
    public class BookListItemViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string? Genre { get; set; }
        public int? TotalPages { get; set; }
        public string? CoverUrl { get; set; }
        public byte[]? CoverImage { get; set; }
        public string? CoverImageType { get; set; }

        public bool IsInLibrary { get; set; }
    }
}
