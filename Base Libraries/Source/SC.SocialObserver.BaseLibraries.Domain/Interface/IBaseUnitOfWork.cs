using System.Threading.Tasks;

namespace SC.SocialObserver.BaseLibraries.Domain.Interface
{
    /// <summary>
    /// The interface of the base class for the implementation of the Unit of Work.
    /// </summary>
    public interface IBaseUnitOfWork
    {
        /// <summary>
        /// The asynchronous method that confirms all of the pending transactions.
        /// </summary>
        /// <returns>An <see cref="int"/> representing the number of entities that had their states' changes confirmed.</returns>
        Task<int> CommitAsync();
        /// <summary>
        /// The method for implementing the GC for this context.
        /// </summary>
        void Dispose();
    }
}
