using Autenthication.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Net.Http.Headers;
namespace Autenthication.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<Hospital> Hospitals => Set<Hospital>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Hospital>()
                .HasIndex(h => h.Name)
                .IsUnique();
        
        }
    
            
        
    }
}