using Microsoft.AspNetCore.Mvc;
using RVASS.Data;

namespace RVASS.Controllers
{
    public class ChatController : Controller
    {
        private readonly AppDbContext _context;

        public ChatController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            int? userId =
                HttpContext.Session.GetInt32(
                    "UserId");

            if (userId == null)
            {
                return RedirectToAction(
                    "Login",
                    "Account");
            }

            ViewBag.CurrentUser =
                HttpContext.Session.GetString(
                    "Username");

            ViewBag.CurrentUserId =
                userId.Value;

            var users = _context.Users
                .Where(x => x.Id != userId.Value)
                .Select(u => new
                {
                    User = u,

                    LastMessage = _context.Messages
                        .Where(m =>
                            (m.SenderId == userId.Value
                            && m.ReceiverId == u.Id)

                            ||

                            (m.SenderId == u.Id
                            && m.ReceiverId == userId.Value))
                        .OrderByDescending(m => m.SentAt)
                        .FirstOrDefault()
                })
                .ToList();

            ViewBag.UsersWithMessages = users;

            return View(
                users.Select(x => x.User).ToList());
        }

        public IActionResult GetMessages(
            int otherUserId)
        {
            int currentUserId =
                HttpContext.Session
                    .GetInt32("UserId")
                    .Value;

            var messages =
                _context.Messages
                    .Where(x =>
                        (x.SenderId == currentUserId
                        && x.ReceiverId == otherUserId)

                        ||

                        (x.SenderId == otherUserId
                        && x.ReceiverId == currentUserId))
                    .OrderBy(x => x.SentAt)
                    .ToList();

            return Json(messages);
        }
        public IActionResult GetRoomMessages(
            int roomId)
        {
            var messages =
                _context.Messages
                    .Where(x =>
                        x.RoomId == roomId)
                    .OrderBy(x =>
                        x.SentAt)
                    .Select(x => new
                    {
                        x.Content,
                        x.SenderId,
                        x.SentAt,
                        SenderName =
                            _context.Users
                                .Where(u =>
                                    u.Id == x.SenderId)
                                .Select(u =>
                                    u.Username)
                                .FirstOrDefault()
                    })
                    .ToList();

            return Json(messages);
        }
        [HttpGet]
        public IActionResult CreateRoom()
        {
            var users = _context.Users.ToList();

            ViewBag.Users = users;

            return View();
        }

        [HttpPost]
        public IActionResult CreateRoom(
            RVASS.ViewModels.CreateRoomViewModel model)
        {
            int currentUserId =
                HttpContext.Session
                    .GetInt32("UserId")
                    .Value;

            var room = new Models.ChatRoom
            {
                Name = model.Name,
                CreatedBy = currentUserId
            };

            _context.ChatRooms.Add(room);

            _context.SaveChanges();

            List<int> allMembers =
                model.SelectedUsers ?? new List<int>();

            allMembers.Add(currentUserId);

            foreach (var userId in allMembers)
            {
                Models.ChatRoomMember member =
                    new Models.ChatRoomMember
                    {
                        RoomId = room.Id,
                        UserId = userId
                    };

                _context.ChatRoomMembers.Add(member);
            }

            _context.SaveChanges();

            return RedirectToAction("Rooms");
        }

        public IActionResult Rooms()
        {
            int currentUserId =
                HttpContext.Session
                    .GetInt32("UserId")
                    .Value;

            var roomIds =
                _context.ChatRoomMembers
                    .Where(x =>
                        x.UserId == currentUserId)
                    .Select(x => x.RoomId)
                    .ToList();

            var rooms =
                _context.ChatRooms
                    .Where(x =>
                        roomIds.Contains(x.Id))
                    .ToList();

            return View(rooms);
        }

        public IActionResult RoomChat(int id)
        {
            var room =
                _context.ChatRooms
                    .FirstOrDefault(x => x.Id == id);

            return View(room);
        }
    }
}