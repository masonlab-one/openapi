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
