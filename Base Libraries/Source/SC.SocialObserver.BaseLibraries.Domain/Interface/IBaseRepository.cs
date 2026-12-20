using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SC.SocialObserver.BaseLibraries.Domain.Interface
{
    /// <summary>
    /// The interface of the class for inheriting and customizing database access methods from EF Core to the contexts.
    /// </summary>
    /// <typeparam name="TEntity">The object class for which this instance is being type-set.</typeparam>
    /// <typeparam name="TContext">The context class for which this instance is being type-set.</typeparam>
    public interface IBaseRepository<TEntity, TContext> where TEntity : class where TContext : class
    {
        /// <summary>
        /// The generic asynchronous method for registering a new object into the database.
        /// </summary>
        /// <param name="entity">The object to be registered.</param>
        /// <returns>An object of the <see cref="Task{TEntity}"/> type for the newly registered object.</returns>
        Task<TEntity> AddAsync(TEntity entity);
        /// <summary>
        /// The generic async method that registers multiple objects of the same type to the database.
        /// </summary>
        /// <param name="entities">The object to register.</param>
        /// <returns>An object of the <see cref="Task{T}"/> of type <see cref="IEnumerable{TEntity}"/> type for the newly registered objects.</returns>
        Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities);
        /// <summary>
        /// The generic asynchronous method for obtaining an Id-identified database object.
        /// </summary>
        /// <param name="id">The objects identifiying id.</param>
        /// <returns>An object of the <see cref="Task{TEntity}"/> type if any are found.</returns>
        Task<TEntity> FindAsync(Guid id);
        /// <summary>
        /// The generic asynchronous method for retrieving single database objects, filtering them by a list of expressions/predicates.
        /// </summary>
        /// <param name="predicateExpressions">The filtering expressions/predicates.</param>
        /// <param name="includeExpressions">The expressions to define the inner objects in the context data request.</param>
        /// <returns>An object of the <see cref="Task{TEntity}"/> type if any are found.</returns>
        Task<TEntity> GetAsync(List<Expression<Func<TEntity, bool>>> predicateExpressions, string[] includeExpressions = null);
        /// <summary>
        /// The generic asynchronous method for listing database objects, filtering them by a list of expressions/predicates.
        /// </summary>
        /// <param name="predicateExpressions">The filtering expressions/predicates.</param>
        /// <param name="includeExpressions">The expressions to define the inner objects in the context data request.</param>
        /// <param name="page">The page that should be listed.</param>
        /// <param name="pageSize">The size of the page that should be listed.</param>
        /// <returns>Object of type <see cref="List{TEntity}"/> with objects of type TEntity registered in the database (or just in context).</returns >
        Task<List<TEntity>> ListAsync(List<Expression<Func<TEntity, bool>>> predicateExpressions = null, string[] includeExpressions = null, int? page = null, int? pageSize = null);
        /// <summary>
        /// The generic method for updating an object of the database.
        /// </summary>
        /// <param name="entity">The object to be updated.</param>
        /// <returns>An object of the <see cref="Task{TEntity}"/> type for the updated object.</returns>
        TEntity Update(TEntity entity);
        /// <summary>
        /// The generic method for updating a list of objects of the database.
        /// </summary>
        /// <param name="entities">The list of objects to be updated.</param>
        /// <returns>An object of the <see cref="Task{T}"/> of a <see cref="List{TEntity}"/> type for the updated objects.</returns>
        IEnumerable<TEntity> UpdateRange(List<TEntity> entities);
        /// <summary>
        /// The generic method for deleting an object from the database.
        /// </summary>
        /// <param name="entity">The object that will be deleted.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/>: if the process is successful;</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/>: if process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        bool Delete(TEntity entity);
        /// <summary>
        /// The generic method for deleting a series of object from the database.
        /// </summary>
        /// <param name="entities">The objects that will be deleted.</param>
        /// <returns>
        /// <list type="bullet">
        /// <item>
        /// <description><see langword="True"/>: if the process is successful;</description>
        /// </item>
        /// <item>
        /// <description><see langword="False"/>: if process fails.</description>
        /// </item>
        /// </list>
        /// </returns>
        bool DeleteRange(IEnumerable<TEntity> entities);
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
