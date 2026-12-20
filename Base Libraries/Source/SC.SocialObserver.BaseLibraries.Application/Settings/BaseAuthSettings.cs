using System.Collections.Generic;

namespace SC.SocialObserver.BaseLibraries.Application.Settings
{
    /// <summary>
    /// The class that brings together the properties for Authentication and Authorization configurations.
    /// </summary>
    public class BaseAuthSettings
    {
        /// <summary>
        /// The default confguration for the Application's Authorization Policy settings.
        /// </summary>
        public AuthorizationPolicySettings AuthorizationPolicySettings { get; set; }
        /// <summary>
        /// The default confguration for the Application's JWT Authentication settings.
        /// </summary>
        public JwtAuthenticationSettings JwtAuthenticationSettings { get; set; }
        /// <summary>
        /// The default confguration for the Application's JWT Security settings.
        /// </summary>
        public JwksSettings JwksSettings { get; set; }
    }

    /// <summary>
    /// The class for holding the properties that receive the static values of the JWKS Root Settings.
    /// </summary>
    public class JwksSettings
    {
        /// <summary>
        /// The JWT clock skew (interval between generation and consumption tolerance).
        /// </summary>
        public double DefaultClockSkew { get; set; }
        /// <summary>
        /// The JWT token issuer.
        /// </summary>
        public string Issuer { get; set; }
        /// <summary>
        /// The JWT token issuer signing key.
        /// </summary>
        public string IssuerSigningKey { get; set; }
        /// <summary>
        /// The JWT token credential key.
        /// </summary>
        public string Key { get; set; }
    }

    /// <summary>
    /// The class for holding the properties that receive the static values of the JWKS Authentication Settings.
    /// </summary>
    public class JwtAuthenticationSettings
    {
        /// <summary>
        /// The flag to set the Audience Requirement.
        /// </summary>
        public bool RequireAudience { get; set; }
        /// <summary>
        /// The flag to set the Token Expiration Requirement.
        /// </summary>
        public bool RequireExpirationTime { get; set; }
        /// <summary>
        /// The flag to set HTTPS Metadata Requirement.
        /// </summary>
        public bool RequireHttpsMetadata { get; set; }
        /// <summary>
        /// The flag to set the Signed Token Requirement.
        /// </summary>
        public bool RequireSignedTokens { get; set; }
        /// <summary>
        /// The flag to set the hold of the Token.
        /// </summary>
        public bool SaveToken { get; set; }
        /// <summary>
        /// The flag to set the Audience Validation Requirement.
        /// </summary>
        public bool ValidateAudience { get; set; }
        /// <summary>
        /// The JWT token destinated audience.
        /// </summary>
        public string ValidAudience { get; set; }
        /// <summary>
        /// The flag to set the Lifetime Validation Requirement.
        /// </summary>
        public bool ValidateLifetime { get; set; }
        /// <summary>
        /// The flag to set the Issuer Validation Requirement.
        /// </summary>
        public bool ValidateIssuer { get; set; }
        /// <summary>
        /// The flag to set the Issuer Signing Key Validation Requirement.
        /// </summary>
        public bool ValidateIssuerSigningKey { get; set; }
    }

    /// <summary>
    /// The class for holding the properties that receive the static values of the Authorization and Authentication Settings.
    /// </summary>
    public class AuthorizationPolicySettings
    {
        /// <summary>
        /// The list of available/loaded policies.
        /// </summary>
        public List<AuthPolicy> AuthPolicies { get; set; }
    }

    /// <summary>
    /// The class for holding each of the policies detailed properties.
    /// </summary>
    public class AuthPolicy
    {
        /// <summary>
        /// The name of the policy.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The list of roles that define the policy requirements.
        /// </summary>
        public List<Role> Roles { get; set; }
        /// <summary>
        /// The type of the properties for the policy.
        /// </summary>
        public List<Claim> Claims { get; set; }
    }

    /// <summary>
    /// The class for holding the properties for the configured Roles.
    /// </summary>
    public class Role
    {
        /// <summary>
        /// The name of the role.
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// The claims that constitute a role.
        /// </summary>
        public List<Claim> Claims { get; set; }
    }

    /// <summary>
    /// The class for holding the properties for the configured Claims.
    /// </summary>
    public class Claim
    {
        /// <summary>
        /// The type of the claim.
        /// </summary>
        public string Type { get; set; }
        /// <summary>
        /// The acceptable values for the claims.
        /// </summary>
        public List<string> Values { get; set; }
    }
}
