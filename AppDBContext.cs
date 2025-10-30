using Microsoft.EntityFrameworkCore;
using NotesApp.Models;

namespace NotesApp
{
    public sealed class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Note> Notes => Set<Note>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<User>(e =>
            {
                e.Property(u => u.Name).IsRequired();
                e.Property(u => u.Email);
            });

            b.Entity<Note>(e =>
            {
                e.Property(n => n.Title).IsRequired();
                e.Property(n => n.Content).IsRequired();
                e.Property(n => n.Priority).HasConversion<int>();

                e.HasOne(n => n.User)
                 .WithMany(u => u.Notes)
                 .HasForeignKey(n => n.UserId)
                 .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}