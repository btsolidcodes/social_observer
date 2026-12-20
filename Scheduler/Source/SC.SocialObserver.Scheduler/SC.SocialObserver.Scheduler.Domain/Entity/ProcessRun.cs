using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;

namespace SC.SocialObserver.Scheduler.Domain.Entity
{
    /// <summary>
    /// The class that represents the Processes Runs in the application.
    /// </summary>
    public class ProcessRun : BaseCommon
    {
        /// <summary>
        /// The id of the type of process.
        /// </summary>
        public int ProcessTypeId { get; set; }
        /// <summary>
        /// The amount of records that were processed.
        /// </summary>
        public int RecordsProcessed { get; set; }
        /// <summary>
        /// The date when the processed records were collected.
        /// </summary>
        public DateTime ProcessedDate { get; set; }
    }
}
