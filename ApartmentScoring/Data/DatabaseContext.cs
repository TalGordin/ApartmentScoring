using Microsoft.EntityFrameworkCore;
using ApartmentScoring.Models;

namespace ApartmentScoring.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(DbContextOptions<DatabaseContext> options)
            : base(options)
        {
        }

        public DbSet<Apartment> Apartments { get; set; } = null!;
        public DbSet<NeighborhoodRating> NeighborhoodRatings { get; set; } = null!;
        public DbSet<Param> Params { get; set; } = null!;
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Make Name the primary key for NeighborhoodRating
            modelBuilder.Entity<NeighborhoodRating>()
                .HasKey(n => n.Name);

            modelBuilder.Entity<Apartment>()
            .HasIndex(a => a.AptId)
            .IsUnique();
        }
    }
}
