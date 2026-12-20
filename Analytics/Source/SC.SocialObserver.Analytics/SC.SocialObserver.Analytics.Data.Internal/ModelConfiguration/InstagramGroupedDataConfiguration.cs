using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.BaseLibraries.Domain.Entity;

namespace SC.SocialObserver.Analytics.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="InstagramGroupedData"/> entity to the database through the Fluent API.
    /// </summary>
    public static class InstagramGroupedDataConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="InstagramGroupedData"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureInstagramGroupedData(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<InstagramGroupedData>().ToTable("InstagramGroupedData");
                modelBuilder.Entity<InstagramGroupedData>().HasKey("Id");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Created).HasColumnType("varchar(33)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(13);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Modified).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(14);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Removed).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(15);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Timestamp).HasColumnType("varchar(33)").IsRequired().HasColumnOrder(10);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Start).HasColumnType("date").IsRequired().HasColumnOrder(11);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.End).HasColumnType("date").IsRequired().HasColumnOrder(12);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.InstagramProfileRunId).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(16);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.InstagramRunId).HasColumnType("varchar(36)").IsRequired(false).HasColumnOrder(17);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(13);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(14);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(15);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Timestamp).HasColumnType("datetimeoffset").IsRequired().HasColumnOrder(10);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Start).HasColumnType("datetime").IsRequired().HasColumnOrder(11);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.End).HasColumnType("datetime").IsRequired().HasColumnOrder(12);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.InstagramProfileRunId).HasColumnType("uniqueidentifier").IsRequired().HasColumnOrder(16);
                    modelBuilder.Entity<InstagramGroupedData>().Property(x => x.InstagramRunId).HasColumnType("uniqueidentifier").IsRequired(false).HasColumnOrder(17);
                }

                modelBuilder.Entity<InstagramGroupedData>().Property(x => x.FullName).HasColumnType("varchar(150)").IsRequired(false).HasColumnOrder(1);
                modelBuilder.Entity<InstagramGroupedData>().Property(x => x.ProfileName).HasColumnType("varchar(150)").IsRequired().HasColumnOrder(2);
                modelBuilder.Entity<InstagramGroupedData>().Property(x => x.InputUrl).HasColumnType("varchar(300)").IsRequired().HasColumnOrder(3);
                modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Followers).HasColumnType("int").IsRequired().HasColumnOrder(4);
                modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Likes).HasColumnType("int").IsRequired().HasColumnOrder(5);
                modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Comments).HasColumnType("int").IsRequired().HasColumnOrder(6);
                modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Play).HasColumnType("int").IsRequired().HasColumnOrder(7);
                modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Posts).HasColumnType("int").IsRequired().HasColumnOrder(8);
                modelBuilder.Entity<InstagramGroupedData>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(9);
                modelBuilder.Entity<InstagramGroupedData>().Ignore(x => x.Interval);

                modelBuilder.Entity<InstagramGroupedData>().HasOne(x => x.InstagramProfileRun).WithMany(y => y.InstagramProfileGroupedDatas).HasForeignKey(x => x.InstagramProfileRunId).OnDelete(DeleteBehavior.Cascade);
                modelBuilder.Entity<InstagramGroupedData>().HasOne(x => x.InstagramRun).WithMany(y => y.InstagramGroupedDatas).HasForeignKey(x => x.InstagramRunId).OnDelete(DeleteBehavior.Cascade);

                modelBuilder.Entity<InstagramGroupedData>().HasMany(x => x.InstagramIndexes).WithOne(y => y.InstagramGroupedData);

                modelBuilder.Entity<InstagramGroupedData>().HasIndex(x => x.Id).IsUnique();
            }

            return modelBuilder;
        }
    }
}
