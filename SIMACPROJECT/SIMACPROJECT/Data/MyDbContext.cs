using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SIMACPROJECT.Enums;
using SIMACPROJECT.ModelsHere.Domain;

namespace SIMACPROJECT.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<AppUserModel> AppUser { get; set; }
        public DbSet<AppRoleManagerModel> AppRoleManager { get; set; }
        public DbSet<AppRoleModel> AppRole { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationships

            modelBuilder.Entity<AppRoleManagerModel>(entity =>
            {
                // Composite primary key
                entity.HasKey(a => new { a.User_Id, a.Role_Id });

                // AppUserModel to AppRoleManagerModel relationship
                entity.HasOne(a => a.AppUser)
                    .WithMany()
                    .HasForeignKey(a => a.User_Id)
                    .OnDelete(DeleteBehavior.Cascade);

                // AppRoleModel to AppRoleManagerModel relationship
                entity.HasOne(a => a.AppRole)
                    .WithMany()
                    .HasForeignKey(a => a.Role_Id)
                    .OnDelete(DeleteBehavior.Cascade);

                // AppProjectModel (not implemented) to AppRoleManager relationship
                entity.HasOne(a => a.Project_Id)
                    .WithMany()
                    .HasForeignKey(a => a.Project_Id)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<AppRoleModel>()
                .Property(r => r.Name)
                .HasConversion(new EnumToStringConverter<AppUserRole>());
        }
    }
}