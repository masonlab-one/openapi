# Names and descriptions

_Step 3 of 6 in the [reading order](../README.md#reading-order)._

## Names

`x-enum-varnames` (and `x-enumNames`) hold the **C# member name**, whatever the value on the wire:

| Enum member | JSON options | Value in `enum` | Name |
| --- | --- | --- | --- |
| `Frequency.Daily` | `JsonStringEnumConverter()` | `"Daily"` | `Daily` |
| `Frequency.Daily` | `JsonStringEnumConverter(JsonNamingPolicy.CamelCase)` | `"daily"` | `Daily` |
| `[JsonStringEnumMemberName("xlsx")] Excel` | `JsonStringEnumConverter()` | `"xlsx"` | `Excel` |
| `Priority.Normal = 5` | none (numbers) | `5` | `Normal` |

A generated client then names its constants after your code, while sending the values your API expects.

## Descriptions

For each member, in this order:

1. `[Description("...")]` from `System.ComponentModel`, when it is not empty.
2. The `<summary>` of the member's XML comment. The compiler writes these to an `.xml` file beside the assembly when the
   project sets `<GenerateDocumentationFile>true</GenerateDocumentationFile>`. Tags are turned into text:
   `<see cref="T:App.Order"/>` becomes `Order`, `<c>x</c>` becomes `x`, and whitespace is collapsed.
3. An empty string.

`x-enum-descriptions` is left off when no member has a description.

The XML file is read once per assembly, at run time, so the document can only show what the deployed app has beside
it. Check the published output, not just `dotnet build`:

| How the app ships | XML descriptions |
| --- | --- |
| `dotnet run`, `dotnet build` output | Shown. |
| `dotnet publish`, including container images built from its output | Shown: publish copies each project's `.xml` file, unless `PublishDocumentationFile` is `false`. |
| A single-file app | Shown when the `.xml` file sits in the app's folder, as `dotnet publish` leaves it. |
| A Dockerfile that copies only the `.dll` files, or a step that deletes `*.xml` | Not shown. |

`[Description]` is compiled into the assembly, so it shows the same everywhere. Use it for any text a published client
must not lose.

## Where the names come from

The transformer serializes each member with the same `JsonTypeInfo` ASP.NET Core uses for the enum, so it sees the
options set with `ConfigureHttpJsonOptions`, converters on the enum type, and source-generated contexts. A converter
on a single property is not seen: that property's values may differ from the enum schema's.

Options set only with `AddControllers().AddJsonOptions(...)` are not seen either, because ASP.NET Core does not use
them for the document. See [Apps with controllers](../getting-started.md#apps-with-controllers).

---

<!-- nav -->
- [Documentation home](../README.md)
- Previous: [How a schema is completed](complete-a-schema.md)
- Next: [Client generators](client-generators.md)
