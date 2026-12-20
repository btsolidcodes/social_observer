using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SC.SocialObserver.AuthManager.Domain.Entity;
using SC.SocialObserver.AuthManager.Domain.Enumerator;
using SC.SocialObserver.AuthManager.Domain.Interface.Service;
using SC.SocialObserver.AuthManager.Domain.Properties;
using SC.SocialObserver.AuthManager.Domain.Utils;
using SC.SocialObserver.BaseLibraries.Application.Settings;
using SC.SocialObserver.BaseLibraries.Domain.Enumerator;
using SC.SocialObserver.BaseLibraries.Domain.Interface;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SC.SocialObserver.AuthManager.Domain.Service
{
    /// <inheritdoc cref="IIdentityService"/>
    public class IdentityService : CommonService, IIdentityService
    {
        private readonly JwksSettings _jwksSettings;
        private readonly Lazy<SignInManager<User>> _signInManager;
        private readonly Lazy<UserManager<User>> _userManager;
        private readonly string _defaultPassword;

        /// <summary>
        /// The <see cref="IdentityService"/>'s constructor.
        /// </summary>
        /// <param name="baseAuthSettings">The surface of the <see cref="BaseAuthSettings"/> registered service for distributed access across other services/classes.</param>
        /// <param name="signInManager">The surface of the <see cref="SignInManager{TUser}"/> registered service for distributed access across other services/classes.</param>
        /// <param name="userManager">The surface of the <see cref="UserManager{TUser}"/> registered service for distributed access across other services/classes.</param>
        /// <param name="baseUnitOfWork">The surface of the <see cref="IBaseUnitOfWork"/> registered service for distributed access across other services/classes.</param>
        /// <param name="configuration">The application configuration that supplies the default password for new users.</param>
        public IdentityService(Lazy<BaseAuthSettings> baseAuthSettings, Lazy<SignInManager<User>> signInManager, Lazy<UserManager<User>> userManager, Lazy<IBaseUnitOfWork> baseUnitOfWork, IConfiguration configuration) : base(baseUnitOfWork)
        {
            _jwksSettings = baseAuthSettings != null ? baseAuthSettings.Value.JwksSettings : throw new ArgumentNullException(nameof(baseAuthSettings));
            _signInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _defaultPassword = configuration != null ? configuration["BaseUsersSettings:DefaultPassword"] : throw new ArgumentNullException(nameof(configuration));
        }

        /// <inheritdoc cref="IIdentityService.LoginAsync(string, string)"/>
        public async Task<Login> LoginAsync(string userName, string password)
        {
            User user = await _userManager.Value.FindByEmailAsync(userName);
            if (user == null)
                throw new KeyNotFoundException(string.Format(BusinessErrorMessages.UserNotFound, userName));

            SignInResult signInResult = await _signInManager.Value.PasswordSignInAsync(user.UserName, password, false, false);

            if (signInResult.Succeeded)
                return GenerateAccessToken(user);

            return null;
        }

        /// <summary>
        /// The method for generating an access token for an authenticated user.
        /// </summary>
        /// <param name="user">The authenticated user object.</param>
        /// <returns>A <see cref="Login"/> object with the access token information.</returns>
        private Login GenerateAccessToken(User user)
        {
            SymmetricSecurityKey symmetricSecurityKey = new(Encoding.UTF8.GetBytes(_jwksSettings.Key));
            SymmetricSecurityKey signingKey = new(Encoding.UTF8.GetBytes(_jwksSettings.IssuerSigningKey));
            SigningCredentials signingCredentials = new(symmetricSecurityKey, SecurityAlgorithms.HmacSha256Signature);

            return SetTokenClaims(user, signingKey, signingCredentials);
        }

        /// <summary>
        /// The private method that creates/sets the access token for a Claim Based Policy or a Role Based Policy.
        /// </summary>
        /// <param name="user">The user object, containing its available claims and roles.</param>
        /// <param name="signingKey">The signing key for the token.</param>
        /// <param name="signingCredentials">The signing credentials for the token.</param>
        /// <returns>A <see cref="string"/> containing the access token.</returns>
        private Login SetTokenClaims(User user, SymmetricSecurityKey signingKey, SigningCredentials signingCredentials)
        {
            string claimClient = "";
            List<System.Security.Claims.Claim> claims = [new System.Security.Claims.Claim(nameof(User.ApplicationId), user.ApplicationId.ToString())];

            foreach (UserClaim userClaim in user.UsersClaims)
            {
                if (userClaim.ClaimType == nameof(User.Application.Client))
                    claimClient = userClaim.ClaimValue;

                claims.Add(new System.Security.Claims.Claim(userClaim.ClaimType, userClaim.ClaimValue));
            }

            ClaimsIdentity claimsIdentity = new(claims.OrderBy(x => x.Type).ToList());

            SecurityTokenDescriptor securityTokenDescriptor = new()
            {
                Audience = $"{claimClient}",
                IssuedAt = DateTime.Now,
                Issuer = _jwksSettings.Issuer,
                SigningCredentials = signingCredentials,
                Subject = claimsIdentity,
                Expires = DateTime.Now.AddDays(1)
            };

            JwtSecurityTokenHandler jwtSecurityTokenHandler = new();
            SecurityToken securityToken = jwtSecurityTokenHandler.CreateJwtSecurityToken(securityTokenDescriptor);
            securityToken.SigningKey = signingKey;

            string accessToken = jwtSecurityTokenHandler.WriteToken(securityToken);

            return new Login(accessToken, securityTokenDescriptor.Expires.Value);
        }

        /// <inheritdoc cref="IIdentityService.CreateUserAsync(User, int)"/>
        public async Task<User> CreateUserAsync(User newUser, int role)
        {
            if (string.IsNullOrWhiteSpace(_defaultPassword))
                throw new InvalidOperationException("Configure BaseUsersSettings:DefaultPassword before creating users.");

            SetNewUserClaims(ref newUser, role);

            IdentityResult result = await _userManager.Value.CreateAsync(newUser, _defaultPassword);

            if (result.Succeeded)
                return newUser;

            StringBuilder sbErrors = new();
            foreach (IdentityError error in result.Errors)
                sbErrors.Append($"|{error.Description}");

            string errorMessages = sbErrors.ToString();
            errorMessages += string.Format(BusinessErrorMessages.ErrorCreatingUser, newUser.Email);

            throw new Exception(errorMessages);
        }

        /// <summary>
        /// The method for setting the claims of a new user.
        /// </summary>
        /// <param name="newUser">The new user object.</param>
        /// <param name="role">The role of the new user.</param>
        private void SetNewUserClaims(ref User newUser, int role)
        {
            if (role == (int)UserRoles.EnumRoles.Support)
                role = (int)UserRoles.EnumRoles.Admin;

            string roleToClaim = Enum.GetName(typeof(UserRoles.EnumRoles), role);
            string clientName = newUser.Application.Client.Name;
            string applicationName = newUser.Application.Name;

            newUser.UsersClaims = new List<UserClaim>
            {
                new UserClaim
                {
                    Created = DateTimeOffset.Now,
                    Status = (int)BaseStatus.EnumStatus.Active,
                    ClaimType = roleToClaim,
                    ClaimValue = applicationName
                },
                new UserClaim
                {
                    Created = DateTimeOffset.Now,
                    Status = (int)BaseStatus.EnumStatus.Active,
                    ClaimType = nameof(User.Application.Client),
                    ClaimValue = clientName
                },
                new UserClaim
                {
                    Created = DateTimeOffset.Now,
                    Status = (int)BaseStatus.EnumStatus.Active,
                    ClaimType = nameof(User.Application),
                    ClaimValue = applicationName
                },
                new UserClaim
                {
                    Created = DateTimeOffset.Now,
                    Status = (int)BaseStatus.EnumStatus.Active,
                    ClaimType = nameof(User.Email),
                    ClaimValue = newUser.Email
                },
                new UserClaim
                {
                    Created = DateTimeOffset.Now,
                    Status = (int)BaseStatus.EnumStatus.Active,
                    ClaimType = nameof(User.UserName),
                    ClaimValue = newUser.UserName
                },
                new UserClaim
                {
                    Created = DateTimeOffset.Now,
                    Status = (int)BaseStatus.EnumStatus.Active,
                    ClaimType = nameof(User.DisplayName),
                    ClaimValue = newUser.DisplayName
                },
                new UserClaim
                {
                    Created = DateTimeOffset.Now,
                    Status = (int)BaseStatus.EnumStatus.Active,
                    ClaimType = nameof(User.Status),
                    ClaimValue = newUser.Status.ToString()
                }
            };
        }
    }
}
