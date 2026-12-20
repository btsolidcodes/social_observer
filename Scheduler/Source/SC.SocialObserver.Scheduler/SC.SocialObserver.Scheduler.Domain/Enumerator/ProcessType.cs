using System.ComponentModel;

namespace SC.SocialObserver.Scheduler.Domain.Enumerator
{
    /// <summary>
    /// The class that represents the processes that will be running on other applications.
    /// </summary>
    public class ProcessType
    {
        /// <summary>
        /// The processes enum.
        /// </summary>
        public enum EnumProcessTypes
        {
            /// <summary>
            /// The process of Importing Scrapers in the SC.SocialObserver Scraper.
            /// </summary>
            [Description("The operation that triggers the Scrapers' Importing in the SC.SocialObserver Scraper.,A operação que aciona a Importação de Scrapers no SC.SocialObserver Scraper.")]
            SCSocialObserverScraperImportScrapers = 1,
            /// <summary>
            /// The process of Importing Runs in the SC.SocialObserver Scraper.
            /// </summary>
            [Description("The operation that triggers the Runs' Importing in the SC.SocialObserver Scraper.,A operação que aciona a Importação de Runs no SC.SocialObserver Scraper.")]
            SCSocialObserverScraperImportRuns = 2,
            /// <summary>
            /// The process of Importing Instagram Profile Data in the SC.SocialObserver Scraper.
            /// </summary>
            [Description("The operation that triggers the Instagram Profile Data Importing in the SC.SocialObserver Scraper.,A operação que aciona a Importação de Dados de Instagram Profile no SC.SocialObserver Scraper.")]
            SCSocialObserverScraperImportInstagramProfileData = 3,
            /// <summary>
            /// The process of Importing Instagram Data in the SC.SocialObserver Scraper.
            /// </summary>
            [Description("The operation that triggers the Instagram Data Importing in the SC.SocialObserver Scraper.,A operação que aciona a Importação de Dados de Instagram no SC.SocialObserver Scraper.")]
            SCSocialObserverScraperImportInstagramData = 4,
            /// <summary>
            /// The process of Importing Common Scrapers by the SC.SocialObserver Analytics.
            /// </summary>
            [Description("The operation that triggers the Instagram Common Scrapers importing by the SC.SocialObserver Analytics.,A operação que aciona a Importação de Common Scrapers de Instagram pelo SC.SocialObserver Analytics.")]
            SCSocialObserverAnalyticsImportScrapers = 5,
            /// <summary>
            /// The process of Importing Scraper Runs Processes by the SC.SocialObserver Analytics.
            /// </summary>
            [Description("The operation that triggers the Instagram Scrapers Runs Processes importing by the SC.SocialObserver Analytics.,A operação que aciona a Importação de Scraper Runs Processes de Instagram pelo SC.SocialObserver Analytics.")]
            SCSocialObserverAnalyticsImportScraperRunProcess = 6,
            /// <summary>
            /// The process of Importing Instagram Grouped Profile Data by the SC.SocialObserver Analytics.
            /// </summary>
            [Description("The operation that triggers the Instagram Grouped Profile Data importing by the SC.SocialObserver Analytics.,A operação que aciona a Importação de Instagram Grouped Profile Data pelo SC.SocialObserver Analytics.")]
            SCSocialObserverAnalyticsImportInstagramGroupedProfileData = 7,
            /// <summary>
            /// The process of Importing Instagram Grouped Post Data by the SC.SocialObserver Analytics.
            /// </summary>
            [Description("The operation that triggers the Instagram Grouped Post Data importing by the SC.SocialObserver Analytics.,A operação que aciona a Importação de Instagram Grouped Post Data pelo SC.SocialObserver Analytics.")]
            SCSocialObserverAnalyticsImportInstagramGroupedPostData = 8,
            /// <summary>
            /// The process of Processing the Instagram Indexes by the SC.SocialObserver Analytics.
            /// </summary>
            [Description("The operation that triggers the Processing the Instagram Indexes by the SC.SocialObserver Analytics.,A operação que aciona o Processamento dos Índices do Instagram pelo SC.SocialObserver Analytics.")]
            SCSocialObserverAnalyticsProcessInstagramIndexes = 9
        }
    }
}
