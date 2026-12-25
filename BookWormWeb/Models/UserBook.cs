using BookWormWeb.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace BookWormWeb.Models
{
    // Models/UserBook.cs — экземпляр книги у пользователя
    public class UserBook: ITrackable
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        [Required]
        public string UserId { get; set; } = string.Empty;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public BookStatus Status { get; set; } = BookStatus.WantToRead;
        public int PagesRead { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }

}
