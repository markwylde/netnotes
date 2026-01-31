using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace NetNotes.Api.Swagger;

public sealed class SwaggerTagDescriptionsDocumentFilter : IDocumentFilter
{
    public void Apply(OpenApiDocument swaggerDoc, DocumentFilterContext context)
    {
        swaggerDoc.Tags = new List<OpenApiTag>
        {
            new() { Name = "Authentication", Description = "Register and authenticate users." },
            new() { Name = "Notes", Description = "Create, update, list, and delete notes." },
            new() { Name = "Folders", Description = "Organize notes into hierarchical folders." },
            new() { Name = "Tags", Description = "Label notes with reusable tags." }
        };
    }
}
