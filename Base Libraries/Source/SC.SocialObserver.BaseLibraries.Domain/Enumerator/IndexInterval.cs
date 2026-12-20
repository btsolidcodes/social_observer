namespace SC.SocialObserver.BaseLibraries.Domain.Enumerator
{
    /// <summary>
    /// The class that represents the applications' intervals for indexes analysis.
    /// </summary>
    public class IndexInterval
    {
        /// <summary>
        /// The intervals enumerator.
        /// </summary>
        public enum EnumIndexInterval
        {
            /// <summary>
            /// The five days interval.
            /// </summary>
            Five = 5,
            /// <summary>
            /// The ten days interval.
            /// </summary>
            Ten = 10,
            /// <summary>
            /// The fifteen days interval.
            /// </summary>
            Fifteen = 15,
            /// <summary>
            /// The one month interval.
            /// </summary>
            Month = 30,
            /// <summary>
            /// The fortyfive days interval.
            /// </summary>
            FortyFive = 45,
            /// <summary>
            /// The two months interval.
            /// </summary>
            TwoMnoths = 60,
            /// <summary>
            /// The three months interval.
            /// </summary>
            ThreeMonths = 90,
            /// <summary>
            /// The four months interval.
            /// </summary>
            FourMonths = 120,
            /// <summary>
            /// The six months interval.
            /// </summary>
            Semester = 180,
            /// <summary>
            /// The twelve months interval.
            /// </summary>
            Year = 365
        }
    }
}
