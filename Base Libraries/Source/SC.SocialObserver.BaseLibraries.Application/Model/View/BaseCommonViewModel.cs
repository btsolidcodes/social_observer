using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;

namespace SC.SocialObserver.BaseLibraries.Application.Model.View
{
    /// <summary>
    /// The class that holds the visualization properties of the applications' objects common properties.
    /// </summary>
    public class BaseCommonViewModel
    {
        /// <summary>
        /// The <see cref="BaseCommonViewModel"/>'s default/empty constructor.
        /// </summary>
        public BaseCommonViewModel() { }

        /// <summary>
        /// The <see cref="BaseCommonViewModel"/>'s default constructor.
        /// </summary>
        /// <param name="id">The data model objects' id.</param>
        /// <param name="status">The data model objects' status.</param>
        /// <param name="created">The data model objects' creation date and time.</param>
        /// <param name="modified">The data model objects' last modification date and time.</param>
        public BaseCommonViewModel(Guid id, int status, DateTimeOffset created, DateTimeOffset? modified)
        {
            Id = id;
            Status = DescribedStatus(status);
            StatusId = status;
            Created = created.DateTime;
            Modified = modified.HasValue ? modified.Value.DateTime : null;
        }

        /// <summary>
        /// The objects global unique identifier.
        /// </summary>
        public Guid Id { get; set; }

        /// <summary>
        /// The status of the object.
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// The id of the status of the object.
        /// </summary>
        public int StatusId { get; set; }

        /// <summary>
        /// The date and time when the object was created.
        /// </summary>
        public DateTime Created { get; set; }
        /// <summary>
        /// The date and time when the object was created.
        /// </summary>
        public DateTime? Modified { get; set; }

        /// <summary>
        /// The static method for retrieving the statuses' descriptions.
        /// </summary>
        /// <param name="statusId">The id of the status.</param>
        /// <returns>A <see cref="string"/> object for the description of the status.</returns>
        public virtual string DescribedStatus(int statusId)
        {
            var status = Enum.GetValues(typeof(BaseStatus.EnumStatus)).GetValue(statusId - 1);
            string describedStatuses = ((DescriptionAttribute[])status.GetType().GetTypeInfo().GetField(status.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), false))[0].Description;

            CultureInfo culturePortuguese = new("pt-BR");
            if (CultureInfo.CurrentCulture.Name == culturePortuguese.Name)
                return describedStatuses.Split(',')[1];
            else
                return describedStatuses.Split(',')[0];
        }
    }
}
