using DataAccessLayer.Domain;
using Microsoft.EntityFrameworkCore;


namespace DataAccessLayer.Data
{
    public class MyDbContext : DbContext
    {
        public MyDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<AccountModel> Account { get; set; }
        public DbSet<RoleManagerModel> RoleManager { get; set; }
        public DbSet<RoleModel> Role { get; set; }
        public DbSet<LogModel> Log { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relationships

            modelBuilder.Entity<RoleManagerModel>(entity =>
            {
                // Composite primary key
                entity.HasKey(a => new { a.User_Id, a.Project_Id });

                // AppUserModel to AppRoleManagerModel relationship
                entity.HasOne(a => a.Account)
                    .WithMany()
                    .HasForeignKey(a => a.User_Id)
                    .OnDelete(DeleteBehavior.Cascade);

                // AppRoleModel to AppRoleManagerModel relationship
                entity.HasOne(a => a.Role)
                    .WithMany()
                    .HasForeignKey(a => a.Role_Id)
                    .OnDelete(DeleteBehavior.Cascade);

                // AppProjectModel (not implemented) to AppRoleManager relationship
                /*entity.HasOne(a => a.Project_Id)
                    .WithMany()
                    .HasForeignKey(a => a.Project_Id)
                    .OnDelete(DeleteBehavior.Cascade);*/
            });
            
            modelBuilder.Entity<LogModel>()
                .HasOne(l => l.Account)
                .WithMany() // Adjust with `.WithMany(a => a.Logs)` if you want a collection in AccountModel
                .HasForeignKey(l => l.Account_Id)
                .OnDelete(DeleteBehavior.Cascade);



            // Add this if we want to add Custom Roles, then it needs to be adjusted also of course
            //modelBuilder.Entity<AppRoleModel>()
            //    .Property(r => r.Name)
            //    .HasConversion(new EnumToStringConverter<AppUserRole>());
        }
    }
}