using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.BaseLibraries.Data.Internal.Properties;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SC.SocialObserver.BaseLibraries.Data.Internal.Repository
{
    /// <summary>
    /// The class for inheriting and customizing database access methods from EF Core to the contexts.
    /// </summary>
    /// <typeparam name="TEntity">The object class for which this instance is being type-set.</typeparam>
    /// <typeparam name="TContext">The context class for which this instance is being type-set.</typeparam>
    public class BaseRepository<TEntity, TContext> : BaseUnitOfWork<TContext>, IBaseRepository<TEntity, TContext> where TEntity : class where TContext : DbContext
    {
        /// <summary>
        /// The instance of the context db set for the model reference during the database access.
        /// </summary>
        protected DbSet<TEntity> _dbSet;

        /// <summary>
        /// The <see cref="BaseRepository{TEntity, TContext}"/>'s constructor.
        /// </summary>
        /// <param name="context">The instance of the <see cref="Lazy{TContext}"/> registered service for distributed access accross other services/classes.</param>
        public BaseRepository(Lazy<TContext> context) : base(context)
        {
            _dbSet = _dbContext.Set<TEntity>();
        }

        /// <inheritdoc cref="IBaseRepository{TEntity, TContext}.AddAsync(TEntity)"/>
        public async Task<TEntity> AddAsync(TEntity entity)
        {
            try
            {
                //Adding the object to the context scope only and checking the result of the operation.
                if ((await _dbSet.AddAsync(entity)).State.Equals(EntityState.Added))
                    return entity;

                //The process failed - return null.
                return null;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(DataInternalErrorMessages.ErrorAddingEntity, entity.GetType().Name);
                throw TreatDataLayerException(new Exception(errorMessage, ex));
            }
        }

        /// <inheritdoc cref="IBaseRepository{TEntity, TContext}.AddRangeAsync(IEnumerable{TEntity})"/>
        public async Task<IEnumerable<TEntity>> AddRangeAsync(IEnumerable<TEntity> entities)
        {
            try
            {
                await _dbSet.AddRangeAsync(entities);

                return entities;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(DataInternalErrorMessages.ErrorAddingEntity, entities.GetType().Name);
                throw TreatDataLayerException(new Exception(errorMessage, ex));
            }
        }

        /// <inheritdoc cref="IBaseRepository{TEntity, TContext}.FindAsync(Guid)"/>
        public async Task<TEntity> FindAsync(Guid id)
        {
            try
            {
                return await _dbSet.FindAsync(id);
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(DataInternalErrorMessages.ErrorFindingEntity, id);
                throw TreatDataLayerException(new Exception(errorMessage, ex));
            }
        }

        /// <inheritdoc cref="IBaseRepository{TEntity, TContext}.GetAsync(List{Expression{Func{TEntity, bool}}}, string[])"/>
        public async Task<TEntity> GetAsync(List<Expression<Func<TEntity, bool>>> predicateExpressions, string[] includeExpressions = null)
        {
            try
            {
                //This sets the object for the type of entity that allows querying the database inside of the Linq scope.
                IQueryable<TEntity> entities = _dbSet.AsQueryable();

                //Checking if there's any include expressions.
                if (includeExpressions != null)
                    //Sweeping through the include expressions and applying them to the queryable object.
                    foreach (string expression in includeExpressions)
                        //The entities may be empty, so, before using them, checking if they have value.
                        if (entities != null)
                            //Applying the include expression.
                            entities = entities.Include(expression);

                //Checking if there's any predicate expressions.
                if (predicateExpressions == null)
                    return await entities.FirstOrDefaultAsync();

                //Sweeping through the predicate expressions and applying them to the queryable object.
                foreach (Expression<Func<TEntity, bool>> item in predicateExpressions)
                    //Applying the Linq Where function for each predicate expression.
                    entities = entities.Where(item).AsQueryable();

                //Returning the filtered entities.
                return await entities.FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                throw TreatDataLayerException(ex);
            }
        }

        /// <inheritdoc cref="IBaseRepository{TEntity, TContext}.ListAsync(List{Expression{Func{TEntity, bool}}}, string[], int?,int?)"/>
        public async Task<List<TEntity>> ListAsync(List<Expression<Func<TEntity, bool>>> predicateExpressions = null, string[] includeExpressions = null, int? page = null, int? pageSize = null)
        {
            try
            {
                //This sets the object for the type of entity that allows querying the database inside of the Linq scope.
                IQueryable<TEntity> entities = _dbSet.AsQueryable();

                //Checking if there's any include expressions.
                if (includeExpressions != null)
                    //Sweeping through the include expressions and applying them to the queryable object.
                    foreach (string expression in includeExpressions)
                        //The entities may be empty, so, before using them, checking if they have value.
                        if (entities != null)
                            //Applying the include expression.
                            entities = entities.Include(expression);

                //Checking if there's any predicate expressions.
                if (predicateExpressions == null)
                    if (page.HasValue && pageSize.HasValue)
                        return await entities.Take((page.Value - 1) * pageSize.Value).ToListAsync();
                    else
                        return await entities.ToListAsync();

                //Sweeping through the predicate expressions and applying them to the queryable object.
                foreach (Expression<Func<TEntity, bool>> item in predicateExpressions)
                    //Applying the Linq Where function for each predicate expression.
                    entities = entities.Where(item).AsQueryable();

                //Returning the filtered entities.
                if (page.HasValue && pageSize.HasValue)
                    return await entities.Take((page.Value - 1) * pageSize.Value).ToListAsync();
                else
                    return await entities.ToListAsync();
            }
            catch (Exception ex)
            {
                throw TreatDataLayerException(ex);
            }
        }

        /// <inheritdoc cref="IBaseRepository{TEntity, TContext}.Update(TEntity)"/>
        public TEntity Update(TEntity entity)
        {
            try
            {
                //Updating the object in the database context and checking the result of the operation.
                if ((_dbSet.Update(entity)).State.Equals(EntityState.Modified))
                    return entity;

                //The process failed - return null.
                return null;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(DataInternalErrorMessages.ErrorUpdatingEntity, entity.GetType().Name);
                throw TreatDataLayerException(new Exception(errorMessage, ex));
            }
        }

        /// <inheritdoc cref="IBaseRepository{TEntity, TContext}.UpdateRange(List{TEntity})"/>
        public IEnumerable<TEntity> UpdateRange(List<TEntity> entities)
        {
            try
            {
                //Updating the object in the database context and checking the result of the operation.
                _dbSet.UpdateRange(entities);
                return entities;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(DataInternalErrorMessages.ErrorUpdatingEntity, entities.GetType().Name);
                throw TreatDataLayerException(new Exception(errorMessage, ex));
            }
        }

        /// <inheritdoc cref="IBaseRepository{TEntity, TContext}.Delete(TEntity)"/>
        public bool Delete(TEntity entity)
        {
            try
            {
                //Removing the object from the database context and checking the result of the operation.
                if (_dbSet.Remove(entity).State.Equals(EntityState.Deleted))
                    return true;

                //The process failed - return null.
                return false;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(DataInternalErrorMessages.ErrorDeletingEntity, entity.GetType().Name);
                throw TreatDataLayerException(new Exception(errorMessage, ex));
            }
        }

        /// <inheritdoc cref="IBaseRepository{TEntity, TContext}.DeleteRange(IEnumerable{TEntity})"/>
        public bool DeleteRange(IEnumerable<TEntity> entities)
        {
            try
            {
                _dbSet.RemoveRange(entities);
                return true;
            }
            catch (Exception ex)
            {
                string errorMessage = string.Format(DataInternalErrorMessages.ErrorDeletingEntity, entities.GetType().Name);
                throw TreatDataLayerException(new Exception(errorMessage, ex));
            }
        }
    }
}
