using System.Security.Claims;
using BookWormWeb.Data;
using BookWormWeb.Models;
using BookWormWeb.Services;
using BookWormWeb.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookWormWeb.Controllers;

[Authorize]
public class LibraryController : Controller
{
    private readonly AppDbContext _context;
    private readonly ImageService _imageCompression;

    public LibraryController(AppDbContext context, ImageService imageCompression)
    {
        _context = context;
        _imageCompression = imageCompression;
    }

    private const int PageSize = 12;

    // Старый Index просто редиректит на MyLibrary, чтобы старые ссылки не ломались
    public IActionResult Index() => RedirectToAction(nameof(MyLibrary));

    // Основной экран библиотеки
    public async Task<IActionResult> MyLibrary(string? statusFilter, int pageNumber = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var query = _context.Books
            .Where(b => b.UserId == userId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(statusFilter) &&
            Enum.TryParse<BookStatus>(statusFilter, ignoreCase: true, out var status))
        {
            query = query.Where(b => b.Status == status);
        }

        var totalCount = await query.CountAsync();

        var books = await query
            .OrderByDescending(b => b.CreatedAt)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new LibraryViewModel
        {
            Books = books,
            StatusFilter = statusFilter,
            PageNumber = pageNumber,
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize),
            TotalCount = totalCount
        };

        return View(viewModel);
    }

    // GET: форма добавления книги
    [HttpGet]
    public IActionResult AddBook()
    {
        return View(new AddBookViewModel());
    }

    // POST: сохранение книги
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddBook(AddBookViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
        {
            return RedirectToAction("Login", "Account");
        }

        byte[]? coverImage = null;
        string? coverImageType = null;

        if (model.CoverFile != null && model.CoverFile.Length > 0)
        {
            // Проверяем тип файла
            var allowedTypes = new[] { "image/jpeg", "image/png", "image/webp" };
            if (!allowedTypes.Contains(model.CoverFile.ContentType))
            {
                ModelState.AddModelError("CoverFile", "Допустимы только JPG, PNG или WebP");
                return View(model);
            }

            // Ограничение размера до сжатия — 10 МБ (после сжатия будет 30–100 КБ)
            if (model.CoverFile.Length > 10 * 1024 * 1024)
            {
                ModelState.AddModelError("CoverFile", "Файл слишком большой (максимум 10 МБ)");
                return View(model);
            }

            try
            {
                using var inputStream = model.CoverFile.OpenReadStream();
                coverImage = _imageCompression.CompressToJpeg(inputStream, maxWidth: 400, quality: 80);
                coverImageType = "image/jpeg";
            }
            catch (InvalidDataException)
            {
                ModelState.AddModelError("CoverFile", "Файл повреждён или не является изображением");
                return View(model);
            }
        }

        var book = new Book
        {
            Title = model.Title,
            Author = model.Author,
            Genre = model.Genre ?? string.Empty,
            TotalPages = model.TotalPages,
            PagesRead = model.PagesRead,
            Status = model.Status,
            CoverUrl = model.CoverUrl,
            CoverImage = coverImage,
            CoverImageType = coverImageType,
            UserId = userId
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(MyLibrary));
    }
    // POST: обновление прогресса чтения и статуса прямо с карточки
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProgress(int bookId, int? pagesRead, BookStatus? status)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Ищем книгу строго среди книг текущего пользователя — чужую не тронем
        var book = await _context.Books
            .FirstOrDefaultAsync(b => b.Id == bookId && b.UserId == userId);

        if (book == null)
        {
            return NotFound();
        }

        // Обновляем страницы, если поле заполнено и.getTotalPages известен
        if (pagesRead.HasValue && book.TotalPages.HasValue)
        {
            // Зажимаем значение в допустимый диапазон: 0..TotalPages
            book.PagesRead = Math.Clamp(pagesRead.Value, 0, book.TotalPages.Value);
        }
        else if (pagesRead.HasValue)
        {
            // Если всего страниц не указано — просто не даём отрицательных значений
            book.PagesRead = Math.Max(0, pagesRead.Value);
        }

        // Обновляем статус
        if (status.HasValue)
        {
            book.Status = status.Value;
        }

        // Автоматическая логика статуса
        if (book.TotalPages.HasValue && book.PagesRead >= book.TotalPages.Value)
        {
            book.Status = BookStatus.Read;
        }
        else if (book.PagesRead > 0 && book.Status == BookStatus.WantToRead)
        {
            book.Status = BookStatus.Reading;
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(MyLibrary));
    }

}
