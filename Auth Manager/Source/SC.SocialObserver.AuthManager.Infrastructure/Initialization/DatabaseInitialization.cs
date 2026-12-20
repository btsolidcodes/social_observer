using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using SC.SocialObserver.AuthManager.Application.Settings;
using SC.SocialObserver.AuthManager.Data.Internal.Context;
using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Infrastructure.Initialization;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SC.SocialObserver.AuthManager.Infrastructure.Initialization
{
    /// <summary>
    /// The static class for starting the database initialization processes.
    /// </summary>
    public static class DatabaseInitialization
    {
        private const string AdminClaimType = "Admin";

        /// <summary>
        /// The static method that checks and runs the databases' migrations.
        /// </summary>
        /// <param name="applicationBuilder">The <see cref="IApplicationBuilder"/> interface surface of the application builder for distributed access across other services/classes.</param>
        public static void MigrateContexts(this IApplicationBuilder applicationBuilder)
        {
            BaseDatabaseInitialization.MigrateContext<SCSocialObserverAuthManagerContext>(applicationBuilder);
        }

        /// <summary>
        /// The static method of initially inserting required records into the database.
        /// </summary>
        /// <param name="applicationBuilder">The <see cref="IApplicationBuilder"/> interface surface of the application builder for distributed access across other services/classes.</param>
        public static void SeedDatabases(this IApplicationBuilder applicationBuilder)
        {
            using IServiceScope scope = applicationBuilder.ApplicationServices.GetService<IServiceScopeFactory>().CreateScope();

            SCSocialObserverAuthManagerContext context = scope.ServiceProvider.GetRequiredService<SCSocialObserverAuthManagerContext>();
            UserManager<User> userManager = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

            List<UserClaim> supportUsers = [.. context.UserClaims.Where(x => x.ClaimType == AdminClaimType)];

            BaseUsersSettings baseUsersSettings = scope.ServiceProvider.GetRequiredService<BaseUsersSettings>();

            if (baseUsersSettings.SupportUsers?.Count > 0)
            {
                baseUsersSettings.SupportUsers = baseUsersSettings.SupportUsers.Where(x => !supportUsers.Any(y => y.UserId == y.UserId)).ToList();
                SetDefaultUsersProperties(baseUsersSettings.SupportUsers);
                CreateDefaultUsersClaims(baseUsersSettings.SupportUsers);
            }

            if (baseUsersSettings.SupportUsers.Count > 0)
            {
                foreach (User user in baseUsersSettings.SupportUsers)
                {
                    string password = user.PasswordHash;
                    if (string.IsNullOrWhiteSpace(password))
                        continue;

                    user.PasswordHash = null;
                    userManager.CreateAsync(user, password).GetAwaiter().GetResult();
                }
            }
        }

        /// <summary>
        /// The private method that sets the properties of the default users.
        /// </summary>
        /// <param name="users">The users that'll have their properties set.</param>
        private static void SetDefaultUsersProperties(List<User> users)
        {
            foreach (User user in users)
            {
                user.Created = DateTimeOffset.Now;
                user.Status = (int)UserStatus.EnumStatus.Active;

                user.Application.Created = DateTimeOffset.Now;
                user.Application.Status = (int)UserStatus.EnumStatus.Active;

                user.Application.Client.Created = DateTimeOffset.Now;
                user.Application.Client.Status = (int)UserStatus.EnumStatus.Active;
            }
        }

        /// <summary>
        /// The private method for setting the Admin and the Owner claims of the default users.
        /// </summary>
        /// <param name="users">The users that'll receive their claims.</param>
        private static void CreateDefaultUsersClaims(List<User> users)
        {
            foreach (User user in users)
            {
                user.UsersClaims =
                [
                    new UserClaim
                    {
                        Created = DateTimeOffset.Now,
                        Status = (int)UserStatus.EnumStatus.Active,
                        ClaimType = AdminClaimType,
                        ClaimValue = user.Application.Name
                    },
                    new UserClaim
                    {
                        Created = DateTimeOffset.Now,
                        Status = (int)UserStatus.EnumStatus.Active,
                        ClaimType = nameof(User.Application),
                        ClaimValue = user.Application.Name
                    },
                    new UserClaim
                    {
                        Created = DateTimeOffset.Now,
                        Status = (int)UserStatus.EnumStatus.Active,
                        ClaimType = nameof(Client),
                        ClaimValue = user.Application.Client.Name
                    },
                    new UserClaim
                    {
                        Created = DateTimeOffset.Now,
                        Status = (int)UserStatus.EnumStatus.Active,
                        ClaimType = nameof(User.DisplayName),
                        ClaimValue = user.DisplayName
                    },
                    new UserClaim
                    {
                        Created = DateTimeOffset.Now,
                        Status = (int)UserStatus.EnumStatus.Active,
                        ClaimType = nameof(User.Email),
                        ClaimValue = user.Email
                    },
                    new UserClaim
                    {
                        Created = DateTimeOffset.Now,
                        Status = (int)UserStatus.EnumStatus.Active,
                        ClaimType = nameof(User.Status),
                        ClaimValue = user.Status.ToString()
                    },
                    new UserClaim
                    {
                        Created = DateTimeOffset.Now,
                        Status = (int)UserStatus.EnumStatus.Active,
                        ClaimType = nameof(User.UserName),
                        ClaimValue = user.UserName
                    },
                ];
            }
        }
    }
}
