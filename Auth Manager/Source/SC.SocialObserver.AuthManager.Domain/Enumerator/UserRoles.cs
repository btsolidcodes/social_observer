using System.ComponentModel;

namespace SC.SocialObserver.AuthManager.Domain.Enumerator
{
    /// <summary>
    /// The class that represents applications' users' roles.
    /// </summary>
    public class UserRoles
    {
        /// <summary>
        /// The users' roles.
        /// </summary>
        public enum EnumRoles
        {
            /// <summary>
            /// The support role.
            /// </summary>
            [Description("Support,Suporte")]
            Support = 1,
            /// <summary>
            /// The admin role.
            /// </summary>
            [Description("Admin,Admin")]
            Admin = 2,
            /// <summary>
            /// The user user role.
            /// </summary>
            [Description("User,Usuário")]
            User = 3
        }
    }
}
