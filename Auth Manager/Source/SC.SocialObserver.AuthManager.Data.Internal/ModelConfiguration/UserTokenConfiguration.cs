using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="UserToken"/> entity to the database through the Fluent API.
    /// </summary>
    public static class UserTokenConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="UserToken"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureUserToken(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<UserToken>().ToTable("UsersTokens");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<UserToken>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);
                    modelBuilder.Entity<UserToken>().Property(x => x.UserId).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(1);

                    modelBuilder.Entity<UserToken>().Property(x => x.Created).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(6);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<UserToken>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").HasColumnOrder(0);
                    modelBuilder.Entity<UserToken>().Property(x => x.UserId).HasColumnType("uniqueidentifier").HasColumnOrder(1);

                    modelBuilder.Entity<UserToken>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(6);
                }

                modelBuilder.Entity<UserToken>().Property(x => x.LoginProvider).HasColumnType("varchar(500)").IsRequired().HasDefaultValue("hidden").HasColumnOrder(2);
                modelBuilder.Entity<UserToken>().Property(x => x.Name).HasColumnType("varchar(500)").IsRequired().HasDefaultValue("hidden").HasColumnOrder(3);
                modelBuilder.Entity<UserToken>().Property(x => x.Value).HasColumnType("varchar(500)").IsRequired().HasDefaultValue("hidden").HasColumnOrder(4);
                modelBuilder.Entity<UserToken>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(5);

                modelBuilder.Entity<UserToken>().HasOne(x => x.User).WithMany(y => y.UsersTokens).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<UserToken>().HasIndex(x => x.Id).IsUnique();
                modelBuilder.Entity<UserToken>().HasIndex(x => new { x.UserId, x.Created }).IsUnique();
            }

            return modelBuilder;
        }
    }
}
