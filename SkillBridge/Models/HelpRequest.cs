using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models
{
    public class HelpRequest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Learner name is required")]
        public string LearnerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Skill is required")]
        public string SkillRequired { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; } = string.Empty;

        // Status: Pending / Accepted / Rejected / Completed
        public string Status { get; set; } = "Pending";

        // ✅ Who accepted this request
        public int? AcceptedByStudentId { get; set; }
        public string AcceptedByName { get; set; } = string.Empty;

        // ✅ Timestamps
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }

        // ✅ Urgency: Low / Medium / High
        public string Urgency { get; set; } = "Medium";

        // ✅ Email notification sent?
        public bool NotificationSent { get; set; } = false;
    }
}