using Microsoft.Extensions.DependencyInjection;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Common.Swagger;

public static class AddSwaggerExcludeExtensions
{
    public static void AddSwaggerExclude(this SwaggerGenOptions options)
    {
        options.SchemaFilter<SwaggerExcludeFilter>();
        options.DocumentFilter<SwaggerExcludeFilter>();
    }
}