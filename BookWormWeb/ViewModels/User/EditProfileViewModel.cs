using BookWormWeb.Validation;
using System.ComponentModel.DataAnnotations;

namespace BookWormWeb.ViewModels.User;

public class EditProfileViewModel
{
    [Required(ErrorMessage = "Введите имя")]
    [MaxLength(100, ErrorMessage = "Имя не должно превышать 100 символов")]
    [Display(Name = "Имя")]
    public string? DisplayName { get; set; }

    [MaxLength(500, ErrorMessage = "Описание не должно превышать 500 символов")]
    [Display(Name = "О себе")]
    [DataType(DataType.MultilineText)]
    public string? Bio { get; set; }

    [Display(Name = "Аватар")]
    public IFormFile? AvatarFile { get; set; }

    // Показываем текущий аватар в форме
    public string? CurrentAvatarUrl { get; set; }
}
