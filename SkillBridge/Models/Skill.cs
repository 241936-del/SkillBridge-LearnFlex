using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models
{
    public class Skill
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Skill name is required")]
        [StringLength(100)]
        public string SkillName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Category is required")]
        public string Category { get; set; } = string.Empty;

        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        // Navigation for many-to-many
        public List<StudentSkill> StudentSkills { get; set; } = new();
    }
}
