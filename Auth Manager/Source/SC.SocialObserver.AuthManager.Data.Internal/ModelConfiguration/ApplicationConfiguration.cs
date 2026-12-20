using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="ApplicationConfiguration"/> entity to the database through the Fluent API.
    /// </summary>
    public static class ApplicationConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="ApplicationConfiguration"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureApplication(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<Application>().ToTable("Applications");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<Application>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);
                    modelBuilder.Entity<Application>().Property(x => x.ClientId).HasColumnType("varchar(36)").HasColumnOrder(1);

                    modelBuilder.Entity<Application>().Property(x => x.Created).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(4);
                    modelBuilder.Entity<Application>().Property(x => x.Modified).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(5);
                    modelBuilder.Entity<Application>().Property(x => x.Removed).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(6);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<Application>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").HasColumnOrder(0);
                    modelBuilder.Entity<Application>().Property(x => x.ClientId).HasColumnType("uniqueidentifier").HasColumnOrder(1);

                    modelBuilder.Entity<Application>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(4);
                    modelBuilder.Entity<Application>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(5);
                    modelBuilder.Entity<Application>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(6);
                }

                modelBuilder.Entity<Application>().Property(x => x.Name).HasColumnType("varchar(150)").IsRequired().HasColumnOrder(2);
                modelBuilder.Entity<Application>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(3);

                modelBuilder.Entity<Application>().HasOne(x => x.Client).WithMany(y => y.Applications).HasForeignKey(x => x.ClientId).OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<Application>().HasMany(x => x.Users).WithOne(y => y.Application);

                modelBuilder.Entity<Application>().HasIndex(x => x.Id).IsUnique();
                modelBuilder.Entity<Application>().HasIndex(x => new { x.Name, x.ClientId }).IsUnique();
            }

            return modelBuilder;
        }
    }
}
