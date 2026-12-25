using BookWormWeb.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace BookWormWeb.ViewModels;

public class AddBookViewModel
{
    [Required(ErrorMessage = "Укажите название книги")]
    [StringLength(200, ErrorMessage = "Название не должно превышать 200 символов")]
    [Display(Name = "Название")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Укажите автора")]
    [StringLength(150, ErrorMessage = "Имя автора не должно превышать 150 символов")]
    [Display(Name = "Автор")]
    public string Author { get; set; } = string.Empty;

    [StringLength(50)]
    [Display(Name = "Жанр")]
    public string? Genre { get; set; }

    [Range(1, 10000, ErrorMessage = "Количество страниц должно быть от 1 до 10000")]
    [Display(Name = "Всего страниц")]
    public int? TotalPages { get; set; }

    [Display(Name = "Статус")]
    public BookStatus Status { get; set; } = BookStatus.WantToRead;

    [Url(ErrorMessage = "Введите корректную ссылку на изображение")]
    [Display(Name = "Ссылка на обложку")]
    public string? CoverUrl { get; set; }

    [Display(Name = "Обложка (файл)")]
    public IFormFile? CoverFile { get; set; }

    [Display(Name = "Год издания")]
    [Range(1450, 2100, ErrorMessage = "Укажите корректный год издания")]
    public int? PublishedYear { get; set; }

    [Display(Name = "Издательство")]
    [StringLength(100, ErrorMessage = "Не больше 100 символов")]
    public string? Publisher { get; set; }

    [Display(Name = "Формат")]
    public BookFormat[] SelectedFormats { get; set; } = Array.Empty<BookFormat>();

    [Display(Name = "Краткое описание")]
    [StringLength(2000, ErrorMessage = "Описание не длиннее 2000 символов")]
    [DataType(DataType.MultilineText)]
    public string? Description { get; set; }

    // Список статусов для выпадающего списка
    public List<SelectListItem> StatusOptions { get; set; } = new()
    {
        new SelectListItem { Value = "WantToRead", Text = "Хочу прочитать" },
        new SelectListItem { Value = "Reading", Text = "В процессе" },
        new SelectListItem { Value = "Read", Text = "Прочитано" }
    };
}
