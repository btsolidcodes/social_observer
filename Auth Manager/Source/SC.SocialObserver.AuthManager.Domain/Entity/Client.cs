using SC.SocialObserver.BaseLibraries.Domain.Entity;
using System;
using System.Collections.Generic;

namespace SC.SocialObserver.AuthManager.Domain.Entity
{
    /// <summary>
    /// The class that represents a client.
    /// </summary>
    public class Client : BaseCommon
    {
        /// <summary>
        /// The <see cref="Client"/>'s default/empty constructor.
        /// </summary>
        public Client() { }

        /// <summary>
        /// The <see cref="Client"/>'s constructor for creating a <see cref="Client"/> object.
        /// </summary>
        /// <param name="name">The name of the client.</param>
        public Client(string name) : base(true)
        {
            Name = name;
        }

        /// <summary>
        /// The <see cref="Client"/>'s constructor for updating a <see cref="Client"/> object.
        /// </summary>
        /// <param name="id">The client's id.</param>
        /// <param name="name">The client's name.</param>
        /// <param name="status">The client's status.</param>
        public Client(Guid id, string name, int status) : base(false, true)
        {
            Id = id;
            Name = name;
            Status = status;
        }

        /// <summary>
        /// The client's name.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The navigation property of the applications owned by this client.
        /// </summary>
        public virtual List<Application> Applications { get; set; }
    }
}
