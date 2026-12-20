using SC.SocialObserver.Dashboard.Domain.Entity;
using System.Collections.Generic;

namespace SC.SocialObserver.Dashboard.Domain.Store
{
    /// <summary>
    /// The class that holds the memory list of <see cref="InstagramProcessedData"/>.
    /// </summary>1
    public class InstagramProcessedDataStore
    {
        /// <summary>
        /// The list of cache memory items.
        /// </summary>
        public List<InstagramProcessedData> InstagramProcessedData { get; set; }

        /// <summary>
        /// The method that adds a list of new items to the store.
        /// </summary>
        /// <param name="addItems">The items to be added to the store.</param>
        public void AddRange(List<InstagramProcessedData> addItems)
        {
            if (InstagramProcessedData?.Count > 0)
                InstagramProcessedData.AddRange(addItems);
            else
                InstagramProcessedData = [.. addItems];
        }

        /// <summary>
        /// The method for updating the store.
        /// </summary>
        /// <param name="newItems">The new items that will be the store.</param>
        public void Update(List<InstagramProcessedData> newItems)
        {
            InstagramProcessedData = newItems;
        }
    }
}
