namespace IdentityServer;

using Duende.IdentityServer.Models;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId()
        };

    public static IEnumerable<ApiScope> ApiScopes =>
       new ApiScope[]
        {
            new ApiScope(name: "read", displayName: "Read"),
            new ApiScope(name: "create", displayName: "Create"),
            new ApiScope(name: "update", displayName: "Update"),
            new ApiScope(name: "delete", displayName: "Delete")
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
                    ClientSecrets =
                    {
                        new Secret("secret".Sha256())
                    },

                    // scopes that client has access to
                    AllowedScopes = { "read","create","update","delete" }
                }
            };
}
