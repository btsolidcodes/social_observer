using Microsoft.EntityFrameworkCore;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SC.SocialObserver.BaseLibraries.Data.Internal.Repository
{
    /// <summary>
    /// The base class for the implementation of the Unit of Work.
    /// </summary>
    public class BaseUnitOfWork<TContext> : IBaseUnitOfWork, IDisposable where TContext : DbContext
    {
        internal const string DbUpdateException = "DbUpdateException";
        internal const string DbUpdateExceptionIndexDuplicateViolation = "Cannot insert duplicate key row in object";
        internal const string DbDuplicateContentViolation = "Duplicate entry";

        /// <summary>
        /// The instance of the <see cref="DbContext"/> for the database access.
        /// </summary>
        protected TContext _dbContext;

        /// <summary>
        /// The <see cref="BaseUnitOfWork{TContext}"/>'s constructor.
        /// </summary>
        /// <param name="context">The instance of the <see cref="Lazy{TContext}"/> registered service for distributed access accross other services/classes.</param>
        public BaseUnitOfWork(Lazy<TContext> context)
        {
            _dbContext = context.Value;
        }

        /// <summary>
        /// The asynchronous method that confirms all of the pending transactions.
        /// </summary>
        /// <returns>An <see cref="int"/> representing the number of entities that had their states' changes confirmed.</returns>
        public async Task<int> CommitAsync()
        {
            try
            {
                //Confirming the transactions.
                return await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw TreatDataLayerException(ex);
            }
        }

        /// <summary>
        /// The method for implementing the GC for this context.
        /// </summary>
        public void Dispose()
        {
            //This disposes of the context.
            _dbContext.Dispose();

            //This prevents the GC to run the Finalize() for objects that implement it.
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// The private method that an exception was raised by the data context layer.
        /// </summary>
        /// <param name="exception">The exception to be trated.</param>
        /// <returns>An <see cref="Exception"/> object with the database context layer informations configured.</returns>
        internal static Exception TreatDataLayerException(Exception exception)
        {
            //This holds the exception's messages.
            string exceptionMessages = exception.Message;

            //This checks if there's an inner message for the exception and, if there is, sets it to the exception help link.
            if (!string.IsNullOrWhiteSpace(exception?.InnerException?.Message))
                exceptionMessages += $" {exception.InnerException.Message}";

            //Setting the error trace message.
            string trace = !string.IsNullOrEmpty(exception.StackTrace) ? exception.StackTrace.Split("at").LastOrDefault().Split("\\").LastOrDefault().Replace("cs:line", "cs: line") : "";

            //Setting the trace into the exception help link.
            exceptionMessages = exceptionMessages.Replace("\"", "").Replace("\r", "").Replace("\n", " ");
            exceptionMessages = $"An error was triggered in the database layer: {trace}. {exceptionMessages}";

            //Checking the type of the exception.
            if (exception.GetType().Name.Equals(DbUpdateException))
            {
                DbUpdateException dbUpdateException = new(exceptionMessages);
                if (exception.InnerException.Message.Contains(DbUpdateExceptionIndexDuplicateViolation) || exception.InnerException.Message.Contains(DbDuplicateContentViolation))
                    dbUpdateException.HelpLink += DbUpdateExceptionIndexDuplicateViolation;
                return dbUpdateException;
            }

            //Returning the configured exception.
            return new Exception(exceptionMessages);
        }
    }
}
