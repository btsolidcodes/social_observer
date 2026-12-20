using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.BaseLibraries.Domain.Entity;

namespace SC.SocialObserver.Analytics.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="ScraperRunProcess"/> entity to the database through the Fluent API.
    /// </summary>
    public static class ScraperRunProcessConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="CommonScraper"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureScraperRunProcess(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<ScraperRunProcess>().ToTable("ScraperRunProcesses");
                modelBuilder.Entity<ScraperRunProcess>().HasKey("Id");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Id).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Created).HasColumnType("varchar(33)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(1);
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Modified).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(2);
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Removed).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(3);
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Timestamp).HasColumnType("varchar(33)").IsRequired().HasColumnOrder(7);
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.ScraperId).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(8);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Id).HasColumnType("uniqueidentifier").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(1);
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(2);
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(3);
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Timestamp).HasColumnType("datetimeoffset").IsRequired().HasColumnOrder(7);
                    modelBuilder.Entity<ScraperRunProcess>().Property(x => x.ScraperId).HasColumnType("uniqueidentifier").IsRequired().HasColumnOrder(8);
                }

                modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(4);
                modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Imported).HasColumnType("bit").IsRequired().HasColumnOrder(5);
                modelBuilder.Entity<ScraperRunProcess>().Property(x => x.Processed).HasColumnType("bit").IsRequired().HasColumnOrder(6);

                modelBuilder.Entity<ScraperRunProcess>().HasOne(x => x.Scraper).WithMany(y => y.Runs).HasForeignKey(x => x.ScraperId).OnDelete(DeleteBehavior.Cascade);
                modelBuilder.Entity<ScraperRunProcess>().HasMany(x => x.InstagramProfileGroupedDatas).WithOne(y => y.InstagramProfileRun);
                modelBuilder.Entity<ScraperRunProcess>().HasMany(x => x.InstagramGroupedDatas).WithOne(y => y.InstagramRun);

                modelBuilder.Entity<ScraperRunProcess>().HasIndex(x => x.Id).IsUnique();
            }

            return modelBuilder;
        }
    }
}
