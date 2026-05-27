using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SkillBridge.Data;
using SkillBridge.Models;

namespace SkillBridge.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IDbContextFactory<ApplicationDbContext> _dbFactory;

        public ChatHub(
            IDbContextFactory<ApplicationDbContext> dbFactory)
        {
            _dbFactory = dbFactory;
        }

        // JOIN ROOM
        public async Task JoinRoom(string roomId)
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                roomId);
        }

        // LEAVE ROOM
        public async Task LeaveRoom(string roomId)
        {
            await Groups.RemoveFromGroupAsync(
                Context.ConnectionId,
                roomId);
        }

        // SEND MESSAGE
        public async Task SendMessage(
            string roomId,
            string senderName,
            string receiverName,
            string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            using var db =
                await _dbFactory.CreateDbContextAsync();

            var chatMessage = new ChatMessage
            {
                RoomId = roomId,
                SenderName = senderName,
                ReceiverName = receiverName,
                Message = message,
                SentAt = DateTime.Now
            };

            // SAVE MESSAGE
            db.ChatMessages.Add(chatMessage);

            await db.SaveChangesAsync();

            // SEND TO ROOM
            await Clients.Group(roomId)
                .SendAsync(
                    "ReceiveMessage",
                    chatMessage.SenderName,
                    chatMessage.Message,
                    chatMessage.SentAt.ToString("yyyy-MM-dd HH:mm:ss")
                );
        }

        // TYPING INDICATOR
        public async Task Typing(
            string roomId,
            string userName)
        {
            await Clients.OthersInGroup(roomId)
                .SendAsync("UserTyping", userName);
        }

        public override async Task OnDisconnectedAsync(
            Exception? exception)
        {
            await base.OnDisconnectedAsync(exception);
        }
    }
}