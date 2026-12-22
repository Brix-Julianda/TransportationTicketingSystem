using Microsoft.EntityFrameworkCore;
using UserMaintenance.Models;

namespace UserMaintenance.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Routes> Routes { get; set; }
        public DbSet<RouteList> RouteList { get; set; }
        public DbSet<Drivers> Drivers { get; set; }
    }
}