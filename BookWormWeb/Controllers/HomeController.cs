using BookWormWeb.Data;
using BookWormWeb.Models;
using BookWormWeb.Models.Enums;
using BookWormWeb.ViewModels;
using BookWormWeb.ViewModels.Library;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BookWormWeb.Controllers;

[Authorize]
public class HomeController : Controller
{
    private readonly AppDbContext _context;

    private const int PageSize = 12;

    public HomeController(AppDbContext context)
    {
        _context = context;
    }

    // Главная страница — каталог всех книг
    public async Task<IActionResult> Index(string? search, int pageNumber = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var query = _context.Books.AsQueryable();

        // Поиск по названию и автору (без учёта регистра — ILike для PostgreSQL)
        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(b =>
                EF.Functions.ILike(b.Title, pattern) ||
                EF.Functions.ILike(b.Author, pattern));
        }

        var totalCount = await query.CountAsync();

        var books = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        // Какие из показанных книг уже стоят на полке пользователя
        var bookIds = books.Select(b => b.Id).ToList();
        var inLibraryIds = await _context.UserBooks
            .Where(ub => ub.UserId == userId && bookIds.Contains(ub.BookId))
            .Select(ub => ub.BookId)
            .ToListAsync();
        var inLibrarySet = inLibraryIds.ToHashSet();

        var viewModel = new CatalogViewModel
        {
            Books = books.Select(b => new BookListItemViewModel
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Genre = b.Genre,
                TotalPages = b.TotalPages,
                CoverUrl = b.CoverUrl,
                CoverImage = b.CoverImage,
                CoverImageType = b.CoverImageType,
                IsInLibrary = inLibrarySet.Contains(b.Id)
            }).ToList(),
            Search = search,
            PageNumber = pageNumber,
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize),
            TotalCount = totalCount
        };

        return View(viewModel);
    }

    // POST: добавить книгу из каталога на свою полку
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddToLibrary(int bookId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        var bookExists = await _context.Books.AnyAsync(b => b.Id == bookId);
        if (!bookExists)
        {
            return NotFound();
        }

        // Уникальный индекс (UserId, BookId) страхует от дублей,
        // но AnyAsync позволяет не падать с ошибкой, а тихо пропустить
        var alreadyAdded = await _context.UserBooks
            .AnyAsync(ub => ub.UserId == userId && ub.BookId == bookId);

        if (!alreadyAdded)
        {
            _context.UserBooks.Add(new UserBook
            {
                UserId = userId,
                BookId = bookId,
                Status = BookStatus.WantToRead,
                PagesRead = 0
            });
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // POST: убрать книгу с полки (сама книга в каталоге остаётся)
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveFromLibrary(int userBookId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var userBook = await _context.UserBooks
            .FirstOrDefaultAsync(ub => ub.Id == userBookId && ub.UserId == userId);

        if (userBook != null)
        {
            _context.UserBooks.Remove(userBook);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(LibraryController.MyLibrary), "Library");
    }
    public async Task<IActionResult> Details(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var book = await _context.Books
            .Include(b => b.UserBooks)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
        {
            return NotFound();
        }

        var userBook = userId == null
            ? null
            : book.UserBooks.FirstOrDefault(ub => ub.UserId == userId);

        var viewModel = new BookDetailsViewModel
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            Genre = book.Genre,
            TotalPages = book.TotalPages,
            PublishedYear = book.PublishedYear,
            Publisher = book.Publisher,
            Format = book.Format,
            Description = book.Description,
            CoverUrl = book.CoverUrl,
            CoverImage = book.CoverImage,
            CoverImageType = book.CoverImageType,
            AddedCount = book.UserBooks.Count,
            IsInLibrary = userBook != null,
            UserBookId = userBook?.Id,
            PagesRead = userBook?.PagesRead ?? 0,
            Status = userBook?.Status ?? BookStatus.WantToRead
        };

        return View(viewModel);
    }
}
