using Duende.IdentityServer;
using Duende.IdentityServer.Models;

namespace Financial.IdentityServer.Config;

public static class IdentityServerConfig
{
    public static IEnumerable<IdentityResource> GetIdentityResources()
    {
        return new List<IdentityResource>
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            new IdentityResources.Email(),
        };
    }

    public static IEnumerable<ApiScope> GetApiScopes()
    {
        return new List<ApiScope>
        {
            new ApiScope("financial-api", "Financial Management API")
        };
    }

    public static IEnumerable<ApiResource> GetApiResources()
    {
        return new List<ApiResource>
        {
            new ApiResource("financial-api", "Financial Management API")
            {
                Scopes = { "financial-api" }
            }
        };
    }

    public static IEnumerable<Client> GetClients()
    {
        return new List<Client>
        {
            // Angular Frontend Client
            new Client
            {
                ClientId = "financial-app",
                ClientName = "Financial Management App",
                AllowedGrantTypes = GrantTypes.Code,
                RequirePkce = false,  // Temporarily disabled for debugging
                RequireClientSecret = false,

                RedirectUris =
                {
                    "http://localhost:4200/dashboard",
                    "http://localhost:4200/callback",
                    "http://localhost:4200",
                    "http://localhost:4200/assets/silent-refresh.html",
                    "https://yourdomain.com/dashboard",
                    "https://yourdomain.com/callback",
                },

                PostLogoutRedirectUris =
                {
                    "http://localhost:4200",
                    "https://yourdomain.com",
                },

                AllowedCorsOrigins =
                {
                    "http://localhost:4200",
                    "https://yourdomain.com",
                },

                AllowedScopes =
                {
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile,
                    IdentityServerConstants.StandardScopes.Email,
                    IdentityServerConstants.StandardScopes.OfflineAccess,
                    "financial-api"
                },

                AllowAccessTokensViaBrowser = true,
                AccessTokenLifetime = 3600, // 1 hour
                AllowOfflineAccess = true,
            }
        };
    }
}
