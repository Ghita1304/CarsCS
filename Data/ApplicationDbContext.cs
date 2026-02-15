using CarsCS.Models;
using Microsoft.EntityFrameworkCore;

namespace CarsCS.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<Brand> Brands => Set<Brand>();
        public DbSet<CarModel> CarModels => Set<CarModel>();
        public DbSet<Car> Cars => Set<Car>();
        public DbSet<Seller> Sellers => Set<Seller>();
        public DbSet<Listing> Listings => Set<Listing>();

        // NOU:
        public DbSet<PredictionHistory> PredictionHistories => Set<PredictionHistory>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PredictionHistory>()
                .Property(x => x.PredictedPrice);

            modelBuilder.Entity<PredictionHistory>()
                .HasIndex(x => x.CreatedAt);
        }
    }
}
