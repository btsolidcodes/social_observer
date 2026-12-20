using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using SC.SocialObserver.Analytics.Data.Internal.ModelConfiguration;
using SC.SocialObserver.Analytics.Domain.Interface.Context;
using SC.SocialObserver.BaseLibraries.Data.Internal.Properties;
using SC.SocialObserver.BaseLibraries.Data.Internal.Settings;
using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;
using System.Linq;

namespace SC.SocialObserver.Analytics.Data.Internal.Context
{
    /// <inheritdoc cref="ISCSocialObserverAnalyticsContext"/>
    public class SCSocialObserverAnalyticsContext : DbContext, ISCSocialObserverAnalyticsContext
    {
        private readonly string _contextName;
        private readonly Lazy<BaseContextSettings> _contextSettings;
        private readonly Lazy<IHostApplicationLifetime> _hostApplicationLifetime;
        private readonly Lazy<ILogger<SCSocialObserverAnalyticsContext>> _logger;

        /// <summary>
        /// The <see cref="SCSocialObserverAnalyticsContext"/>'s constructor.
        /// </summary>
        /// <param name="dbContextOptions">The <see cref="DbContextOptions"/> instance for accessing basic connection settings between the context and the database.</param>
        /// <param name="contextSettings">The <see cref="BaseContextSettings"/> class for registering connection properties for database contexts.</param>
        /// <param name="hostApplicationLifetime">The interface surface for the <see cref="IHostApplicationLifetime"/> services available through dependency injection.</param>
        /// <param name="logger">The interface surface for the <see cref="ILogger{TCategoryName}"/> services available through dependency injection.</param>
        public SCSocialObserverAnalyticsContext(DbContextOptions dbContextOptions, Lazy<BaseContextSettings> contextSettings, Lazy<IHostApplicationLifetime> hostApplicationLifetime, Lazy<ILogger<SCSocialObserverAnalyticsContext>> logger) : base(dbContextOptions)
        {
            _contextSettings = contextSettings ?? throw new ArgumentNullException(nameof(contextSettings));
            _hostApplicationLifetime = hostApplicationLifetime ?? throw new ArgumentNullException(nameof(hostApplicationLifetime));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _contextName = nameof(SCSocialObserverAnalyticsContext);

            Set<InstagramGroupedData>("InstagramGroupedData");
            Set<InstagramIndex>("InstagramIndexes");
            Set<ScraperRunProcess>("ScraperRunProcesses");
            Set<CommonScraperProcess>("CommonScraperProcesses");
        }

        /// <summary>
        /// The override method for setting database context options.
        /// </summary>
        /// <param name="dbContextOptionsBuilder">The <see cref="DbContextOptionsBuilder"/> instance for setting database context build options.</param>
        protected override void OnConfiguring(DbContextOptionsBuilder dbContextOptionsBuilder)
        {
            try
            {
                //Supressing the lazy loading warning for disposed context.
                dbContextOptionsBuilder.ConfigureWarnings(warn => warn.Ignore(CoreEventId.LazyLoadOnDisposedContextWarning));

                //This checks if the context's database connection isn't configured. If it isn't, then it configures it.
                if (!dbContextOptionsBuilder.IsConfigured)
                {
                    if (_contextSettings.Value.ConnectionStrings.FirstOrDefault().DatabaseType == 0)
                        dbContextOptionsBuilder.UseLazyLoadingProxies().UseMySql(_contextSettings.Value.ConnectionStrings.FirstOrDefault(x => x.ContextName == _contextName).ConnectionStringMySQL, MariaDbServerVersion.LatestSupportedServerVersion);
                    else if (_contextSettings.Value.ConnectionStrings.FirstOrDefault().DatabaseType == 1)
                        dbContextOptionsBuilder.UseLazyLoadingProxies().UseSqlServer(_contextSettings.Value.ConnectionStrings.FirstOrDefault(x => x.ContextName == _contextName).ConnectionStringSQLServer);
                }
            }
            catch (Exception ex)
            {
                _logger.Value.LogError(ex, string.Format(DataInternalErrorMessages.ErrorConfiguringContext, _contextName), dbContextOptionsBuilder);
                _hostApplicationLifetime.Value.StopApplication();
            }
        }

        /// <summary>
        /// The overriding method for configuring the database's customized models' properties (detected by the EF Core).
        /// </summary>
        /// <param name="modelBuilder">The API surface of <see cref="ModelBuilder"/> for associating application entities with database table objects.</param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            try
            {
                //Making sure the base method is completed before executing the overriding one.
                base.OnModelCreating(modelBuilder);

                modelBuilder.ConfigureInstagramGroupedData(_contextSettings.Value.ConnectionStrings.FirstOrDefault(x => x.ContextName == _contextName).DatabaseType);
                modelBuilder.ConfigureInstagramIndex(_contextSettings.Value.ConnectionStrings.FirstOrDefault(x => x.ContextName == _contextName).DatabaseType);
                modelBuilder.ConfigureScraperRunProcess(_contextSettings.Value.ConnectionStrings.FirstOrDefault(x => x.ContextName == _contextName).DatabaseType);
                modelBuilder.ConfigureCommonScraperProcess(_contextSettings.Value.ConnectionStrings.FirstOrDefault(x => x.ContextName == _contextName).DatabaseType);
            }
            catch (Exception ex)
            {
                _logger.Value.LogError(ex, string.Format(DataInternalErrorMessages.ErrorModelingContext, _contextName), modelBuilder);
                _hostApplicationLifetime.Value.StopApplication();
            }
        }
    }
}
