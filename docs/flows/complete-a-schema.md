# How a schema is completed

_Step 2 of 6 in the [reading order](../README.md#reading-order)._

`AddEnumSchemas()` adds one schema transformer to the document. ASP.NET Core calls it for every schema it writes; the
transformer only acts on schemas for an enum, or a nullable enum.

```mermaid
flowchart TD
    A[Schema for a C# type] --> B{Enum or nullable enum?}
    B -- No --> Z[Left as it is]
    B -- Yes --> C[Serialize each member with the API's JSON options]
    C --> D{Schema lists values?}
    D -- No --> E{type integer and ListIntegerValues?}
    E -- No --> Z
    E -- Yes --> F[List each distinct number]
    D -- Yes --> G
    F --> G{type missing and AddMissingType?}
    G -- Yes --> H[Set string, integer, or with null]
    G -- No --> I
    H --> I{Every value matches a member?}
    I -- No --> Y[Keep values, add no names]
    I -- Yes --> J[Add x-enum-varnames, x-enum-descriptions, x-enumNames, description list as configured]
```

## Steps

1. **Read the members.** Every declared member is serialized with the `JsonTypeInfo` the generator uses for the enum.
   The result is exactly what your API sends: `"Daily"`, `"daily"`, `"csv"` or `5`.
2. **List numeric values.** An enum sent as a number gets `type: integer` and no `enum` from ASP.NET Core. The
   transformer lists each distinct number once, in declaration order. Aliases (`Urgent = High`) share the first name.
3. **State the type.** A schema whose values are all strings gets `type: string`; all numbers, `integer`. A `null`
   value adds `null` to the type.
4. **Match values to members.** Each value in `enum` is matched to the member that serializes to it. If any value
   matches no member, for example because a custom converter writes something else, the transformer stops here.
5. **Add the extensions.** The names and descriptions are written in the same order as `enum`, so index _n_ of each
   list belongs to value _n_.

A `null` in `enum` is named `Null` with an empty description, so every list keeps the length of `enum`.

---

<!-- nav -->
- [Documentation home](../README.md)
- Previous: [Getting started](../getting-started.md)
- Next: [Names and descriptions](names-and-descriptions.md)
