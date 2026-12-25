namespace BookWormWeb.ViewModels.Library;

public class CatalogViewModel
{
    public List<BookListItemViewModel> Books { get; set; } = new();

    public string? Search { get; set; }
    public int PageNumber { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }

    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
}
