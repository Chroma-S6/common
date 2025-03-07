namespace Common.Swagger;

[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Class | AttributeTargets.Enum | AttributeTargets.Field |
                AttributeTargets.Property)]
public class SwaggerExcludeAttribute : Attribute
{
}