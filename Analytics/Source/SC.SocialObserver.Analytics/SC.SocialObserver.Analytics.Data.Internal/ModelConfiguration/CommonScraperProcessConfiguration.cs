using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.BaseLibraries.Domain.Entity;

namespace SC.SocialObserver.Analytics.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="CommonScraperProcess"/> entity to the database through the Fluent API.
    /// </summary>
    public static class CommonScraperProcessConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="CommonScraperProcess"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureCommonScraperProcess(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<CommonScraperProcess>().ToTable("CommonScraperProcesses");
                modelBuilder.Entity<CommonScraperProcess>().HasKey("Id");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Id).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Created).HasColumnType("varchar(33)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(1);
                    modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Modified).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(2);
                    modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Removed).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(3);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Id).HasColumnType("uniqueidentifier").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(1);
                    modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(2);
                    modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(3);
                }

                modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Title).HasColumnType("varchar(100)").IsRequired().HasColumnOrder(4);
                modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Name).HasColumnType("varchar(100)").IsRequired().HasColumnOrder(5);
                modelBuilder.Entity<CommonScraperProcess>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(6);

                modelBuilder.Entity<CommonScraperProcess>().HasMany(x => x.Runs).WithOne(y => y.Scraper);

                modelBuilder.Entity<CommonScraperProcess>().HasIndex(x => x.Id).IsUnique();
            }

            return modelBuilder;
        }
    }
}
