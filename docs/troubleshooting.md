# Troubleshooting and FAQ

_Step 6 of 6 in the [reading order](README.md#reading-order)._

## An enum has values but no `x-enum-varnames`

A value in `enum` matched no member. This happens when something other than the enum's own JSON options writes the
values: a converter on one property, or a schema transformer that rewrote `enum` before this one ran. Register
`AddEnumSchemas()` after transformers that change enum values, or remove the property-level converter.

## Descriptions are empty

- Add `[Description("...")]` to the members, or
- set `<GenerateDocumentationFile>true</GenerateDocumentationFile>` in the project that declares the enum, and write a
  `/// <summary>` on each member. The `.xml` file must be published beside the assembly (the default for
  `dotnet publish`), or in a single-file app's folder.
- Check that your Dockerfile or deploy step keeps the `.xml` files. If it can't, use `[Description]`, which is compiled
  into the assembly.

## An enum sent as a number still has no values

`ListIntegerValues` lists values only when the schema says `type: integer` and every member serializes to a number.
Check that no string converter is registered for that enum.

## The document says `integer`, but my controllers send names

The string enum converter is set only through `AddJsonOptions`, which the OpenAPI document does not read. Add it with
`ConfigureHttpJsonOptions` as well. See [Apps with controllers](getting-started.md#apps-with-controllers).

## Does it change how my API serializes enums?

No. It only edits the OpenAPI document. Values in the document are produced by the options set with
`ConfigureHttpJsonOptions`.

## Does it work with Swashbuckle?

No. It is a transformer for `Microsoft.AspNetCore.OpenApi`, the generator built into ASP.NET Core 9 and later.

## Is it safe for Native AOT?

Yes. Names and values come from `Enum` APIs and your `JsonTypeInfo`. Descriptions read the enum's fields; if trimming
removed a field, that member just has no description.

---

<!-- nav -->
- [Documentation home](README.md)
- Previous: [API reference](reference.md)
