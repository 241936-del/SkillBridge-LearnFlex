using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required")]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Department is required")]
        public string Department { get; set; } = string.Empty;

        // ✅ AUTH fields
        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = ""; // "Tutor" or "Learner"

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ✅ PROFILE — nullable so existing rows are not broken
        [StringLength(500)]
        public string? Bio { get; set; }

        [StringLength(300)]
        public string? PhotoUrl { get; set; }

        // ✅ RATING
        public double Rating { get; set; } = 0;
        public int RatingCount { get; set; } = 0;

        // ✅ MANY-TO-MANY
        public List<StudentSkill> StudentSkills { get; set; } = new();
    }
}
