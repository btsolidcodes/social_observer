using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.Dashboard.Domain.Entity;

namespace SC.SocialObserver.Dashboard.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="InstagramProcessedData"/> entity to the database through the Fluent API.
    /// </summary>
    public static class InstagramProcessedDataConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="InstagramProcessedData"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureInstagramProcessedData(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<InstagramProcessedData>().ToTable("InstagramProcessedData");
                modelBuilder.Entity<InstagramProcessedData>().HasKey("Id");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Id).HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Created).HasColumnType("varchar(33)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(17);
                    modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Modified).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(18);
                    modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Removed).HasColumnType("varchar(33)").IsRequired(false).HasColumnOrder(19);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Id).HasColumnType("uniqueidentifier").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(17);
                    modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(18);
                    modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(19);
                }

                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.FullName).HasColumnType("varchar(150)").IsRequired(false).HasColumnOrder(1);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.ProfileName).HasColumnType("varchar(150)").IsRequired().HasColumnOrder(2);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.InputUrl).HasColumnType("varchar(300)").IsRequired().HasColumnOrder(3);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Followers).HasColumnType("int").IsRequired().HasColumnOrder(4);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Likes).HasColumnType("int").IsRequired().HasColumnOrder(5);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Comments).HasColumnType("int").IsRequired().HasColumnOrder(6);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Play).HasColumnType("int").IsRequired().HasColumnOrder(7);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Posts).HasColumnType("int").IsRequired().HasColumnOrder(8);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Interval).HasColumnType("int").IsRequired().HasColumnOrder(10);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Eₐ).HasColumnType("decimal(20,10)").IsRequired().HasColumnOrder(11);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.TAₐ).HasColumnType("decimal(20,10)").IsRequired().HasColumnOrder(12);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.TF).HasColumnType("decimal(20,10)").IsRequired().HasColumnOrder(13);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.TFⁿ).HasColumnType("decimal(20,10)").IsRequired().HasColumnOrder(14);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.I).HasColumnType("decimal(20,10)").IsRequired().HasColumnOrder(15);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.SCSocialObserverᵖ).HasColumnType("decimal(20,10)").IsRequired().HasColumnOrder(16);
                modelBuilder.Entity<InstagramProcessedData>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(20);

                modelBuilder.Entity<InstagramProcessedData>().HasIndex(x => x.Id).IsUnique();
            }

            return modelBuilder;
        }
    }
}
