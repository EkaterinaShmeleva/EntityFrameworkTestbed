using EntityFrameworkTestbed.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkTestbed.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //fluent api
            modelBuilder.Entity<Product>(p =>
            {

                p.Property(p => p.Price).HasColumnType("decimal").HasPrecision(2);
                
                // Relationships
                p.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId);
            });
        }
    }
}