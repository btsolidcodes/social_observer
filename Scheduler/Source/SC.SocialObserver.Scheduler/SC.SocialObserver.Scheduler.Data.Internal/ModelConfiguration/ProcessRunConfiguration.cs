using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.Scheduler.Domain.Entity;

namespace SC.SocialObserver.Scheduler.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="ProcessRun"/> entity to the database through the Fluent API.
    /// </summary>
    public static class ProcessRunConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="ProcessRun"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureProcessRun(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<ProcessRun>().ToTable("ProcessRuns");
                modelBuilder.Entity<ProcessRun>().HasKey("Id");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<ProcessRun>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<ProcessRun>().Property(x => x.Created).HasColumnType("varchar(33)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(4);
                    modelBuilder.Entity<ProcessRun>().Property(x => x.Modified).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(5);
                    modelBuilder.Entity<ProcessRun>().Property(x => x.Removed).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(6);
                    modelBuilder.Entity<ProcessRun>().Property(x => x.ProcessedDate).HasColumnType("date").IsRequired().HasColumnOrder(3);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<ProcessRun>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<ProcessRun>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(4);
                    modelBuilder.Entity<ProcessRun>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(5);
                    modelBuilder.Entity<ProcessRun>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(6);
                    modelBuilder.Entity<ProcessRun>().Property(x => x.ProcessedDate).HasColumnType("datetime").IsRequired().HasColumnOrder(3);
                }

                modelBuilder.Entity<ProcessRun>().Property(x => x.ProcessTypeId).HasColumnType("int").IsRequired().HasColumnOrder(1);
                modelBuilder.Entity<ProcessRun>().Property(x => x.RecordsProcessed).HasColumnType("int").IsRequired().HasColumnOrder(2);
                modelBuilder.Entity<ProcessRun>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(7);

                modelBuilder.Entity<ProcessRun>().HasIndex(x => x.Id).IsUnique();
            }

            return modelBuilder;
        }
    }
}
