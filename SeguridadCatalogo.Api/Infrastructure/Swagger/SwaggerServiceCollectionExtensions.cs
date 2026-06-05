using Microsoft.OpenApi.Models;

namespace SeguridadCatalogo.Api.Infrastructure.Swagger;

public static class SwaggerServiceCollectionExtensions
{
    public static IServiceCollection AddSeguridadCatalogoSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "SeguridadCatalogo API",
                Version = "v1",
                Description = "API REST para catálogo de seguridad, proyectos, contacto y administración."
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Description = "Escribe: Bearer {token}",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer"
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Id = "Bearer",
                            Type = ReferenceType.SecurityScheme
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }

    public static WebApplication UseSeguridadCatalogoSwagger(this WebApplication app)
    {
        app.UseSwagger();

        app.UseSwaggerUI(options =>
        {
            options.DocumentTitle = "SeguridadCatalogo API";
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "SeguridadCatalogo API v1");
            options.RoutePrefix = "swagger";
        });

        return app;
    }
}
