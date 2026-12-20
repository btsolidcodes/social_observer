using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.AuthManager.Domain.Entity
{
    /// <summary>
    /// The class that represents the applications.
    /// </summary>
    public class Application : BaseCommon
    {
        /// <summary>
        /// The <see cref="Application"/>'s default/empty constructor.
        /// </summary>
        public Application() { }

        /// <summary>
        /// The <see cref="Application"/>'s constructor for creating an <see cref="Application"/> object.
        /// </summary>
        /// <param name="name">The name of the application.</param>
        /// <param name="clientId">The id of the client that owns the application.</param>
        public Application(string name, Guid clientId) : base(true)
        {
            Name = name;
            ClientId = clientId;
        }

        /// <summary>
        /// The <see cref="Application"/>'s constructor for updating an <see cref="Application"/> object.
        /// </summary>
        /// <param name="id">The application's id.</param>
        /// <param name="name">The application's name.</param>
        /// <param name="status">The application's status.</param>
        public Application(Guid id, string name, int status) : base(false, true)
        {
            Id = id;
            Name = name;
            Status = status;
        }

        /// <summary>
        /// The client-application's name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The id of the client that owns this application.
        /// </summary>
        public Guid ClientId { get; set; }

        /// <summary>
        /// The navigation property of the client that owns this application.
        /// </summary>
        public virtual Client Client { get; set; }

        /// <summary>
        /// The navigation property of the users owned by this application.
        /// </summary>
        public virtual List<User> Users { get; set; }
    }
}
