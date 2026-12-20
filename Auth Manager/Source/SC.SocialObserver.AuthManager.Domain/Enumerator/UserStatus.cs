using System.ComponentModel;

namespace SC.SocialObserver.AuthManager.Domain.Enumerator
{
    /// <summary>
    /// The class that represents applications' statuses.
    /// </summary>
    public class UserStatus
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
            Inactive = 2,
            /// <summary>
            /// The blocked status.
            /// </summary>
            [Description("Blocked,Bloqueado")]
            Blocked = 3,
            /// <summary>
            /// The removed status.
            /// </summary>
            [Description("Removed,Removido")]
            Removed = 4,
            /// <summary>
            /// The deleted status.
            /// </summary>
            [Description("Deleted,Excluído")]
            Deleted = 5
        }
    }
}
