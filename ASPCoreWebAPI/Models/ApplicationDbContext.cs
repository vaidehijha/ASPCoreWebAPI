using Microsoft.EntityFrameworkCore;

namespace ASPCoreWebAPI.Models
{
    public class ApplicationDbContext : DbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options) : base(options)

        {
        }
        public DbSet<Students> Students { get; set; }
    }
}
