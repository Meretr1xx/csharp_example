using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Project_tracker.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название задания")]
        [StringLength(200, MinimumLength = 3,
            ErrorMessage = "Название должно содержать от 3 до 200 символов")]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000,
            ErrorMessage = "Описание не должно превышать 2000 символов")]
        public string? Description { get; set; }

        [Required]
        public string Status { get; set; } = "To Do";

        [Required]
        public string Priority { get; set; } = "Medium";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? DueDate { get; set; }

        public int ProjectId { get; set; }

        public Project Project { get; set; } = null!;

        public int? AssignedUserId { get; set; }

        public User? AssignedUser { get; set; }

        public ICollection<Comment> Comments { get; set; }
            = new List<Comment>();
    }
}