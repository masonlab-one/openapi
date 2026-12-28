<p align="center"><img src="https://raw.githubusercontent.com/masonlab-one/openapi/main/assets/logo.png" alt="MasonLab" width="96"></p>

# MasonLab.OpenApi.Enums

[![CI](https://github.com/masonlab-one/openapi/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/masonlab-one/openapi/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/vpre/MasonLab.OpenApi.Enums?label=NuGet)](https://www.nuget.org/packages/MasonLab.OpenApi.Enums)
[![NuGet downloads](https://img.shields.io/nuget/dt/MasonLab.OpenApi.Enums?label=downloads)](https://www.nuget.org/packages/MasonLab.OpenApi.Enums)
[![.NET](https://img.shields.io/badge/.NET-10.0%20%7C%2011.0-512BD4)](https://dotnet.microsoft.com/)
[![License: MIT OR Apache-2.0](https://img.shields.io/badge/license-MIT%20OR%20Apache--2.0-blue)](https://github.com/masonlab-one/openapi#licence)
[![Docs](https://img.shields.io/badge/docs-docs.masonlab.one-2563EB)](https://docs.masonlab.one/packages/openapi/)

Enum schemas that client generators and API viewers can use, for the OpenAPI document ASP.NET Core writes.

`Microsoft.AspNetCore.OpenApi` writes an enum as a bare list of values. Under OpenAPI 3.1 a string enum has no `type`,
so some client generators emit `any`. An enum sent as a number has no values at all, only `type: integer`. And no
enum carries its member names or descriptions, so Scalar, Swagger UI and generated clients show `5` where the code
says `Priority.Normal`.

One line fixes all three:

```csharp
using MasonLab.OpenApi.Enums;

builder.Services.AddOpenApi(options => options.AddEnumSchemas());
```

```json
"Priority": {
  "type": "integer",
  "enum": [0, 5, 10],
  "x-enum-varnames": ["Low", "Normal", "High"],
  "x-enum-descriptions": ["", "The default.", ""]
}
```

## Install

```sh
dotnet add package MasonLab.OpenApi.Enums
```

Targets .NET 10 and .NET 11, with the `Microsoft.AspNetCore.OpenApi` version that matches each. Trim- and AOT-safe.

The package brings `Microsoft.AspNetCore.OpenApi` with all its assets, as if you had installed it yourself. That
includes its source generator, which runs in your app's build and adds your XML comments to the document.

## What it adds

| Part | Default | Read by |
| --- | --- | --- |
| `type: string` or `integer` when the schema has none | On | Every generator |
| The values of an enum sent as a number | On | Every generator |
| `x-enum-varnames`: the C# member names | On | openapi-generator, Scalar, Kiota, oapi-codegen |
| `x-enum-descriptions`: `[Description]`, else the XML comment summary | On | openapi-generator, Scalar |
| `x-enumNames`: the same names | Off | NSwag, Orval |
| A Markdown list of values in the schema description | Off | Swagger UI, Redoc, any viewer |

Values are matched to members by serializing each member with your API's own JSON options, so a naming policy,
`JsonStringEnumMemberName` or a custom converter stays in step. A value that matches no member leaves the schema
without names rather than with wrong ones.

XML comment summaries are read at run time from the `.xml` file beside each assembly. `dotnet publish` copies it, and
a single-file app finds it in its own folder. An image or deploy step that leaves the `.xml` files out serves the
document without those descriptions. `[Description]` is compiled in and shows everywhere; see
[Names and descriptions](https://docs.masonlab.one/packages/openapi/flows/names-and-descriptions/).

## Using controllers

ASP.NET Core builds the OpenAPI document from the options set with `ConfigureHttpJsonOptions`, also for controllers. A
converter added only through `AddControllers().AddJsonOptions(...)` changes the responses but not the document, so set
it in both places. See
[Apps with controllers](https://docs.masonlab.one/packages/openapi/getting-started/#apps-with-controllers).

## Documentation

The full guide is on [docs.masonlab.one](https://docs.masonlab.one/packages/openapi/). Start with
[Getting started](https://github.com/masonlab-one/openapi/blob/main/docs/getting-started.md).

## Licence

Licensed under either of [MIT](https://github.com/masonlab-one/openapi/blob/main/LICENSE-MIT) or
[Apache-2.0](https://github.com/masonlab-one/openapi/blob/main/LICENSE-APACHE), at your option.

## Contributing

See [CONTRIBUTING.md](https://github.com/masonlab-one/openapi/blob/main/CONTRIBUTING.md). Security
issues: [SECURITY.md](https://github.com/masonlab-one/openapi/blob/main/SECURITY.md).
