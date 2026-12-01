namespace IdentityServer;

using Duende.IdentityServer;
using Duende.IdentityServer.Models;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
            //new IdentityResource("roles", "User roles", new[] { JwtClaimTypes.Role })
        };

    public static IEnumerable<ApiScope> ApiScopes =>
       new ApiScope[]
        {
            new ApiScope(name: "read", displayName: "Read", userClaims: new[] { "role" }),
            new ApiScope(name: "create", displayName: "Create", userClaims: new[] { "role" }),
            new ApiScope(name: "update", displayName: "Update", userClaims: new[] { "role" }),
            new ApiScope(name: "delete", displayName: "Delete", userClaims: new[] { "role" })
        };

    public static IEnumerable<Client> Clients =>
         new Client[]
            {
                new Client
                {
                    ClientId = "OnlineShoppingAPI",

                    // no interactive user, use the clientid/secret for authentication
                    AllowedGrantTypes = GrantTypes.ClientCredentials,

                    // secret for authentication
                    ClientSecrets = { new Secret("secret".Sha256()) },

                    // scopes that client has access to
                    AllowedScopes = { "read","create","update","delete" }
                },
                new Client{
                    ClientId = "swagger_ui",
    
                    // Public clients (like Swagger running in a browser) do NOT need a client secret!
                    RequireClientSecret = false,

                    AllowedGrantTypes = GrantTypes.Code,

                    // Automatically enable PKCE for security (required for public clients)
                    RequirePkce = true,

                    // Where Swagger expects the redirect from IdentityServer
                    // (Make sure this matches your API project's URL and Swagger's built-in redirect path!)
                    RedirectUris = { "http://localhost:5011/swagger/oauth2-redirect.html" },// where to redirect to after login
                    PostLogoutRedirectUris = { "http://localhost:5011/swagger/index.html" },// where to redirect to after logout
                     AllowOfflineAccess = true,
                    // What scopes (APIs and identity info) this client is allowed to request
                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile,                        
                       // "roles",
                        "read",
                        "create",
                        "update",
                        "delete"     // Your cart API scope
                    },

                    // 2. Set how long refresh tokens can live (e.g., 30 days)
                    RefreshTokenUsage = TokenUsage.ReUse,
                    RefreshTokenExpiration = TokenExpiration.Absolute,
                    AbsoluteRefreshTokenLifetime = 2592000, // 30 days in seconds
                    AccessTokenLifetime = 900
                },
                 new Client
                {
                    ClientId = "web",
                    ClientSecrets = { new Secret("secret".Sha256()) },

                    AllowedGrantTypes = GrantTypes.Code,

                    // where to redirect to after login
                    RedirectUris = { "https://localhost:5002/signin-oidc" },

                    // where to redirect to after logout
                    PostLogoutRedirectUris = { "https://localhost:5002/signout-callback-oidc" },

                    AllowedScopes =
                    {
                        IdentityServerConstants.StandardScopes.OpenId,
                        IdentityServerConstants.StandardScopes.Profile
                    }
                }
            };
}
