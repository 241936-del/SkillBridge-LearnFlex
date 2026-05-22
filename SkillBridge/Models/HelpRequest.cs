using Microsoft.EntityFrameworkCore;
namespace SkillBridge.Models
{
    public class HelpRequest
    {
        public int Id { get; set; }

        public string LearnerName { get; set; } = null!;

        public string SkillRequired { get; set; } = null!;

        public string Message { get; set; } = null!;

        public string Status { get; set; } = null!;
    }
}
