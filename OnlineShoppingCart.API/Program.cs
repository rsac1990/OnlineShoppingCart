using Asp.Versioning;
using Asp.Versioning.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OnlineShopping.Api;
using OnlineShopping.Api.Interfaces;
using OnlineShopping.Api.Messaging;
using OnlineShopping.Api.Services;
using OnlineShopping.Data.Catalog;
using OnlineShopping.Data.Catalog.Repositories;
using OnlineShopping.Domain.Cart.Business.Interfaces;
using OnlineShopping.Domain.Cart.Data;
using OnlineShopping.Domain.Cart.Data.Repositories;
using OnlineShopping.Domain.Catalog.Interfaces;

var builder = WebApplication.CreateBuilder(args);

//-------------------------------authorization-------------------------------
builder.Services.AddAuthentication("Bearer")
    .AddJwtBearer("Bearer", options =>
    {
        options.Authority = "https://localhost:5001"; // URL where your Duende Identity Server is running
        if (Environment.GetEnvironmentVariable("DOTNET_RUNNING_IN_CONTAINER") == "true")
        {
            options.MetadataAddress = "http://identityserver:8080/.well-known/openid-configuration";
            options.RequireHttpsMetadata = false;
        }
        else
        {
            options.MetadataAddress = "https://localhost:5001/.well-known/openid-configuration";
            options.RequireHttpsMetadata = false; // or true if trusting local dev certs
        }

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = "https://localhost:5001",
            ValidateAudience = false
        };
    });

builder.Services.AddAuthorization();
//------------------------------------------------------------------------
//-------------------------------versioning-------------------------------
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true; // Adds 'api-supported-versions' header to responses
    options.ApiVersionReader = new UrlSegmentApiVersionReader(); // Enforces URL segment versioning
})
.AddMvc()
.AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV"; // Formats groups as 'v1', 'v2', etc., for OpenAPI/Swagger
    options.SubstituteApiVersionInUrl = true;
});
//--------------------------------------------------------------

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();

//-------------------------------swagger to use authentication-------------------------------
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            AuthorizationCode = new OpenApiOAuthFlow
            {
                AuthorizationUrl = new Uri("https://localhost:5001/connect/authorize"),
                TokenUrl = new Uri("https://localhost:5001/connect/token"),
                Scopes = new Dictionary<string, string>
                {
                    { "openid", "OpenID" },
                    { "profile", "Profile" },
                   // { "roles", "Roles" },
                    { "read", "Read Access" },
                    { "create", "Create Access" },
                    { "update", "Update Access" },
                    { "delete", "Delete Access" },
                    { "offline_access", "offline access" },
                }
            }
        }
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "oauth2"
                }
            },
            new[] { "catalog_api", "cart_api" }
        }
    });
});
//----------------------------------------------------------------------------------------------------------------------------
//---------------------------------------Sql server db connection ----------------------------------------------------
var connectionString = builder.Configuration.GetConnectionString("SqlServer")
                       ?? throw new InvalidOperationException("Connection string 'SqlServer' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
//---------------------------------------------------------------------------------------------------------------
//---------------------------------------MONGO db connection ----------------------------------------------------

var mongoConnectionString = builder.Configuration.GetConnectionString("MongoDB")
                            ?? throw new InvalidOperationException("MongoDB connection string not found.");
var databaseName = "OnlineShoppingCarts";

builder.Services.AddSingleton<DBContext>(sp =>
    new DBContext(mongoConnectionString, databaseName));

//---------------------------------------------------------------------------------------------------------------

builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();

builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<ICartRepository, CartRepository>();

builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();

builder.Services.AddSingleton<IMessageProducer, RabbitMQMessageProducer>();

builder.Services.AddHostedService<CartSyncBackgroundWorker>();
builder.Services.AddHostedService<OutboxProcessorBackgroundWorker>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    dbContext.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.OAuthClientId("swagger_ui");
        options.OAuthUsePkce(); // Enable PKCE for security

        // Obtener el proveedor de descripciones de versión creado por el ApiExplorer
        var provider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();

        // Crear dinámicamente un endpoint en el menú desplegable de Swagger por cada versión detectada
        foreach (var description in provider.ApiVersionDescriptions)
        {
            options.SwaggerEndpoint(
                $"/swagger/{description.GroupName}/swagger.json",
                description.GroupName.ToUpperInvariant()
            );
        }
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseMiddleware<TokenLoggingMiddleware>();
app.UseAuthorization();

app.MapControllers();

app.Run();