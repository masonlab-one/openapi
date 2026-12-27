# Getting started

_Step 1 of 6 in the [reading order](README.md#reading-order)._

## 1. Install

```sh
dotnet add package MasonLab.OpenApi.Enums
```

It brings `Microsoft.AspNetCore.OpenApi` with it: version 10 on .NET 10, version 11 on .NET 11.

## 2. Register it on each document

```csharp
using MasonLab.OpenApi.Enums;

builder.Services.AddOpenApi(options => options.AddEnumSchemas());

var app = builder.Build();
app.MapOpenApi();
```

With several documents, call `AddEnumSchemas()` in each `AddOpenApi("name", ...)`.

## 3. Choose the parts you want

Everything that helps every tool is on by default. Turn parts on or off with the callback:

```csharp
builder.Services.AddOpenApi(options => options.AddEnumSchemas(enums =>
{
    enums.AddNSwagNames = true;      // x-enumNames, for NSwag and Orval clients
    enums.ListInDescription = true;  // a Markdown list for Swagger UI and Redoc
}));
```

## 4. Check the document

Open `/openapi/v1.json` and look at an enum under `components.schemas`:

```json
"Frequency": {
  "type": "string",
  "description": "How often a report is sent.",
  "enum": ["Daily", "Weekly", "Monthly"],
  "x-enum-varnames": ["Daily", "Weekly", "Monthly"],
  "x-enum-descriptions": ["Once a day, at midnight.", "Every Monday", ""]
}
```

Descriptions come from `[Description("...")]` on a member, or from its `/// <summary>` when the project sets
`<GenerateDocumentationFile>true</GenerateDocumentationFile>`.

---

<!-- nav -->
- [Documentation home](README.md)
- Next: [How a schema is completed](flows/complete-a-schema.md)
