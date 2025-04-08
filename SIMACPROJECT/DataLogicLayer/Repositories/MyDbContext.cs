using Microsoft.EntityFrameworkCore;
using SIMACPROJECT.ModelsHere.Domain;

namespace SIMACPROJECT.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<AppUserModel> AppUser { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}