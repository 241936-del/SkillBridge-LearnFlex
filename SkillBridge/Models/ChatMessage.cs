namespace SkillBridge.Models
{
    public class ChatMessage
    {
        public int Id { get; set; }
        public string SenderName { get; set; } = string.Empty;
        public string ReceiverName { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime SentAt { get; set; } = DateTime.Now;
        public bool IsRead { get; set; } = false;

        // Room identifier (e.g. "ali_sara" sorted alphabetically)
        public string RoomId { get; set; } = string.Empty;
    }
}