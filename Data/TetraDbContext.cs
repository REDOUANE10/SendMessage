
using Microsoft.EntityFrameworkCore;
using MonApiCore.Model;

namespace MonApiCore.Data
{
    public class TetraDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<Unit> Units { get; set; }
        public TetraDbContext(DbContextOptions<TetraDbContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Exemple : Un Incident a plusieurs Messages
            modelBuilder.Entity<Message>()
              .HasOne(m => m.Incident)
              .WithMany(i => i.Messages)
              .HasForeignKey(m => m.IncidentId)
              .OnDelete(DeleteBehavior.Cascade); // ou Restrict, selon ton besoin;


        }

    }
}