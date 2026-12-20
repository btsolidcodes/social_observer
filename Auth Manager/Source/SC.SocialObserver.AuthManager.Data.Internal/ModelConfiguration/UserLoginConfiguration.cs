using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="UserLogin"/> entity to the database through the Fluent API.
    /// </summary>
    public static class UserLoginConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="UserLogin"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureUserLogin(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<UserLogin>().ToTable("UsersLogins");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<UserLogin>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);
                    modelBuilder.Entity<UserLogin>().Property(x => x.UserId).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(1);

                    modelBuilder.Entity<UserLogin>().Property(x => x.Created).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(5);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<UserLogin>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").HasColumnOrder(0);
                    modelBuilder.Entity<UserLogin>().Property(x => x.UserId).HasColumnType("uniqueidentifier").IsRequired().HasColumnOrder(1);

                    modelBuilder.Entity<UserLogin>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(5);
                }

                modelBuilder.Entity<UserLogin>().Property(x => x.LoginProvider).HasColumnType("varchar(500)").IsRequired().HasColumnOrder(2);
                modelBuilder.Entity<UserLogin>().Property(x => x.ProviderKey).HasColumnType("varchar(500)").IsRequired().HasColumnOrder(3);
                modelBuilder.Entity<UserLogin>().Property(x => x.ProviderDisplayName).HasColumnType("varchar(500)").IsRequired().HasColumnOrder(4);

                modelBuilder.Entity<UserLogin>().HasOne(x => x.User).WithMany(y => y.UserLogins).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.NoAction);

                modelBuilder.Entity<UserLogin>().HasIndex(x => x.Id).IsUnique();
                modelBuilder.Entity<UserLogin>().HasIndex(x => new { x.UserId, x.Created }).IsUnique();
            }

            return modelBuilder;
        }
    }
}
