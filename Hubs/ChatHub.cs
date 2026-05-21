using Microsoft.AspNetCore.SignalR;
using RVASS.Data;
using RVASS.Models;
using Microsoft.EntityFrameworkCore;

namespace RVASS.Hubs
{
    public class ChatHub : Hub
    {
        private readonly AppDbContext _context;

        public ChatHub(AppDbContext context)
        {
            _context = context;
        }

        public static Dictionary<int, string>
            UserConnections =
            new Dictionary<int, string>();

        public override async Task OnConnectedAsync()
        {
            var httpContext =
                Context.GetHttpContext();

            string userIdString =
                httpContext.Request.Query["userId"];

            if (!string.IsNullOrEmpty(userIdString))
            {
                int userId =
                    int.Parse(userIdString);

                UserConnections[userId]
                    = Context.ConnectionId;

                var user =
                    _context.Users
                        .FirstOrDefault(x =>
                            x.Id == userId);

                if (user != null)
                {
                    user.IsOnline = true;

                    await _context.SaveChangesAsync();
                }
            }

            await base.OnConnectedAsync();
        }
        public override async Task OnDisconnectedAsync(
            Exception? exception)
        {
            var item =
                UserConnections
                    .FirstOrDefault(x =>
                        x.Value == Context.ConnectionId);

            if (item.Key != 0)
            {
                UserConnections.Remove(item.Key);

                var user =
                    _context.Users
                        .FirstOrDefault(x =>
                            x.Id == item.Key);

                if (user != null)
                {
                    user.IsOnline = false;

                    await _context.SaveChangesAsync();
                }
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendPrivateMessage(
            int senderId,
            string senderName,
            int receiverId,
            string message)
        {
            Message newMessage = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Content = message,
                SentAt = DateTime.Now
            };

            _context.Messages.Add(newMessage);

            await _context.SaveChangesAsync();

            if (UserConnections.ContainsKey(receiverId))
            {
                string connectionId =
                    UserConnections[receiverId];

                await Clients.Client(connectionId)
                    .SendAsync(
                        "ReceiveMessage",
                        senderName,
                        message);
            }
        }

        public async Task UserTyping(
            int receiverId,
            string username)
        {
            if (UserConnections.ContainsKey(receiverId))
            {
                string connectionId =
                    UserConnections[receiverId];

                await Clients.Client(connectionId)
                    .SendAsync(
                        "ShowTyping",
                        username);
            }
        }
        public async Task JoinRoom(string roomName)
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                roomName);
        }

        public async Task SendGroupMessage(
            int roomId,
            string roomName,
            int senderId,
            string sender,
            string message)
        {
            Message newMessage = new Message
            {
                SenderId = senderId,
                RoomId = roomId,
                Content = message,
                SentAt = DateTime.Now
            };

            _context.Messages.Add(newMessage);

            await _context.SaveChangesAsync();

            await Clients.Group(roomName)
                .SendAsync(
                    "ReceiveGroupMessage",
                    sender,
                    message,
                    DateTime.Now);
        }
    }
}