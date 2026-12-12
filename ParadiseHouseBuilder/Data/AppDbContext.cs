using Microsoft.EntityFrameworkCore;
using ParadiseHouseBuilder.Models;

namespace ParadiseHouseBuilder.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<HouseModel> Houses { get; set; }
        public DbSet<ProductModel> Products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HouseModel>()
                .HasMany(h => h.Products)
                .WithOne()
                .HasForeignKey(p => p.HouseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
