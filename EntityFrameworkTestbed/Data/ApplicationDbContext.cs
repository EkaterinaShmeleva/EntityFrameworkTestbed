using EntityFrameworkTestbed.Models;
using Microsoft.EntityFrameworkCore;

namespace EntityFrameworkTestbed.Data
{
    public class ApplicationDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
    }
}