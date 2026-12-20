using System;

namespace SC.SocialObserver.AuthManager.Application.Model.Admin.Request
{
    /// <summary>
    /// The class that holds the required properties for updating a <see cref="Domain.Entity.Application"/> object.
    /// </summary>
    public class UpdateApplicationRequestModel
    {
        /// <summary>
        ///  The objects global unique identifier.
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// The application's name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The application's status:
        /// <list type="bullet">
        /// <item>
        /// <description>1: Active;</description>
        /// </item>
        /// <item>
        /// <description>2: Inactive.</description>
        /// </item>
        /// </list>
        /// </summary>
        public int Status { get; set; }
    }
}
