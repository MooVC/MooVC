# Changelog
We recorded all notable changes to [MooVC](https://github.com/MooVC/MooVC) in this file.

We used the [Keep a Changelog](https://keepachangelog.com/en/1.0.0/) format
and followed [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

# [Unreleased]

# [11.1.1] - 2026-12-30

This patch supersedes the incorrectly numbered 11.0.4 packages and retains the dependency updates from 11.1.0.

## Fixed

- Constructor parameters in `MooVC.Syntax.CSharp` now follow the enclosing type's qualification settings. Full and global names are preserved for parameter types and nested generic arguments.

# [11.1.0] - 2026-12-29

## Changed

- Updated [Fluentify](https://github.com/MooVC/Fluentify) to `4.1.0`, [Monify](https://github.com/MooVC/Monify) to `2.0.0`, and [Valuify](https://github.com/MooVC/Valuify) to `2.0.0`.
- Updated the [Graphify](https://github.com/MooVC/Graphify) dependency in `MooVC.Modelling` to `2.0.0`.

# [11.0.3] - 2026-12-28

## Added

- Choose `this(...)`, `base(...)` or no initializer for a constructor, including calls with no arguments. Existing constructors keep their automatic initializer selection.
- Apply conditional compilation to individual attributes and scope warning suppression to a constructor in `MooVC.Syntax.CSharp`.

# [11.0.2] - 2026-12-28

## Fixed

- Preserved the `Attribute` suffix in C# type references, including generic type arguments. Only attribute usages can use the short form.

# [11.0.1] - 2026-12-28

## Fixed

- Fixed C# generic constraints so each type parameter has its own `where` clause and multiple constraints on that parameter stay comma-separated.

# [11.0.0] - 2026-12-26

## Added

- Added C# 15 union declarations to [MooVC.Syntax.CSharp](https://github.com/MooVC/MooVC/tree/master/src/MooVC.Syntax.CSharp), including generic cases, interfaces, and custom members.
- Added tested README examples for C# generation, project files, and Roslyn incremental source generators.
- Added localized guard messages.
- Added validation for required arguments, stream capabilities, and timeout ranges at public entry points.

## Changed

- Replaced [Ardalis.GuardClauses](https://github.com/ardalis/GuardClauses) with [Light.GuardClauses](https://github.com/feO2x/Light.GuardClauses) version `15.1.0` on all supported targets, including .NET Standard 2.0.
- Replaced `Guard.Against.Conversion<TFrom, TTo>(value)` with `value.MustNotBeNullForConversionTo(typeof(TTo))` in `MooVC.Syntax.Validation` **Breaking Change**.
- Updated syntax validators to reject a missing validation context before enumeration.

## Fixed

- Checked for cancellation before synchronous serialization and compression, between cloning steps, and before creating each file or ZIP entry.
- Corrected how syntax errors identified operands and containing types.
- Honored pre-canceled tokens even when returning a cached resource and prevented canceled initialization requests from releasing another caller's lock.
- Rejected page offsets that would cause integer overflow and safely handled extraction counts larger than the collection size.
- Reported the offending parameter for invalid compression levels.
- Preserved generic arguments and nullable value types when converting CLR types to C# symbols.
- Allowed static properties and events in C# syntax validation.

# [10.1.2] - 2026-12-10

## Changed

- Updated [Fluentify](https://github.com/MooVC/fluentify) to `3.1.2`, [Valuify](https://github.com/MooVC/valuify) to `1.11.2`, [Monify](https://github.com/MooVC/monify) to `1.9.1`, and [Graphify](https://github.com/MooVC/graphify) to `1.3.2`.
- Updated [System.Collections.Immutable](https://github.com/dotnet/runtime) to `10.0.16` for `netstandard2.0` and `net10.0`, and retained `11.0.0` for `net11.0`.

# [10.1.1] - 2026-11-24

## Fixed

- Fixed the package reference to [Graphify](https://github.com/MooVC/graphify) in [MooVC.Modelling](https://github.com/MooVC/MooVC/tree/master/src/MooVC.Modelling) so that consumers received it as a transitive dependency.

# [10.1.0] - 2026-11-14

## Added

- Added support for covariant and contravariant type parameters with generic constraints to C# interface builders.
- Updated C# builders for binary, unary, and conversion operators to accept explicit operand and result types and custom parameter names.
- Added support for explicit interface implementations to C# method, property, and indexer builders. Enabled multiple parameters for indexers, plus setter-only declarations and accessor-specific accessibility for properties and indexers.

## Fixed

- Updated [Valuify](https://github.com/MooVC/valuify) to 1.9.1 so generated indexer hashes used each parameter's value hash.
- Fixed C# struct declarations to include their implemented interfaces.

# [10.0.3] - 2026-11-13

## Fixed

- Fixed [MooVC.Syntax.CSharp](https://github.com/MooVC/MooVC/tree/master/src/MooVC.Syntax.CSharp) to preserve explicit accessibility on auto-implemented `set` and `init` accessors.

# [10.0.2] - 2026-11-12

## Fixed

- Updated `MooVC.Syntax.Snippet.From` to recognize CRLF, LF, and CR line endings on every platform and preserve blank lines.

# [10.0.1] - 2026-11-11

## Fixed

- Restored compatibility with the .NET 10 compiler host for analyzers and source generators that depended on [MooVC](https://github.com/MooVC/MooVC). The `netstandard2.0` and `net10.0` builds used version `10.0.15` of [Microsoft.Bcl.AsyncInterfaces](https://github.com/dotnet/runtime), the [Microsoft.Extensions](https://github.com/dotnet/runtime) packages updated in 10.0.0, and [System.Collections.Immutable](https://github.com/dotnet/runtime). The `net11.0` build used `11.0.0` for these dependencies.

# [10.0.0] - 2026-11-11

## Added

- Added support for .NET 11.

## Changed

- Updated [Apex.Serialization](https://github.com/dbolin/Apex.Serialization) to `8.0.0` for .NET 10.0.
- Updated [Apex.Serialization](https://github.com/dbolin/Apex.Serialization) to `9.0.0` for .NET 11.0.
- Updated [Microsoft.Bcl.AsyncInterfaces](https://github.com/dotnet/runtime) from `10.0.14` to `11.0.0`.
- Updated [Microsoft.Extensions.Configuration](https://github.com/dotnet/runtime) from `10.0.14` to `11.0.0`.
- Updated [Microsoft.Extensions.Configuration.Binder](https://github.com/dotnet/runtime) from `10.0.14` to `11.0.0`.
- Updated [Microsoft.Extensions.DependencyInjection](https://github.com/dotnet/runtime) from `10.0.14` to `11.0.0`.
- Updated [Microsoft.Extensions.DependencyInjection.Abstractions](https://github.com/dotnet/runtime) from `10.0.14` to `11.0.0`.
- Updated [Microsoft.Extensions.Hosting.Abstractions](https://github.com/dotnet/runtime) from `10.0.14` to `11.0.0`.
- Updated [Microsoft.Extensions.Logging.Abstractions](https://github.com/dotnet/runtime) from `10.0.14` to `11.0.0`.
- Updated [Microsoft.Extensions.Options.ConfigurationExtensions](https://github.com/dotnet/runtime) from `10.0.14` to `11.0.0`.
- Updated [System.Collections.Immutable](https://github.com/dotnet/runtime) from `10.0.14` to `11.0.0`.

## Removed

- Removed support for .NET 8 and .NET 9.

# [9.6.0] - 2026-11-04

## Added

- Added standardized Instance and Collection factory support to facilitate the instantiation of infrastructural components without requiring direct knowledge of their concrete types.

## Fixed

- Updated [Graphify](https://github.com/MooVC/graphify) from `1.1.2` to `1.1.3`.
- Updated [Microsoft.Bcl.AsyncInterfaces](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.
- Updated [Microsoft.Extensions.Configuration](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.
- Updated [Microsoft.Extensions.DependencyInjection](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.
- Updated [Microsoft.Extensions.DependencyInjection.Abstractions](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.
- Updated [Microsoft.Extensions.Hosting.Abstractions](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.
- Updated [Microsoft.Extensions.Logging.Abstractions](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.
- Updated [Microsoft.Extensions.Options.ConfigurationExtensions](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.
- Updated [Monify](https://github.com/MooVC/monify) from `1.6.2` to `1.6.3`.
- Updated [System.Collections.Immutable](https://github.com/dotnet/dotnet) from `10.0.13` to `10.0.14`.

# [9.5.2] - 2026-10-14

## Fixed

- Updated [Graphify](https://github.com/MooVC/graphify) from `1.1.1` to `1.1.2`.
- Updated [System.Collections.Immutable](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.
- Updated [Microsoft.Bcl.AsyncInterfaces](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.
- Updated [Microsoft.Extensions.Configuration](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.
- Updated [Microsoft.Extensions.DependencyInjection](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.
- Updated [Microsoft.Extensions.DependencyInjection.Abstractions](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.
- Updated [Microsoft.Extensions.Hosting.Abstractions](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.
- Updated [Microsoft.Extensions.Logging.Abstractions](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.
- Updated [Microsoft.Extensions.Options.ConfigurationExtensions](https://github.com/dotnet/dotnet) from `10.0.12` to `10.0.13`.

# [9.5.1] - 2026-10-14

## Fixed

- Updated [MessagePack](https://github.com/MessagePack-CSharp/MessagePack-CSharp) from `3.1.11` to `3.1.12`.

# [9.5.0] - 2026-10-05

## Changed

- Updated [Graphify](https://github.com/MooVC/graphify) from `1.0.3` to `1.1.0`.

## Fixed

- Updated [MessagePack](https://github.com/MessagePack-CSharp/MessagePack-CSharp) from `3.1.10` to `3.1.11`.

# [9.4.1] - 2026-09-27

## Fixed

- Updated [MessagePack](https://github.com/MessagePack-CSharp/MessagePack-CSharp) from `3.1.9` to `3.1.10`.

# [9.4.0] - 2026-09-22

## Added

- Added support for C# 14 extension blocks with instance and static methods, generic constraints, receiver formatting, and namespace imports.
- Added direct implicit conversions from top-level C# options to nested member, parameter, naming, attribute, and qualification settings, preserving existing inheritance and overrides.

# [9.3.4] - 2026-09-22

## Fixed

- Fixed C# snippet chaining to preserve commas within generic type arguments when splitting parameter and argument lists across lines.

# [9.3.3] - 2026-09-18

## Fixed

- Updated [MessagePack](https://github.com/MessagePack-CSharp/MessagePack-CSharp) from `3.1.8` to `3.1.9`.

# [9.3.2] - 2026-09-09

## Fixed

- Updated [Graphify](https://github.com/MooVC/graphify) from `1.0.2` to `1.0.3`.
- Updated [Microsoft.Bcl.AsyncInterfaces](https://github.com/dotnet/runtime) from `10.0.11` to `10.0.12`.
- Updated [Microsoft.Extensions.Configuration](https://github.com/dotnet/runtime) from `10.0.11` to `10.0.12`.
- Updated [Microsoft.Extensions.DependencyInjection](https://github.com/dotnet/runtime) from `10.0.11` to `10.0.12`.
- Updated [Microsoft.Extensions.DependencyInjection.Abstractions](https://github.com/dotnet/runtime) from `10.0.11` to `10.0.12`.
- Updated [Microsoft.Extensions.Hosting.Abstractions](https://github.com/dotnet/runtime) from `10.0.11` to `10.0.12`.
- Updated [Microsoft.Extensions.Logging.Abstractions](https://github.com/dotnet/runtime) from `10.0.11` to `10.0.12`.
- Updated [Microsoft.Extensions.Options.ConfigurationExtensions](https://github.com/dotnet/runtime) from `10.0.11` to `10.0.12`.
- Updated [System.Collections.Immutable](https://github.com/dotnet/runtime) from `10.0.11` to `10.0.12`.

# [9.3.1] - 2026-09-04

## Fixed

- Updated [Graphify](https://github.com/MooVC/graphify) from a pre-release to stable version `1.0.1`.

# [9.3.0] - 2026-09-04

## Added

- Added a C# syntax generator based on the [Fluent Builder](https://github.com/MooVC/Fluentify) pattern.
- Added a `ForkOn` extension method to branch within a LINQ call chain based on a predicate.

## Changed

- Improved NuGet package metadata for [MooVC.Modelling](https://github.com/MooVC/MooVC/tree/master/src/MooVC.Modelling) to enhance visibility on nuget.org.
- Normalized `ZipWriter` archive entry paths to forward slashes for cross-platform consistency.

# [9.2.0] - 2025-11-14

## Added

- Added .NET 10.0 as a target for the libraries and their test projects.

## Fixed

- Fixed `ObjectExtensions.ToTypedArray` to return arrays unchanged and avoid unintended nested arrays.

# [9.1.0] - 2025-06-29

## Changed

- Updated [Apex.Serialization](https://github.com/dbolin/Apex.Serialization) to version `6.0.0` for .NET 9 only.
- Updated [MessagePack](https://github.com/MessagePack-CSharp/MessagePack-CSharp) to version `3.1.4`.
- Updated [Microsoft.Extensions.Hosting.Abstractions](https://github.com/dotnet/runtime) to version `9.0.6`.
- Updated [Microsoft.Extensions.Logging.Abstractions](https://github.com/dotnet/runtime) to version `9.0.6`.
- Introduced a fluent assertion library for tests.

# [9.0.0] - 2025-03-19

Replaced features in [MooVC](https://github.com/MooVC/MooVC) that had addressed limitations of the .NET Framework with standard alternatives and accepted practices.

## Added

- Replaced the Ensure guard class with [Ardalis.GuardClauses](https://github.com/ardalis/GuardClauses).
- Added `Hosting.ThreadSafeHostedService` to provide functionality similar to that previously available in the Processing namespace for types implementing Microsoft.Extensions.Hosting.IHostedService.
- Added the `Linq.IEnumerableExtensions.IsNullOrEmpty` extension to check for null or empty sequences.
- Added the `Linq.IEnumeratorExtensions.ToArray` extension to collect the values from an enumerator in an array.
- Added support for .NET Standard 2.0.
- Added [System.Text.Json](https://github.com/dotnet/runtime) serialization through `Serialization.Json.Serializer`.

## Changed

- Moved all methods from `Collections.Generic.EnumerableExtensions` to `Linq.IEnumerableExtensions` (**Breaking Change**).
- Updated `ArrayExtensions.Append` to accept a params array of elements to add to the source array.
- Updated `ArrayExtensions.Prepend` to accept a params array of elements to add to the source array.
- Replaced `ArrayExtensions.Snapshot` with `ArrayExtensions.ToCopyOrEmpty` (**Breaking Change**).
- Made `CancellationToken` a required parameter on all asynchronous methods (**Breaking Change**).
- Changed `Collections.Concurrent.ProducerConsumerCollectionExtensions.Extract` to return `IReadOnlyList<T>` instead of `IEnumerable<T>`.
- Replaced `Collections.Generic.DictionaryExtensions.Snapshot` with `Collections.Generic.IDictionaryExtensions.ToNewOrCopy` (**Breaking Change**).
- Changed `Collections.Generic.EnumerableExtensions.Aggregate` to return `IReadOnlyList<T>` instead of `IEnumerable<T>`.
- Replaced `Collections.Generic.EnumerableExtensions.Snapshot` with `Linq.IEnumerableExtensions.ToArrayOrEmpty` (**Breaking Change**).
- Replaced `Collections.Generic.ObjectExtensions.AsArray` with `ObjectExtensions.ToTypedArray` (**Breaking Change**).
- Replaced `Collections.Generic.ObjectExtensions.AsEnumerable` with `Linq.ObjectExtensions.AsEnumerable` (**Breaking Change**).
- Changed `Linq.EnumerableExtensions.IsEmpty` to reject null arguments (**Breaking Change**).
- Replaced `Linq.EnumerableExtensions.SafeAny` with `Linq.EnumerableExtensions.HasAny` (**Breaking Change**).
- Replaced `Linq.Paging` with `Paging.Directive` (**Breaking Change**).
- Replaced `Linq.PagedResult<T>` with `Paging.Page<T>` (**Breaking Change**).
- Replaced `Serialization.DefaultCloner` with `Cloner` (**Breaking Change**).
- Changed the default `CompressionLevel` on each `Compression` implementation from `SmallestSize` to `Optimal` (**Breaking Change**).
- Changed `Threading.ICoordinatable<T>` to take no generic type argument (**Breaking Change**).

## Removed

- Removed the `ArrayExtensions.Extend` extension in favor of `ArrayExtensions.Append` (**Breaking Change**).
- Removed the `Async` keyword from all methods (**Breaking Change**).
- Removed `Async` event handling (**Breaking Change**).
- Removed the `Collections.Generic.EnumerableExtensions.Process` extension (**Breaking Change**).
- Removed the `Collections.Generic.EnumerableExtensions.ProcessAll` extension (**Breaking Change**).
- Removed the `Diagnostics` namespace (**Breaking Change**).
- Removed the Ensure class (**Breaking Change**).
- Removed legacy serialization (Binary Formatter, `SerializableAttribute` and `ISerializable`) (**Breaking Change**).
- Removed the `Linq.Paging.Apply` method (**Breaking Change**).
- Removed the `MulticastDelegateExtensions` class (**Breaking Change**).
- Removed the `Persistence` namespace (**Breaking Change**).
- Removed the `Processing` namespace (**Breaking Change**).