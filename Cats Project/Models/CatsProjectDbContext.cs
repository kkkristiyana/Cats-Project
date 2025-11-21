using Microsoft.EntityFrameworkCore;
namespace Cats_Project.Models
{
    public class CatsProjectDbContext : DbContext
    {
        public DbSet<Cat> Cats { get; set; }
        public CatsProjectDbContext(DbContextOptions<CatsProjectDbContext> options) : base(options)
        {

        }
    }
}
