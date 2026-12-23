using System.ComponentModel.DataAnnotations;

namespace BookWormWeb.ViewModels.User;

public class ProfileViewModel
{
    public string UserName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Имя")]
    public string? DisplayName { get; set; }

    [Display(Name = "О себе")]
    public string? Bio { get; set; }

    [Display(Name = "Аватар")]
    public string? AvatarUrl { get; set; }

    [Display(Name = "С нами с")]
    public DateTime CreatedAt { get; set; }
}
