# Changelog

All notable changes to this project are recorded here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow
[Semantic Versioning](https://semver.org/spec/v2.0.0.html). From 1.0.0 on, a breaking change to the public API (tracked
in `PublicAPI.*.txt`) needs a new major version.

## [Unreleased]

## [0.1.0] - 2026-12-27

### Added

- First release of `MasonLab.OpenApi.Enums`, targeting .NET 10 and 11: `options.AddEnumSchemas()` and
  `EnumSchemaTransformer` complete every enum schema `Microsoft.AspNetCore.OpenApi` writes with the missing `type`,
  the values of numeric enums, `x-enum-varnames`, `x-enum-descriptions` (from `[Description]` or XML comments) and,
  on request, `x-enumNames` and a Markdown list in the description.
