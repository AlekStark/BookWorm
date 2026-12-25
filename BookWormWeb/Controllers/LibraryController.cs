using BookWormWeb.Data;
using BookWormWeb.Models;
using BookWormWeb.Models.Enums;
using BookWormWeb.Services;
using BookWormWeb.ViewModels;
using BookWormWeb.ViewModels.Library;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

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

    // Основной экран библиотеки — полка текущего пользователя
    public async Task<IActionResult> MyLibrary(string? statusFilter, int pageNumber = 1)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var query = _context.UserBooks
            .Include(ub => ub.Book)
            .Where(ub => ub.UserId == userId)
            .AsQueryable();

        if (!string.IsNullOrEmpty(statusFilter) &&
            Enum.TryParse<BookStatus>(statusFilter, ignoreCase: true, out var status))
        {
            query = query.Where(ub => ub.Status == status);
        }

        var totalCount = await query.CountAsync();

        var userBooks = await query
            .OrderByDescending(ub => ub.CreatedAt)
            .Skip((pageNumber - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

        var viewModel = new LibraryViewModel
        {
            Books = userBooks.Select(ub => new UserBookViewModel
            {
                UserBookId = ub.Id,
                BookId = ub.BookId,
                Title = ub.Book.Title,
                Author = ub.Book.Author,
                CoverUrl = ub.Book.CoverUrl,
                CoverImage = ub.Book.CoverImage,
                CoverImageType = ub.Book.CoverImageType,
                TotalPages = ub.Book.TotalPages,
                PagesRead = ub.PagesRead,
                Status = ub.Status
            }).ToList(),
            StatusFilter = statusFilter,
            PageNumber = pageNumber,
            TotalPages = (int)Math.Ceiling(totalCount / (double)PageSize),
            TotalCount = totalCount
        };

        return View(viewModel);
    }

    // GET: форма добавления книги.
    // search приходит из главной: пользователь не нашёл книгу в каталоге
    // и кликнул «Добавить „запрос“ вручную» — название предзаполняется
    [HttpGet]
    public IActionResult AddBook(string? search)
    {
        var model = new AddBookViewModel();

        if (!string.IsNullOrWhiteSpace(search))
        {
            model.Title = search.Trim();
        }

        return View(model);
    }

    // POST: книга уходит в общий каталог и сразу ставится на полку добавившему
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

        // Склеиваем выбранные форматы в одно флаговое значение:
        // Paper + Audio → BookFormat.Paper | BookFormat.Audio = 5
        var format = model.SelectedFormats.Aggregate(
            BookFormat.None,
            (acc, f) => acc | f);

        // 1. Книга попадает в общий каталог — без пользователя и без прогресса
        var book = new Book
        {
            Title = model.Title,
            Author = model.Author,
            Genre = model.Genre ?? string.Empty,
            TotalPages = model.TotalPages,
            CoverUrl = model.CoverUrl,
            CoverImage = coverImage,
            CoverImageType = coverImageType,

            // Расширенные поля книги
            PublishedYear = model.PublishedYear,
            Publisher = model.Publisher,
            Format = format,
            Description = model.Description
        };
        _context.Books.Add(book);
        await _context.SaveChangesAsync(); // нужен book.Id для связи

        // 2. И сразу ставится на полку добавившего — с его статусом, прогресс с нуля
        _context.UserBooks.Add(new UserBook
        {
            UserId = userId,
            BookId = book.Id,
            Status = model.Status,
            PagesRead = 0
        });
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(MyLibrary));
    }

    // POST: обновление прогресса чтения и статуса прямо с карточки
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateProgress(int userBookId, int? pagesRead, BookStatus? status)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        // Ищем запись полки строго текущего пользователя — чужую не тронем
        var userBook = await _context.UserBooks
            .Include(ub => ub.Book)
            .FirstOrDefaultAsync(ub => ub.Id == userBookId && ub.UserId == userId);

        if (userBook == null)
        {
            return NotFound();
        }

        // Обновляем страницы, если поле заполнено
        if (pagesRead.HasValue && userBook.Book.TotalPages.HasValue)
        {
            // Зажимаем значение в допустимый диапазон: 0..TotalPages
            userBook.PagesRead = Math.Clamp(pagesRead.Value, 0, userBook.Book.TotalPages.Value);
        }
        else if (pagesRead.HasValue)
        {
            // Если всего страниц не указано — просто не даём отрицательных значений
            userBook.PagesRead = Math.Max(0, pagesRead.Value);
        }

        // Обновляем статус
        if (status.HasValue)
        {
            userBook.Status = status.Value;
        }

        // Автоматическая логика статуса
        if (userBook.Book.TotalPages.HasValue && userBook.PagesRead >= userBook.Book.TotalPages.Value)
        {
            userBook.Status = BookStatus.Read;
        }
        else if (userBook.PagesRead > 0 && userBook.Status == BookStatus.WantToRead)
        {
            userBook.Status = BookStatus.Reading;
        }

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(MyLibrary));
    }
}
