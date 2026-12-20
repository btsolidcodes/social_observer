using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.AuthManager.Domain.Entity;

namespace SC.SocialObserver.AuthManager.Data.Internal.ModelConfiguration
{
    /// <summary>
    /// The class that receives the settings from the <see cref="Client"/> entity to the database through the Fluent API.
    /// </summary>
    public static class ClientConfiguration
    {
        /// <summary>
        /// The static method for the configuration of the <see cref="Client"/> model.
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        /// <param name="databaseType">The indicator if the database is of the MySQL (0) or SQLServer (1) type.</param>
        internal static ModelBuilder ConfigureClient(this ModelBuilder modelBuilder, int databaseType)
        {
            if (modelBuilder != null)
            {
                modelBuilder.Entity<Client>().ToTable("Clients");

                if (databaseType == 0)
                {
                    modelBuilder.Entity<Client>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("varchar(36)").IsRequired().HasColumnOrder(0);

                    modelBuilder.Entity<Client>().Property(x => x.Created).HasColumnType("datetime(6)").HasDefaultValueSql("sysdate()").IsRequired().HasColumnOrder(3);
                    modelBuilder.Entity<Client>().Property(x => x.Modified).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(4);
                    modelBuilder.Entity<Client>().Property(x => x.Removed).HasColumnType("datetime(6)").IsRequired(false).HasColumnOrder(5);
                }
                else if (databaseType == 1)
                {
                    modelBuilder.Entity<Client>().Property(x => x.Id).ValueGeneratedOnAdd().HasColumnType("uniqueidentifier").HasColumnOrder(0);

                    modelBuilder.Entity<Client>().Property(x => x.Created).HasColumnType("datetimeoffset").HasDefaultValueSql("sysdatetimeoffset()").IsRequired().HasColumnOrder(3);
                    modelBuilder.Entity<Client>().Property(x => x.Modified).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(4);
                    modelBuilder.Entity<Client>().Property(x => x.Removed).HasColumnType("datetimeoffset").IsRequired(false).HasColumnOrder(5);
                }

                modelBuilder.Entity<Client>().Property(x => x.Name).HasColumnType("varchar(150)").IsRequired().HasColumnOrder(1);
                modelBuilder.Entity<Client>().Property(x => x.Status).HasColumnType("int").IsRequired().HasColumnOrder(2);

                modelBuilder.Entity<Client>().HasMany(x => x.Applications).WithOne(y => y.Client);

                modelBuilder.Entity<Client>().HasIndex(x => x.Id).IsUnique();
                modelBuilder.Entity<Client>().HasIndex(x => x.Name).IsUnique();
            }

            return modelBuilder;
        }
    }
}
