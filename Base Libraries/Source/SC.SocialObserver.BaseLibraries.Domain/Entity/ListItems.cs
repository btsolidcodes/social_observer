namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class that gathers the list of dataset items of a scraper and the listing properties.
    /// </summary>
    public class ListItems<Entity> where Entity : class
    {
        /// <summary>
        /// The <see cref="ListItems{Entity}"/>'s constructor.
        /// </summary>
        /// <param name="page">The page that is being listed.</param>
        /// <param name="pageSize">The size of the page that is being listed.</param>
        /// <param name="total">The total amount of items.</param>
        /// <param name="showing">The amount of items being shown.</param>
        /// <param name="datasetItems">The list of the dataset items.</param>
        public ListItems(int page, int pageSize, int total, int showing, Entity datasetItems)
        {
            Page = page;
            PageSize = pageSize;
            Total = total;
            Showing = showing;
            DatasetItems = datasetItems;
        }

        /// <summary>
        /// The current page that is being listed.
        /// </summary>
        public int Page { get; set; }
        /// <summary>
        /// The size of the page.
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// The total number of items.
        /// </summary>
        public int Total { get; set; }
        /// <summary>
        /// The total amount that is being returned.
        /// </summary>
        public int Showing { get; set; }
        /// <summary>
        /// The items of the dataset that is being listed.
        /// </summary>
        public Entity DatasetItems { get; set; }
    }
}
