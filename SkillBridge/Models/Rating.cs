using System.ComponentModel.DataAnnotations;

namespace SkillBridge.Models
{
    public class Rating
    {
        public int Id { get; set; }
        

        public int Score { get; set; }

        public string Reviewer { get; set; } = "";

        public string Reviewee { get; set; } = "";

        // Who was rated
        public int RatedStudentId { get; set; }
        public string RatedStudentName { get; set; } = string.Empty;

        // Who gave the rating
        public string RatedByName { get; set; } = string.Empty;

        [Range(1, 5, ErrorMessage = "Rating must be 1–5")]
        public int Stars { get; set; } = 5;

        [StringLength(500)]
        public string Comment { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Linked help request
        public int? HelpRequestId { get; set; }
    }
}