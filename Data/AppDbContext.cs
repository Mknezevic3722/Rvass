using Microsoft.EntityFrameworkCore;
using RVASS.Models;
using System.Collections.Generic;

namespace RVASS.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }

        public DbSet<Message> Messages { get; set; }

        public DbSet<ChatRoom> ChatRooms { get; set; }

        public DbSet<ChatRoomMember> ChatRoomMembers { get; set; }
    }
}