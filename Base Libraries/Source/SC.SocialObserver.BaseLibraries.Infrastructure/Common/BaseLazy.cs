using Microsoft.Extensions.DependencyInjection;
using System;

namespace SC.SocialObserver.BaseLibraries.Infrastructure.Common
{
    /// <summary>
    /// The base class for accessing/implementing lazy initialization of injected interfaces.
    /// </summary>
    public class BaseLazy<Type> : Lazy<Type>
    {
        /// <summary>
        /// The <see cref="BaseLazy{T}"/> constructor that resolves to the object being initialized in Lazy mode.
        /// </summary>
        /// <param name="serviceProvider">The <see cref="IServiceProvider"/> interface surface of services for distributed access across other services/classes.</param>
        public BaseLazy(IServiceProvider serviceProvider) : base(serviceProvider.GetRequiredService<Type>) { }
    }
}
