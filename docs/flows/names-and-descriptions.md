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

The XML file is read once per assembly. An app published as a single file has no file path for its assemblies, so
only `[Description]` works there.

## Where the names come from

The transformer serializes each member with the same `JsonTypeInfo` ASP.NET Core uses for the enum, so it sees the
options set with `ConfigureHttpJsonOptions`, converters on the enum type, and source-generated contexts. A converter
on a single property is not seen: that property's values may differ from the enum schema's.

---

<!-- nav -->
- [Documentation home](../README.md)
- Previous: [How a schema is completed](complete-a-schema.md)
- Next: [Client generators](client-generators.md)
