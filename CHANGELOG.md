# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). From 1.0.0 on, a breaking change to the public API (tracked
in `PublicAPI.*.txt`) needs a new major version.

## [Unreleased]

### Documentation

- The README says where XML descriptions are read from, and that a deploy step that drops the `.xml` files loses them.
- The sample enum starts at 0, the same as the Lookups samples.

## [0.2.0] - 2026-12-28

### Added

- `EnumSchemaOptions.TypeNullableEnums` (default `true`): turn it off to leave an enum schema that lists `null`
  untyped, so a generated client keeps the enum itself non-nullable.

### Changed

- The DLL no longer carries the unused XML-comment code that the OpenAPI source generator wrote into it.
- In a single-file app, XML descriptions are read from `{assembly}.xml` in the app's folder.

### Documentation

- How to use the package in an app with controllers: the OpenAPI document reads `ConfigureHttpJsonOptions`, not
  `AddJsonOptions`, so string enum converters belong in both.
- What turning the transformer on changes in a generated client, nullable enums included.
- Which ways of shipping an app keep the XML descriptions, and why `[Description]` is the safe choice.

## [0.1.0] - 2026-12-27

### Added

- First release of `MasonLab.OpenApi.Enums`, targeting .NET 10 and 11: `options.AddEnumSchemas()` and
  `EnumSchemaTransformer` complete every enum schema `Microsoft.AspNetCore.OpenApi` writes with the missing `type`,
  the values of numeric enums, `x-enum-varnames`, `x-enum-descriptions` (from `[Description]` or XML comments) and,
  on request, `x-enumNames` and a Markdown list in the description.
