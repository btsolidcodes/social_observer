using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using SC.SocialObserver.BaseLibraries.Application.Settings;
using System;
using System.Collections.Generic;
using System.Text;

namespace SC.SocialObserver.BaseLibraries.Service.Extension
{
    /// <summary>
    /// The static extension class for setting and configuring authentication and authorization behaviors.
    /// </summary>
    public static class BaseAuthExtension
    {
        /// <summary>
        /// The static method for configuring the authentication parameters.
        /// </summary>
        /// <param name="tupleServiceCollectionConfiguration">A <see cref="Tuple{T1, T2}"/> of the service interface surface and application settings for distributed access across other services/classes.</param>
        public static void ConfigureAuthentication(this (IServiceCollection, IConfiguration) tupleServiceCollectionConfiguration)
        {
            //Retrieving the Auth Settings.
            BaseAuthSettings authSettings = tupleServiceCollectionConfiguration.Item1.BuildServiceProvider().GetRequiredService<BaseAuthSettings>();

            //Adding the JWT authentication scheme and token configurations.
            tupleServiceCollectionConfiguration.Item1
            //Adding the authentication schemes.
            .AddAuthentication(configuration =>
            {
                //This sets the default scheme for the authentication process.
                configuration.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                //This sets the default scheme for the validation of the token parameters given for the authentication process.
                configuration.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            //Adding the JWT Token schemes and token parameters.
            .AddJwtBearer(configuration =>
            {
                //This removes the requirement of token https metadata section.
                configuration.RequireHttpsMetadata = false;
                //This sets the option of saving the token in the Microsoft.AspNetCore.Authentication.AuthenticationProperties after a successful authentication.
                configuration.SaveToken = false;
                //Setting the token validation parameters.
                configuration.TokenValidationParameters = new()
                {
                    //Setting the inverval for a generation timestamp difference that's acceptable.
                    ClockSkew = TimeSpan.FromMinutes(authSettings.JwksSettings.DefaultClockSkew),
                    //Setting the token decryption key.
                    TokenDecryptionKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authSettings.JwksSettings.Key)),
                    //Setting the token audience property as a requirement.
                    RequireAudience = authSettings.JwtAuthenticationSettings.RequireAudience,
                    //Setting the token signature property as a requirement.
                    RequireSignedTokens = authSettings.JwtAuthenticationSettings.RequireSignedTokens,
                    //Setting the token expiration property as a requirement.
                    RequireExpirationTime = authSettings.JwtAuthenticationSettings.RequireExpirationTime,
                    //Setting the token audience as a property to be content-verified.
                    ValidateAudience = authSettings.JwtAuthenticationSettings.ValidateAudience,
                    //Setting the default audience that is valid for this token parameters.
                    ValidAudience = authSettings.JwtAuthenticationSettings.ValidAudience,
                    //Setting the token issuer as a property to be content-verified.
                    ValidateIssuer = authSettings.JwtAuthenticationSettings.ValidateIssuer,
                    //Setting the default issuer that is valid for this token parameters.
                    ValidIssuer = authSettings.JwksSettings.Issuer,
                    //Setting the issuer signing key as a property to be content-verified.
                    ValidateIssuerSigningKey = authSettings.JwtAuthenticationSettings.ValidateIssuerSigningKey,
                    //Setting the issuer signing key.
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(authSettings.JwksSettings.IssuerSigningKey)),
                    //Setting the token's lifetime as a property to be content-verified.
                    ValidateLifetime = authSettings.JwtAuthenticationSettings.ValidateLifetime,
                };
            });
        }

        /// <summary>
        /// The static method for configuring the authorization policies and requirements.
        /// </summary>
        /// <param name="serviceCollection">The <see cref="IServiceCollection"/> interface surface of registered services for distributed access across other services/classes.</param>
        public static void ConfigureAuthorization(this IServiceCollection serviceCollection)
        {
            //Retrieving the Auth Settings.
            BaseAuthSettings authSettings = serviceCollection.BuildServiceProvider().GetRequiredService<BaseAuthSettings>();

            //This checks the available policies and sets them.
            if (authSettings?.AuthorizationPolicySettings?.AuthPolicies?.Count > 0)
            {
                foreach (AuthPolicy policyItem in authSettings.AuthorizationPolicySettings.AuthPolicies)
                {
                    List<IAuthorizationRequirement> authorizationRequirements = [];

                    foreach (Claim claim in policyItem.Claims)
                        authorizationRequirements.Add(new ClaimsAuthorizationRequirement(claim.Type, claim.Values));

                    AuthorizationPolicyBuilder completeAuthorizationPolicyBuilder = new();
                    completeAuthorizationPolicyBuilder.AddRequirements([.. authorizationRequirements]);
                    serviceCollection.AddAuthorization(options => options.AddPolicy(policyItem.Name, completeAuthorizationPolicyBuilder.Build()));
                }
            }
        }
    }
}
