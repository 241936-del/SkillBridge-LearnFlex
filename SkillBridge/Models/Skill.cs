using Microsoft.EntityFrameworkCore;
namespace SkillBridge.Models
{
    public class Skill
    {
        public int Id { get; set; }

        public string SkillName { get; set; } = null!;

        public string Category { get; set; } = null!;
        public string Description { get; set; } = string.Empty;
        public List<StudentSkill> StudentSkills
        { get; set; }
    = new();
    }
}
