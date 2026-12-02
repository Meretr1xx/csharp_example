using System.ComponentModel.DataAnnotations;
using System.Xml.Linq;

namespace Project_tracker.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Role { get; set; } = "Developer";

        // Подтверждение электронной почты
        public bool EmailConfirmed { get; set; } = false;

        // Токен для подтверждения email
        public string? EmailConfirmationToken { get; set; }

        // Срок действия токена
        public DateTime? EmailConfirmationTokenExpiresAt { get; set; }

        // Навигационные свойства
        public ICollection<Project> OwnedProjects { get; set; } = new List<Project>();
        public ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
        public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }
}
