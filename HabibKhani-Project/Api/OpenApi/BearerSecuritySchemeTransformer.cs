using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi.Models;

namespace Api.OpenApi;

public sealed class BearerSecuritySchemeTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Info.Title = "Masaleh API - سامانه مصالح ساختمانی حبیب‌خانی";
        document.Info.Version = "v1";
        document.Info.Description = "وب‌سرویس RESTful فروش، مدیریت و برآورد مقدار مصالح ساختمانی";

        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes ??= new Dictionary<string, OpenApiSecurityScheme>();

        OpenApiSecurityScheme bearerScheme = new()
        {
            Type = SecuritySchemeType.Http,
            Scheme = "bearer",
            BearerFormat = "JWT",
            In = ParameterLocation.Header,
            Description = "توکن JWT دریافت‌شده از /api/auth/login را وارد کنید (بدون پیشوند Bearer)."
        };

        document.Components.SecuritySchemes["Bearer"] = bearerScheme;

        document.SecurityRequirements.Add(new OpenApiSecurityRequirement
        {
            [new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            }] = Array.Empty<string>()
        });

        return Task.CompletedTask;
    }
}
