using Microsoft.EntityFrameworkCore;  

namespace RVASS.Models
{
    [Index(nameof(Username), IsUnique = true)] 
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public bool IsOnline { get; set; }
    }
}