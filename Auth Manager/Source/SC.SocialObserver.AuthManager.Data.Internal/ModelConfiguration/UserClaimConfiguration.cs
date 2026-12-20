using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="UserClaim"/> entity to the database through the Fluent API.
    /// </summary>
    public static class UserClaimConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="UserClaim"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureUserClaim(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<UserClaim>().ToTable("UsersClaims");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<UserClaim>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);
                    modelBuilder.Entity<UserClaim>().Property(x => x.UserId).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(1);

                    modelBuilder.Entity<UserClaim>().Property(x => x.Created).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(5);
                    modelBuilder.Entity<UserClaim>().Property(x => x.Modified).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(6);
                    modelBuilder.Entity<UserClaim>().Property(x => x.Removed).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(7);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<UserClaim>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").HasColumnOrder(0);
                    modelBuilder.Entity<UserClaim>().Property(x => x.UserId).HasColumnType("uniqueidentifier").HasColumnOrder(1);

                    modelBuilder.Entity<UserClaim>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(5);
                    modelBuilder.Entity<UserClaim>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(6);
                    modelBuilder.Entity<UserClaim>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(7);
                }

                modelBuilder.Entity<UserClaim>().Property(x => x.ClaimType).HasColumnType("varchar(50)").IsRequired().HasColumnOrder(2);
                modelBuilder.Entity<UserClaim>().Property(x => x.ClaimValue).HasColumnType("varchar(300)").IsRequired().HasColumnOrder(3);
                modelBuilder.Entity<UserClaim>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(4);

                modelBuilder.Entity<UserClaim>().HasOne(x => x.User).WithMany(y => y.UsersClaims).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<UserClaim>().HasIndex(x => x.Id).IsUnique();
                modelBuilder.Entity<UserClaim>().HasIndex(x => new { x.UserId, x.ClaimType }).IsUnique();
            }

            return modelBuilder;
        }
    }
}
