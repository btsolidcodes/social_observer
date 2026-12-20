using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="Role"/> entity to the database through the Fluent API.
    /// </summary>
    public static class RoleConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="Role"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureRole(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<Role>().ToTable("Roles");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<Role>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<Role>().Property(x => x.Created).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(6);
                    modelBuilder.Entity<Role>().Property(x => x.Modified).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(7);
                    modelBuilder.Entity<Role>().Property(x => x.Removed).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(8);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<Role>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").HasColumnOrder(0);

                    modelBuilder.Entity<Role>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(6);
                    modelBuilder.Entity<Role>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(7);
                    modelBuilder.Entity<Role>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(8);
                }

                modelBuilder.Entity<Role>().Property(x => x.Description).HasColumnType("varchar(500)").IsRequired().HasColumnOrder(1);
                modelBuilder.Entity<Role>().Property(x => x.Name).HasColumnType("varchar(100)").IsRequired().HasColumnOrder(2);
                modelBuilder.Entity<Role>().Property(x => x.NormalizedName).HasColumnType("varchar(100)").IsRequired().HasColumnOrder(3);
                modelBuilder.Entity<Role>().Property(x => x.ConcurrencyStamp).HasColumnType("varchar(500)").IsRequired().HasColumnOrder(4);
                modelBuilder.Entity<Role>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(5);

                modelBuilder.Entity<Role>().HasMany(x => x.RolesClaims).WithOne(y => y.Role);
                modelBuilder.Entity<Role>().HasMany(x => x.UsersRoles).WithOne(y => y.Role);

                modelBuilder.Entity<Role>().HasIndex(x => x.Id).IsUnique();
                modelBuilder.Entity<Role>().HasIndex(x => x.NormalizedName).IsUnique();
            }

            return modelBuilder;
        }
    }
}
