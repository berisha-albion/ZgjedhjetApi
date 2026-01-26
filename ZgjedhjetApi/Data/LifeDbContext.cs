using Microsoft.EntityFrameworkCore;
using ZgjedhjetApi.Models.Entities;
using ZgjedhjetApi.Enums;

namespace ZgjedhjetApi.Data
{
    // YOUR CODE HERE
    public class LifeDbContext : DbContext
    {
        public LifeDbContext(DbContextOptions<LifeDbContext> options) : base(options)
        {
        }

        public DbSet<Zgjedhjet> Zgjedhjet { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Zgjedhjet>()
                .Property(e => e.Kategoria)
                .HasConversion<string>();

            modelBuilder.Entity<Zgjedhjet>()
                .Property(e => e.Komuna)
                .HasConversion<string>();

            base.OnModelCreating(modelBuilder);
        }
    }
}
