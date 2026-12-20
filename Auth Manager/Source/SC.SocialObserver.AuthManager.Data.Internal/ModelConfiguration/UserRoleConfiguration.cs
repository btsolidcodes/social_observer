using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="UserRole"/> entity to the database through the Fluent API.
    /// </summary>
    public static class UserRoleConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="UserRole"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureUserRole(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<UserRole>().ToTable("UsersRoles");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<UserRole>().HasKey(x => x.Id);
                    modelBuilder.Entity<UserRole>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);
                    modelBuilder.Entity<UserRole>().Property(x => x.UserId).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(1);
                    modelBuilder.Entity<UserRole>().Property(x => x.RoleId).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(2);

                    modelBuilder.Entity<UserRole>().Property(x => x.Created).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(4);
                    modelBuilder.Entity<UserRole>().Property(x => x.Modified).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired(false).HasColumnOrder(5);
                    modelBuilder.Entity<UserRole>().Property(x => x.Removed).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired(false).HasColumnOrder(6);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<UserRole>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").HasColumnOrder(0);
                    modelBuilder.Entity<UserRole>().Property(x => x.UserId).HasColumnType("uniqueidentifier").HasColumnOrder(1);
                    modelBuilder.Entity<UserRole>().Property(x => x.RoleId).HasColumnType("uniqueidentifier").HasColumnOrder(2);

                    modelBuilder.Entity<UserRole>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(4);
                    modelBuilder.Entity<UserRole>().Property(x => x.Modified).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired(false).HasColumnOrder(5);
                    modelBuilder.Entity<UserRole>().Property(x => x.Removed).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired(false).HasColumnOrder(6);
                }

                modelBuilder.Entity<UserRole>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(3);

                modelBuilder.Entity<UserRole>().HasOne(x => x.User).WithMany(y => y.UsersRoles).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);
                modelBuilder.Entity<UserRole>().HasOne(x => x.Role).WithMany(y => y.UsersRoles).HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<UserRole>().HasIndex(x => x.Id).IsUnique();
                modelBuilder.Entity<UserRole>().HasIndex(x => new { x.UserId, x.RoleId }).IsUnique();
            }

            return modelBuilder;
        }
    }
}
