# API reference

_Step 5 of 6 in the [reading order](README.md#reading-order)._

Namespace `MasonLab.OpenApi.Enums`.

## EnumSchemaOpenApiOptionsExtensions

| Member | What it does |
| --- | --- |
| `AddEnumSchemas(this OpenApiOptions options, Action<EnumSchemaOptions>? configure = null)` | Adds an `EnumSchemaTransformer` with the configured options to this document. Returns `options`. |

## EnumSchemaOptions

| Property | Default | What it does |
| --- | --- | --- |
| `AddMissingType` | `true` | Sets `type` (`string`, `integer`, with `null` when listed) on an enum schema that has none. |
| `TypeNullableEnums` | `true` | With `AddMissingType`, also types a schema whose values include `null`. Turn off to leave those untyped. |
| `ListIntegerValues` | `true` | Lists the distinct values of an enum sent as a number. |
| `AddVarNames` | `true` | Adds `x-enum-varnames`. |
| `AddDescriptions` | `true` | Adds `x-enum-descriptions` when at least one member has a description. |
| `AddNSwagNames` | `false` | Adds `x-enumNames`. |
| `ListInDescription` | `false` | Appends a Markdown list of values, names and descriptions to the schema description. |

## EnumSchemaTransformer

`public sealed class EnumSchemaTransformer : IOpenApiSchemaTransformer`

| Member | What it does |
| --- | --- |
| `EnumSchemaTransformer(EnumSchemaOptions? options = null)` | Creates the transformer; null means the defaults. Register it yourself with `options.AddSchemaTransformer(...)` when you need it in a specific order. |
| `TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)` | Completes the schema when its type is an enum or a nullable enum; leaves every other schema alone. |
| `VarNamesExtension` | `"x-enum-varnames"` |
| `DescriptionsExtension` | `"x-enum-descriptions"` |
| `NSwagNamesExtension` | `"x-enumNames"` |

---

<!-- nav -->
- [Documentation home](README.md)
- Previous: [Client generators](flows/client-generators.md)
- Next: [Troubleshooting and FAQ](troubleshooting.md)
