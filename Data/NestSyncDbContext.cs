using Microsoft.EntityFrameworkCore;
using NestSyncAPI.Models;

namespace NestSyncAPI.Data;

//chaghlto yet3ata ma l database:yekhla2 l queries
public class NestSyncDbContext : DbContext
{ 
    public NestSyncDbContext(DbContextOptions<NestSyncDbContext> options) : base(options)
    {
    }
//badon ykouno nafs esem l database w nafs esm l models
    public DbSet<User> Users { get; set; }
    public DbSet<Child> Children { get; set; }
    public DbSet<DailyReport> DailyReports { get; set; }
    public DbSet<CalendarEvent> CalendarEvents { get; set; }
    public DbSet<MediaUpload> MediaUploads { get; set; }
    public DbSet<ChatMessage> ChatMessages { get; set; }
    public DbSet<ScheduleSlot> ScheduleSlots { get; set; }
    public DbSet<MenuItem> MenuItems { get; set; }
    public DbSet<Notification> Notifications { get; set; }
}
