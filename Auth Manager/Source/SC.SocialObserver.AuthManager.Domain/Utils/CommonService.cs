using SC.SocialObserver.AuthManager.Domain.Properties;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Globalization;

namespace SC.SocialObserver.AuthManager.Domain.Utils
{
    /// <summary>
    /// The class for gathering common business rules methods/processes.
    /// </summary>
    public class CommonService
    {
        private readonly Lazy<IBaseUnitOfWork> _baseUnitOfWork;

        /// <summary>
        /// The <see cref="CommonService"/>'s constructor.
        /// </summary>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        public CommonService(Lazy<IBaseUnitOfWork> baseUnitOfWork)
        {
            BusinessErrorMessages.Culture = CultureInfo.CurrentCulture;

            _baseUnitOfWork = baseUnitOfWork ?? throw new ArgumentNullException(nameof(baseUnitOfWork));
        }

        /// <summary>
        /// The call for the implementation of the IDisposable interface - disposing of the context.
        /// </summary>
        public void Dispose()
        {
            _baseUnitOfWork.Value.Dispose();
        }
    }
}
