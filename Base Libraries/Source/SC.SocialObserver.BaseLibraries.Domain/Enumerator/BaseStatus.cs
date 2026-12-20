using System.ComponentModel;

namespace SC.SocialObserver.BaseLibraries.Domain.Enumerator
{
    /// <summary>
    /// The class that represents the applications' objects' generic statuses.
    /// </summary>
    public class BaseStatus
    {
        /// <summary>
        /// The statuses' enumerator.
        /// </summary>
        public enum EnumStatus
        {
            /// <summary>
            /// The active status.
            /// </summary>
            [Description("Active,Ativo")]
            Active = 1,
            /// <summary>
            /// The inactive status.
            /// </summary>
            [Description("Inactive,Inativo")]
            Inactive = 2
        }
    }
}
