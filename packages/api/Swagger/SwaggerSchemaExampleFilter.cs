using Microsoft.OpenApi.Any;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using NetNotes.Api.Dtos;

namespace NetNotes.Api.Swagger;

public sealed class SwaggerSchemaExampleFilter : ISchemaFilter
{
    private static readonly OpenApiObject TagSummaryExample = new()
    {
        ["id"] = new OpenApiString("e3b0a1f4-7b5a-4a2a-9b18-7a63a1e1b9d5"),
        ["name"] = new OpenApiString("productivity")
    };

    private static readonly OpenApiObject UserExample = new()
    {
        ["id"] = new OpenApiString("8a9c0b2b-2b8f-4e0a-9a9c-5b6a1dd7f203"),
        ["email"] = new OpenApiString("sam@example.com"),
        ["createdAt"] = new OpenApiDateTime(new DateTimeOffset(2026, 1, 31, 8, 15, 30, TimeSpan.Zero))
    };

    public void Apply(OpenApiSchema schema, SchemaFilterContext context)
    {
        if (context.Type == typeof(RegisterRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["email"] = new OpenApiString("sam@example.com"),
                ["password"] = new OpenApiString("StrongPass123!")
            };
            return;
        }

        if (context.Type == typeof(LoginRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["email"] = new OpenApiString("sam@example.com"),
                ["password"] = new OpenApiString("StrongPass123!")
            };
            return;
        }

        if (context.Type == typeof(UserResponse))
        {
            schema.Example = UserExample;
            return;
        }

        if (context.Type == typeof(AuthResponse))
        {
            schema.Example = new OpenApiObject
            {
                ["token"] = new OpenApiString("eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."),
                ["user"] = UserExample
            };
            return;
        }

        if (context.Type == typeof(ApiErrorResponse))
        {
            schema.Example = new OpenApiObject
            {
                ["message"] = new OpenApiString("Tag already exists.")
            };
            return;
        }

        if (context.Type == typeof(TagSummary))
        {
            schema.Example = TagSummaryExample;
            return;
        }

        if (context.Type == typeof(NoteResponse))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("a8d10df9-2b7a-4a1b-9bb7-6a1c0e6b1df2"),
                ["folderId"] = new OpenApiString("1f6c4e8d-8c6b-4d1b-83d8-1c9a0d5c0f8b"),
                ["title"] = new OpenApiString("Weekly review"),
                ["content"] = new OpenApiString("## Goals\n- Finish sprint recap\n- Plan next week"),
                ["contentHtml"] = new OpenApiString("<h2>Goals</h2>\n<ul><li>Finish sprint recap</li><li>Plan next week</li></ul>"),
                ["createdAt"] = new OpenApiDateTime(new DateTimeOffset(2026, 1, 30, 16, 40, 0, TimeSpan.Zero)),
                ["updatedAt"] = new OpenApiDateTime(new DateTimeOffset(2026, 1, 31, 9, 5, 0, TimeSpan.Zero)),
                ["tags"] = new OpenApiArray { TagSummaryExample }
            };
            return;
        }

        if (context.Type == typeof(CreateNoteRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["title"] = new OpenApiString("Weekly review"),
                ["content"] = new OpenApiString("## Goals\n- Finish sprint recap\n- Plan next week"),
                ["folderId"] = new OpenApiString("1f6c4e8d-8c6b-4d1b-83d8-1c9a0d5c0f8b"),
                ["tagIds"] = new OpenApiArray
                {
                    new OpenApiString("e3b0a1f4-7b5a-4a2a-9b18-7a63a1e1b9d5"),
                    new OpenApiString("7b8a65c2-1b61-4e8b-8a4c-72590b7a3b92")
                }
            };
            return;
        }

        if (context.Type == typeof(UpdateNoteRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["title"] = new OpenApiString("Weekly review"),
                ["content"] = new OpenApiString("## Highlights\n- Shipped folder view"),
                ["folderId"] = new OpenApiString("1f6c4e8d-8c6b-4d1b-83d8-1c9a0d5c0f8b"),
                ["tagIds"] = new OpenApiArray
                {
                    new OpenApiString("e3b0a1f4-7b5a-4a2a-9b18-7a63a1e1b9d5")
                }
            };
            return;
        }

        if (context.Type == typeof(FolderResponse))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("1f6c4e8d-8c6b-4d1b-83d8-1c9a0d5c0f8b"),
                ["parentFolderId"] = new OpenApiString("f4b8af1f-3f64-40a0-8b15-0a6f7a18f4b1"),
                ["name"] = new OpenApiString("Projects"),
                ["createdAt"] = new OpenApiDateTime(new DateTimeOffset(2026, 1, 15, 14, 0, 0, TimeSpan.Zero)),
                ["updatedAt"] = new OpenApiDateTime(new DateTimeOffset(2026, 1, 20, 9, 30, 0, TimeSpan.Zero))
            };
            return;
        }

        if (context.Type == typeof(CreateFolderRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["name"] = new OpenApiString("Projects"),
                ["parentFolderId"] = new OpenApiString("f4b8af1f-3f64-40a0-8b15-0a6f7a18f4b1")
            };
            return;
        }

        if (context.Type == typeof(UpdateFolderRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["name"] = new OpenApiString("Personal"),
                ["parentFolderId"] = new OpenApiString("f4b8af1f-3f64-40a0-8b15-0a6f7a18f4b1")
            };
            return;
        }

        if (context.Type == typeof(TagResponse))
        {
            schema.Example = new OpenApiObject
            {
                ["id"] = new OpenApiString("e3b0a1f4-7b5a-4a2a-9b18-7a63a1e1b9d5"),
                ["name"] = new OpenApiString("productivity"),
                ["createdAt"] = new OpenApiDateTime(new DateTimeOffset(2026, 1, 5, 10, 0, 0, TimeSpan.Zero)),
                ["updatedAt"] = new OpenApiDateTime(new DateTimeOffset(2026, 1, 22, 11, 45, 0, TimeSpan.Zero))
            };
            return;
        }

        if (context.Type == typeof(CreateTagRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["name"] = new OpenApiString("productivity")
            };
            return;
        }

        if (context.Type == typeof(UpdateTagRequest))
        {
            schema.Example = new OpenApiObject
            {
                ["name"] = new OpenApiString("work")
            };
        }
    }
}
