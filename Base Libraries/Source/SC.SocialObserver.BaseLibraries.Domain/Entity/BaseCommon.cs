using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using System;

namespace SC.SocialObserver.BaseLibraries.Domain.Entity
{
    /// <summary>
    /// The class that represents all common data of application objects (id, status, created, edited, deleted, etc.).
    /// </summary>
    public class BaseCommon
    {
        /// <summary>
        /// The <see cref="BaseCommon"/>'s constructor for the creation of new objects.
        /// </summary>
        /// <param name="creating">
        /// The flag that indicates whether a new object is being created:
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/> if a new object is being created, and</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/> if an existing object is being referenced.</description>
        /// </item>
        /// </list>
        /// </param>
        /// <param name="editing">
        /// The flag that indicates whether a new object is being updated:
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/> if a new object is being updated, and</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/> if an existing object is being referenced.</description>
        /// </item>
        /// </list>
        /// </param>
        public BaseCommon(bool creating = false, bool editing = false)
        {
            if (creating)
            {
                Status = (int)BaseStatus.EnumStatus.Active;
                Created = DateTimeOffset.Now;
            }
            else if (editing)
                Modified = DateTimeOffset.Now;
        }

        /// <summary>
        /// The objects global unique identifier.
        /// </summary>
        public Guid Id { get; set; }
        /// <summary>
        /// The status of the objects.
        /// </summary>
        public int Status { get; set; }
        /// <summary>
        /// The date and time when the objects were created.
        /// </summary>
        public DateTimeOffset Created { get; set; }
        /// <summary>
        /// The date and time when the objects were last modified.
        /// </summary>
        public DateTimeOffset? Modified { get; set; }
        /// <summary>
        /// The date and time when the objects were removed.
        /// </summary>
        public DateTimeOffset? Removed { get; set; }
    }
}
