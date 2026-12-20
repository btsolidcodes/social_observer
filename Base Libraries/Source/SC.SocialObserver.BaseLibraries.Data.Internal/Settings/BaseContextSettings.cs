using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Data.Internal.Settings
{
    /// <summary>
    /// The class for holding the properties that receive the static values of the Context Settings.
    /// </summary>
    public class BaseContextSettings
    {
        /// <summary>
        /// The list of the all the available connection strings.
        /// </summary>
        public List<ConnectionStrings> ConnectionStrings { get; set; }
    }

    /// <summary>
    /// A class that holds the details of connections for each database instance and context.
    /// </summary>
    public class ConnectionStrings
    {
        /// <summary>
        /// The instance/context name.
        /// </summary>
        public string ContextName { get; set; }
        /// <summary>
        /// The MySQL instance/database connection string.
        /// </summary>
        public string ConnectionStringMySQL { get; set; }
        /// <summary>
        /// The SQL Server instance/database connection string.
        /// </summary>
        public string ConnectionStringSQLServer { get; set; }
        /// <summary>
        /// The indicator of database type.
        /// </summary>
        public int DatabaseType { get; set; }
    }
}
