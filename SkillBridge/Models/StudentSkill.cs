namespace SkillBridge.Models
{
    public class StudentSkill
    {
        public int StudentId { get; set; }

        public Student Student { get; set; } = new();

        public int SkillId { get; set; }

        public Skill Skill { get; set; } = new();
    }
}