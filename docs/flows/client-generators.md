# Client generators

_Step 4 of 6 in the [reading order](../README.md#reading-order)._

Each tool reads a different extension. Turn on the ones your clients need.

| Tool | Names from | Descriptions from | Setting |
| --- | --- | --- | --- |
| openapi-generator (TypeScript, Java, Dart, ...) | `x-enum-varnames` | `x-enum-descriptions` | defaults |
| Scalar | `x-enum-varnames` | `x-enum-descriptions` | defaults |
| Kiota | `x-enum-varnames` | none | defaults |
| oapi-codegen (Go) | `x-enum-varnames` | none | defaults |
| NSwag | `x-enumNames` | none | `AddNSwagNames = true` |
| Orval | `x-enumNames` | none | `AddNSwagNames = true` |
| Swagger UI, Redoc | none | the schema `description` | `ListInDescription = true` |

```mermaid
flowchart LR
    T[EnumSchemaTransformer] --> V[x-enum-varnames]
    T --> D[x-enum-descriptions]
    T -. AddNSwagNames .-> N[x-enumNames]
    T -. ListInDescription .-> L[description list]
    V --> OG[openapi-generator]
    V --> SC[Scalar]
    V --> KI[Kiota]
    D --> OG
    D --> SC
    N --> NS[NSwag]
    N --> OR[Orval]
    L --> SU[Swagger UI and Redoc]
```

Tools that do not know an extension ignore it, so turning on more than you need does no harm beyond a larger document.

## What changes in a generated client

Turning the transformer on changes what client generators emit, so regenerate and review your clients once:

- **Member names.** With `x-enum-varnames` (or `x-enumNames`), generators name constants after the C# members
  (`Frequency.Daily`) instead of inventing names from the values.
- **The enum's type.** An enum schema that had no `type` gets `string` or `integer`. Generators that typed it `any` or
  `unknown` now emit a proper union or enum.
- **Nullable enums.** The generator sometimes puts `null` into the shared enum schema, such as when a property is a
  list of the nullable enum (`List<Frequency?>`). The schema then gets `type: [string, null]` and the name `Null` for
  that value, and a generator such as Orval types the enum itself as nullable everywhere
  (`'Daily' | 'Weekly' | 'Monthly' | null`). To keep such schemas untyped, as the generator wrote them, turn the typing
  off:

```csharp
builder.Services.AddOpenApi(options => options.AddEnumSchemas(enums => enums.TypeNullableEnums = false));
```

## The description list

The description list looks like this, after the enum's own summary:

```text
How often a report is sent.

- `Daily` Daily: Once a day, at midnight.
- `Weekly` Weekly: Every Monday
- `Monthly` Monthly
```

---

<!-- nav -->
- [Documentation home](../README.md)
- Previous: [Names and descriptions](names-and-descriptions.md)
- Next: [API reference](../reference.md)
