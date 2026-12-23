using BookWormWeb.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace BookWormWeb.ViewModels;

public class LibraryViewModel
{
    public List<Book> Books { get; set; } = new();
    public string? StatusFilter { get; set; }
    public int PageNumber { get; set; } = 1;
    public int TotalPages { get; set; } = 1;
    public int TotalCount { get; set; }
    public bool HasPreviousPage => PageNumber > 1;
    public bool HasNextPage => PageNumber < TotalPages;
    public List<SelectListItem> StatusOptions { get; set; } = new()
    {
        new SelectListItem { Value = "", Text = "Все" },
        new SelectListItem { Value = "WantToRead", Text = "Хочу прочитать" },
        new SelectListItem { Value = "Reading", Text = "В процессе" },
        new SelectListItem { Value = "Read", Text = "Прочитано" }
    };
}
