using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="User"/> entity to the database through the Fluent API.
    /// </summary>
    public static class UserConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="User"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureUser(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<User>().ToTable("Users");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<User>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);
                    modelBuilder.Entity<User>().Property(x => x.ApplicationId).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(4);

                    modelBuilder.Entity<User>().Property(x => x.Created).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(5);
                    modelBuilder.Entity<User>().Property(x => x.Modified).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(6);
                    modelBuilder.Entity<User>().Property(x => x.Removed).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(7);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<User>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").HasColumnOrder(0);
                    modelBuilder.Entity<User>().Property(x => x.ApplicationId).HasColumnType("uniqueidentifier").IsRequired().HasColumnOrder(4);

                    modelBuilder.Entity<User>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(5);
                    modelBuilder.Entity<User>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(6);
                    modelBuilder.Entity<User>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(7);
                }

                modelBuilder.Entity<User>().Property(x => x.UserName).HasColumnType("varchar(200)").IsRequired().HasColumnOrder(1);
                modelBuilder.Entity<User>().Property(x => x.DisplayName).HasColumnType("varchar(50)").IsRequired().HasColumnOrder(2);
                modelBuilder.Entity<User>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(3);

                modelBuilder.Entity<User>().HasOne(x => x.Application).WithMany(y => y.Users).HasForeignKey(x => x.ApplicationId).OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<User>().HasMany(x => x.UsersClaims).WithOne(y => y.User);
                modelBuilder.Entity<User>().HasMany(x => x.UserLogins).WithOne(y => y.User);
                modelBuilder.Entity<User>().HasMany(x => x.UsersRoles).WithOne(y => y.User);
                modelBuilder.Entity<User>().HasMany(x => x.UsersTokens).WithOne(y => y.User);

                modelBuilder.Entity<User>().HasIndex(x => x.Id).IsUnique();
                modelBuilder.Entity<User>().HasIndex(x => new { x.NormalizedEmail }).IsUnique();
            }

            return modelBuilder;
        }
    }
}
