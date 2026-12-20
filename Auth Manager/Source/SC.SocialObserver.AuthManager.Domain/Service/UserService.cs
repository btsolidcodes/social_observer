using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Enumerator;
using SC.SocialObserver.AuthManager.Domain.Interface.Repository;
using SC.SocialObserver.AuthManager.Domain.Interface.Service;
using SC.SocialObserver.AuthManager.Domain.Properties;
using SC.SocialObserver.AuthManager.Domain.Utils;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Service
{
    /// <inheritdoc cref="IUserService"/>
    public class UserService : CommonService, IUserService
    {
        private readonly Lazy<IApplicationRepository> _applicationRepository;
        private readonly Lazy<IBaseUnitOfWork> _baseUnitOfWork;
        private readonly Lazy<IIdentityService> _identityService;
        private readonly Lazy<IUserRepository> _userRepository;

        /// <summary>
        /// The <see cref="UserService"/>'s constructor.
        /// </summary>
        /// <param name="applicationRepository">The interface surface of the <see cref="IApplicationRepository"/> registered service for distributed access across other services/classes.</param>
        /// <param name="baseUnitOfWork">The interface surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="identityService">The interface surface of the <see cref="IIdentityService"/> registered service for distributed access across other services/classes.</param>
        /// <param name="userRepository">The interface surface of the <see cref="IUserRepository"/> registered service for distributed access across other services/classes.</param>
        public UserService(Lazy<IApplicationRepository> applicationRepository, Lazy<IBaseUnitOfWork> baseUnitOfWork, Lazy<IIdentityService> identityService, Lazy<IUserRepository> userRepository) : base(baseUnitOfWork)
        {
            _applicationRepository = applicationRepository ?? throw new ArgumentNullException(nameof(applicationRepository));
            _baseUnitOfWork = baseUnitOfWork ?? throw new ArgumentNullException(nameof(baseUnitOfWork));
            _identityService = identityService ?? throw new ArgumentNullException(nameof(identityService));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        }

        /// <inheritdoc cref="IUserService.CreateAsync(User, int)"/>
        public async Task<User> CreateAsync(User dataModel, int role)
        {
            Application existingApplication = await CheckIfApplicationExists(dataModel.ApplicationId);

            dataModel.Application = existingApplication;
            dataModel.ApplicationId = Guid.Empty;

            return await _identityService.Value.CreateUserAsync(dataModel, role);
        }

        /// <inheritdoc cref="IUserService.GetAsync(Guid)"/>
        public async Task<User> GetAsync(Guid id)
        {
            return await _userRepository.Value.FindAsync(id);
        }

        /// <inheritdoc cref="IUserService.ListAsync(Guid?, Guid?, string, int?, DateTime?)"/>
        public async Task<List<User>> ListAsync(Guid? applicationId, Guid? clientId, string email, int? status, DateTime? createdStart)
        {
            List<Expression<Func<User, bool>>> predicate = [];

            if (applicationId.HasValue)
                predicate.Add(x => x.ApplicationId == applicationId.Value);

            if (clientId.HasValue)
                predicate.Add(x => x.Application.ClientId == clientId.Value);

            if (!string.IsNullOrWhiteSpace(email))
                predicate.Add(x => x.Email.ToLower().Contains(email.ToLower()));

            if (status.HasValue)
                predicate.Add(x => x.Status == status.Value);
            else
                predicate.Add(x => x.Status == (int)UserStatus.EnumStatus.Active);

            if (createdStart.HasValue)
                predicate.Add(x => x.Created.Date >= createdStart.Value.Date);

            List<User> result = await _userRepository.Value.ListAsync(predicate, [nameof(User.Application), $"{nameof(User.Application)}.{nameof(User.Application.Client)}"]);

            if (result?.Count > 0)
                result = [.. result.OrderBy(x => x.ApplicationId).ThenBy(x => x.Status).ThenByDescending(x => x.Created).ThenBy(x => x.Email)];

            return result;
        }

        /// <inheritdoc cref="IUserService.UpdateAsync(User, bool)"/>
        public async Task<User> UpdateAsync(User dataModel, bool commit = true)
        {
            User existingModel = await CheckIfExists(dataModel.Id);

            existingModel.DisplayName = dataModel.DisplayName;
            existingModel.Status = dataModel.Status;

            existingModel = _userRepository.Value.Update(existingModel);

            if (existingModel != null && commit)
                await _baseUnitOfWork.Value.CommitAsync();

            return existingModel;
        }

        /// <inheritdoc cref="IUserService.DeleteAsync(Guid, bool)"/>
        public async Task<bool> DeleteAsync(Guid id, bool commit = true)
        {
            User existingModel = await CheckIfExists(id);

            bool result = _userRepository.Value.Delete(existingModel);

            if (result && commit)
                await _baseUnitOfWork.Value.CommitAsync();

            return result;
        }

        /// <summary>
        /// The method for checking if a given data model already exists in the database.
        /// </summary>
        /// <param name="applicationId">The Id of the object that will be checked if exists in the database.</param>
        /// <returns>A <see cref="Application"/> object for the result of the process.</returns>
        private async Task<Application> CheckIfApplicationExists(Guid applicationId)
        {
            Application existingModel = await _applicationRepository.Value.FindAsync(applicationId);

            if (existingModel == null)
                throw new KeyNotFoundException(string.Format(BusinessErrorMessages.ObjectIdNotFoundError, nameof(Application), applicationId));

            return existingModel;
        }

        /// <summary>
        /// The method for checking if a given data model already exists in the database.
        /// </summary>
        /// <param name="userId">The Id of the object that will be checked if exists in the database.</param>
        /// <returns>A <see cref="User"/> object for the result of the process.</returns>
        private async Task<User> CheckIfExists(Guid userId)
        {
            User existingModel = await _userRepository.Value.FindAsync(userId);

            if (existingModel == null)
                throw new KeyNotFoundException(string.Format(BusinessErrorMessages.ObjectIdNotFoundError, nameof(User), userId));

            return existingModel;
        }
    }
}
