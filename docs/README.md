# MasonLab.OpenApi.Enums documentation

How the package completes the enum schemas in an ASP.NET Core OpenAPI document, and what each client generator does
with them. The project [README](https://github.com/masonlab-one/openapi#readme) has the short pitch.

## Reading order

New to the package? Read [Getting started](getting-started.md) first. Every page ends with links to the previous and
next page in this order.

| Step | Page | What it covers |
| --- | --- | --- |
| 1 | [Getting started](getting-started.md) | Install, register, and check the document. |
| 2 | [How a schema is completed](flows/complete-a-schema.md) | The steps for each enum schema, and when a step is skipped. |
| 3 | [Names and descriptions](flows/names-and-descriptions.md) | Where names and descriptions come from, and naming policies. |
| 4 | [Client generators](flows/client-generators.md) | Which extension each generator and viewer reads. |
| 5 | [API reference](reference.md) | Every public type and setting. |
| 6 | [Troubleshooting and FAQ](troubleshooting.md) | Missing names, missing descriptions, and common questions. |

## Terms

- **Enum schema:** the schema the generator writes for a C# enum, usually under `components.schemas`.
- **String enum:** an enum your API sends as text, because a `JsonStringEnumConverter` is registered.
- **Numeric enum:** an enum your API sends as its number, the System.Text.Json default.
- **Extension:** a schema property whose name starts with `x-`. Tools that know it use it; others ignore it.
