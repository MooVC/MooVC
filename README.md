# MooVC [![NuGet](https://img.shields.io/nuget/v/MooVC?logo=nuget)](https://www.nuget.org/packages/MooVC/) [![GitHub](https://img.shields.io/github/license/MooVC/MooVC)](https://github.com/MooVC/MooVC/blob/master/LICENSE)

MooVC is a collection of .NET libraries for [generating C# source and project files](#syntax-generation), serializing and compressing data, and working with collections and asynchronous services.

## Table of Contents

- [Getting Started](#getting-started)
- [Capabilities](#capabilities)
  - [Syntax Generation](#syntax-generation)
    - [Roslyn source generator example](#use-moovc-in-a-roslyn-source-generator)
  - [Compression](#compression)
  - [Serialization and Cloning](#serialization-and-cloning)
  - [Paging](#paging)
  - [Threading](#threading)
  - [Hosting](#hosting)
  - [LINQ and Collection Extensions](#linq-and-collection-extensions)
  - [Dynamic and I/O Helpers](#dynamic-and-io-helpers)
- [Why Use MooVC?](#why-use-moovc)
- [Origins](#origins)

## Getting Started

Choose the package for your project.

| Package | Install | Use it for |
| --- | --- | --- |
| [MooVC](https://www.nuget.org/packages/MooVC/) | `dotnet add package MooVC` | Core utilities, including compression, serialization, and paging |
| [MooVC.Syntax.CSharp](https://www.nuget.org/packages/MooVC.Syntax.CSharp/) | `dotnet add package MooVC.Syntax.CSharp` | C# declarations and complete source files |
| [MooVC.Syntax](https://www.nuget.org/packages/MooVC.Syntax/) | `dotnet add package MooVC.Syntax` | MSBuild projects, solutions, and resource files |

`MooVC.Syntax.CSharp` includes `MooVC.Syntax` as a dependency, so installing the C# package is enough to run both console examples below.

### Target Frameworks

The core and syntax packages target .NET Standard 2.0, .NET 10, and .NET 11. The project that compiles the generated code must support the C# features you choose.

## Capabilities

### Syntax Generation

Apply the same C# conventions to every file your source generator produces. Pass a shared set of [rendering options](https://github.com/MooVC/MooVC/blob/master/src/MooVC.Syntax.CSharp.Tests/DefinitionTests/WhenToSnippetIsCalled.AsGenerator.cs) to `ToSnippet(options)` for each definition. To switch every generated file from file-scoped to block-scoped namespaces, change one setting.

* **Reuse common declarations.** Put shared attributes and interfaces in a helper so you can update all generated events together.
* **Keep diffs focused.** `ImportReferences()` collects the namespaces used by your types. MooVC removes duplicate `using` directives and sorts them, even if your generator discovers types in a different order.
* **Avoid name collisions.** Use global qualification to emit `global::System.Guid` when the consuming project defines its own `Guid`.
* **Catch mistakes early.** Validate each definition before emitting source so your generator can report an unnamed parameter or an invalid modifier.

Run the next two examples separately in a console app to generate an `OrderPlaced` event and the class library project that compiles it.

#### Generate a C# record

[MooVC.Syntax.CSharp](https://github.com/MooVC/MooVC/tree/master/src/MooVC.Syntax.CSharp) builds classes, interfaces, records, and structs. You can add attributes, generic constraints, members, and C# 14 extension blocks. The `Union` builder also generates C# 15 union declarations.

Pass .NET types directly to `WithParameters()`. Here, `ImportReferences()` adds `using System;` for `Guid`.

```csharp
using System;
using MooVC.Syntax;
using MooVC.Syntax.CSharp;

Definition orderPlaced = Builder.New<Definition>()
    .From("Orders.Events")
    .For<Record>(type => type
        .Named("OrderPlaced")
        .WithParameters(
            (Name: "OrderId", Type: typeof(Guid)),
            (Name: "Total", Type: typeof(decimal)))
        .IsPartial(false))
    .ImportReferences();

Console.WriteLine(orderPlaced);
```

Save the output as `OrderPlaced.cs` in a new directory.

```csharp
namespace Orders.Events;

using System;

public sealed record OrderPlaced(Guid OrderId, decimal Total);
```

To check the model, enumerate the errors returned by `orderPlaced.Validate(new(orderPlaced))`. To try a block-scoped namespace, replace the final line of the example with the following code. You can reuse `options` for every definition in your generator.

```csharp
var options = Options.Default.WithNamespace(Qualifier.Options.Block);
Console.WriteLine(orderPlaced.ToSnippet(options));
```

#### Generate a project file

[MooVC.Syntax](https://github.com/MooVC/MooVC/tree/master/src/MooVC.Syntax) also builds XML for MSBuild projects (`.csproj`), solutions (`.slnx`), and resources (`.resx`). Use `ToDocument()` when you want to work with the generated XML as an `XDocument`.

```csharp
using System;
using MooVC.Syntax;
using MooVC.Syntax.Project;

Project project = Builder.New<Project>()
    .Named("Orders.Events")
    .WithPropertyGroups(group => group
        .WithProperty("TargetFramework", "net10.0")
        .WithProperty("Nullable", "enable"));

Console.WriteLine(project);
```

Save the output as `Orders.Events.csproj` alongside `OrderPlaced.cs`. Run `dotnet build` in that directory to compile the library.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <Nullable>enable</Nullable>
  </PropertyGroup>
</Project>
```

#### Use MooVC in a Roslyn source generator

Generate `OrderPlaced` at compile time with a [Roslyn incremental generator](https://github.com/dotnet/roslyn/blob/main/docs/features/incremental-generators.cookbook.md). Roslyn supplies the project's `RootNamespace`, MooVC builds the record in `{RootNamespace}.Events`, and `AddSource()` sends the rendered C# directly to the compiler.

<details>
<summary>Project files for the generator and a .NET 10 console app</summary>

Create two sibling directories, `Orders.Generator` and `Shop`.

In `Orders.Generator/Orders.Generator.csproj`, the `IncludeGeneratorDependencies` target lets Roslyn load MooVC and its dependencies alongside the generator. `ExcludeAssets="runtime"` keeps the generator from supplying a second copy of Roslyn.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>netstandard2.0</TargetFramework>
    <LangVersion>latest</LangVersion>
    <CopyLocalLockFileAssemblies>true</CopyLocalLockFileAssemblies>
    <EnforceExtendedAnalyzerRules>true</EnforceExtendedAnalyzerRules>
  </PropertyGroup>
  <ItemGroup>
    <PackageReference Include="Microsoft.CodeAnalysis.CSharp" Version="4.4.0"
                      PrivateAssets="all" ExcludeAssets="runtime" />
    <PackageReference Include="MooVC.Syntax.CSharp" Version="11.0.0" PrivateAssets="all" />
  </ItemGroup>
  <Target Name="IncludeGeneratorDependencies"
          BeforeTargets="GetTargetPathWithTargetPlatformMoniker"
          DependsOnTargets="ResolveReferences">
    <ItemGroup>
      <TargetPathWithTargetPlatformMoniker Include="@(ReferenceCopyLocalPaths)"
                                           IncludeRuntimeDependency="false" />
    </ItemGroup>
  </Target>
</Project>
```

In `Shop/Shop.csproj`, reference the generator as an analyzer. The app needs no MooVC package reference.

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net10.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
    <ProjectReference Include="../Orders.Generator/Orders.Generator.csproj"
                      OutputItemType="Analyzer" ReferenceOutputAssembly="false" />
  </ItemGroup>
</Project>
```

</details>

Add the generator to `Orders.Generator/OrderEventGenerator.cs`. The shared rendering options qualify `Guid` as `global::System.Guid` so the code still works if the app defines its own `Guid`.

```csharp
using System;
using Microsoft.CodeAnalysis;
using MooVC.Syntax;
using MooVC.Syntax.CSharp;

[Generator(LanguageNames.CSharp)]
public sealed class OrderEventGenerator : IIncrementalGenerator
{
    private static readonly Options _options = Options.Default
        .WithTypes(types => types
            .WithQualifications(qualifications => qualifications
                .WithFormat(Qualification.Options.Formats.Global)));

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var rootNamespace = context.AnalyzerConfigOptionsProvider.Select(static (provider, _) =>
        {
            provider.GlobalOptions.TryGetValue("build_property.RootNamespace", out var name);
            return string.IsNullOrWhiteSpace(name) ? "Orders" : name;
        });

        context.RegisterSourceOutput(rootNamespace, static (output, root) =>
        {
            Definition orderPlaced = Builder.New<Definition>()
                .From($"{root}.Events")
                .For<Record>(type => type
                    .Named("OrderPlaced")
                    .WithParameters(
                        (Name: "OrderId", Type: typeof(Guid)),
                        (Name: "Total", Type: typeof(decimal)))
                    .IsPartial(false));

            output.AddSource("OrderPlaced.g.cs", orderPlaced.ToSnippet(_options).ToString());
        });
    }
}
```

With the default root namespace of `Shop`, the generator adds `Shop.Events.OrderPlaced` to the compilation. Use it directly in `Shop/Program.cs`.

```csharp
using System;
using Shop.Events;

var placed = new OrderPlaced(Guid.NewGuid(), 42m);
Console.WriteLine(placed.Total);
```

Run `dotnet run --project Shop` from the parent directory. The app prints `42` without a hand-written `OrderPlaced.cs` file.

### Compression

Compression enhances your code by shrinking payloads and eliminating boilerplate through the `ICompressor` abstraction with built-in Brotli, GZip, and Deflate implementations.

#### Usage
Compress or decompress streams and byte arrays with a single call.

```csharp
ICompressor provider = new GZipCompressor();
IEnumerable<byte> compressed = await provider.Compress(original, CancellationToken.None);
IEnumerable<byte> restored = await provider.Decompress(compressed, CancellationToken.None);
```

#### Infrastructure Options

* `MooVC.Infrastructure.Compression.LZ4` – LZ4 compressor implementation for high throughput scenarios

### Serialization and Cloning

Serialization and cloning streamline the persistence and duplication of complex objects through consistent `ISerializer` and `ICloner` interfaces. The core library includes a System.Text.Json implementation and supports optional compression.

#### Usage
Serialize or deserialize objects and create deep clones with a single call.

```csharp
var serializer = new MooVC.Serialization.Json.Serializer();
IEnumerable<byte> serializedOrder = await serializer.Serialize(purchaseOrder, CancellationToken.None);
Order clonedOrder = await serializer.Deserialize<Order>(serializedOrder, CancellationToken.None);
```

#### Infrastructure Options

* `MooVC.Infrastructure.Serialization.Json.Newtonsoft` – Newtonsoft.Json serializer
* `MooVC.Infrastructure.Serialization.MessagePack` – high performance binary serializer
* `MooVC.Infrastructure.Serialization.Bson.Newtonsoft` – BSON serializer
* `MooVC.Infrastructure.Serialization.Apex` – Apex binary serializer

### Paging

Paging slices large data sets into predictable chunks using `Directive` and `Page<T>` types, preventing timeouts and lowering memory usage.

#### Usage
Pages are zero-based. This request retrieves the second page of up to 25 customers.

```csharp
Directive request = new(Limit: 25, Page: 1);
Page<Customer> customerPage = customerQuery.ToPage(request);
```

#### Infrastructure Options
Provided in the core library; no additional packages required.

### Threading

Threading helpers coordinate asynchronous initialization and exclusive access to shared resources, reducing concurrency errors.

Helpers include:

* `Initializer<T>` for asynchronous lazy initialization
* `Coordinator<T>` for mutual exclusion by context

#### Usage

```csharp
var initializer = new Initializer<Configuration>(_ => LoadConfigAsync());
Configuration configuration = await initializer.Initialize(CancellationToken.None);

using var coordinator = new Coordinator<string>();
using IContext<string> context = await coordinator.Apply("orders", CancellationToken.None);
// exclusive work
```

#### Infrastructure Options
Provided in the core library; no additional packages required.

### Hosting

Hosting helpers safely start and stop long-running services across threads.

Helpers include:

* `ThreadSafeHostedService` to coordinate multiple hosted services

#### Usage

```csharp
var service = new ThreadSafeHostedService(logger, new[] { example });
await service.StartAsync(CancellationToken.None);
// ...
await service.StopAsync(CancellationToken.None);
```

#### Infrastructure Options
Provided in the core library; no additional packages required.

### LINQ and Collection Extensions

LINQ and collection extensions keep queries expressive and succinct. Each extension below targets a common scenario and includes an API-style summary for quick reference.

#### WhereIf

Conditionally apply a predicate only when a supplied condition is met.

##### Signature

```csharp
public static IEnumerable<T>? WhereIf<T>(
    this IEnumerable<T>? enumeration,
    bool isApplicable,
    Func<T, bool> predicate)

public static IEnumerable<T>? WhereIf<T>(
    this IEnumerable<T>? enumeration,
    Func<bool> condition,
    Func<T, bool> predicate)
```

##### Parameters

* `enumeration` – The sequence to filter.
* `isApplicable` / `condition` – Determines whether the filter is applied.
* `predicate` – The condition used to filter items.

##### Returns

* The filtered sequence if the condition is satisfied; otherwise, the original sequence.

##### Example

```csharp
IEnumerable<Order> activeOrders = allOrders.WhereIf(
    includeOnlyActive,
    order => order.IsActive);
```

#### ForAll

Execute an action for every element in the sequence, synchronously or asynchronously.

##### Signature

```csharp
public static void ForAll<T>(this IEnumerable<T>? items, Action<T> action)

public static Task ForAll<T>(this IEnumerable<T>? items, Func<T, Task> operation)
```

##### Parameters

* `items` – The sequence of items to iterate.
* `action` / `operation` – The delegate executed for each item.

##### Returns

* A `Task` representing completion for the asynchronous overload; otherwise, nothing.

##### Example

```csharp
await activeOrders.ForAll(ProcessOrderAsync);
```

#### Combine

Append additional items to an existing sequence without creating temporary collections.

##### Signature

```csharp
public static IEnumerable<T> Combine<T>(this IEnumerable<T>? source, T instance)

public static IEnumerable<T> Combine<T>(this IEnumerable<T>? source, IEnumerable<T>? instances)
```

##### Parameters

* `source` – The original sequence.
* `instance` / `instances` – Items to append to the sequence.

##### Returns

* A sequence containing the original elements followed by the appended items.

##### Example

```csharp
IEnumerable<int> combined = existing.Combine(new[] { 4, 5 });
```

#### ToIndex

Use each element as a dictionary key and select its value. This example maps each order to its ID.

##### Signature

```csharp
public static IDictionary<TSubject, TValue> ToIndex<TSubject, TValue>(
    this IEnumerable<TSubject>? source,
    Func<TSubject, TValue> selector)

public static IDictionary<TSubject, TTransform> ToIndex<TSubject, TTransform, TValue>(
    this IEnumerable<TSubject>? source,
    Func<TSubject, TValue> selector,
    Func<TValue, TTransform> transform)
```

##### Parameters

* `source` – The sequence to index.
* `selector` – Selects the value for each element.
* `transform` – Converts the selected value before insertion.

##### Returns

* A dictionary containing keys and values generated from the sequence.

##### Example

```csharp
IDictionary<Order, Guid> orderIds = allOrders
    .ToIndex(order => order.Id);
```

#### AddRange

Insert multiple items into an `ICollection<T>` without manual loops.

##### Signature

```csharp
public static void AddRange<T>(this ICollection<T> target, IEnumerable<T>? items)
```

##### Parameters

* `target` – The collection receiving new items.
* `items` – The elements to add to the collection.

##### Returns

* Nothing. The `target` collection is updated in place.

##### Example

```csharp
ICollection<Order> pending = new List<Order>();
pending.AddRange(@new);
```

#### Replace

Clear an `ICollection<T>` and populate it with a replacement sequence.

##### Signature

```csharp
public static void Replace<T>(this ICollection<T> target, IEnumerable<T>? replacements)
```

##### Parameters

* `target` – The collection whose contents are to be replaced.
* `replacements` – The new elements for the collection.

##### Returns

* Nothing. The `target` collection is overwritten with `replacements`.

##### Example

```csharp
ICollection<Order> processed = GetExistingOrders();
processed.Replace(latest);
```

#### Infrastructure Options
Provided in the core library; no additional packages required.

### Dynamic and I/O Helpers

Dynamic and I/O helpers reduce repetitive plumbing when working with dynamic objects, exceptions, and streams.

#### Usage
To clone an `ExpandoObject`, declare `original` as an `ExpandoObject` so the compiler can resolve the `Clone()` extension method.

```csharp
dynamic cloned = original.Clone();
```

#### Infrastructure Options
Provided in the core library; no additional packages required.

These features can be adopted piecemeal – pick the utilities that help your project and ignore the rest.

## Why Use MooVC?

* **Accelerated Development** – Reuse battle tested helpers instead of re‑implementing common infrastructure.
* **Consistency** – Uniform APIs for serialization, compression, and coordination keep code bases consistent across projects.
* **Productivity** – Extension methods and abstractions simplify code, letting software engineers focus on business logic.

Contributions and feedback are welcome.

## Origins

MooVC was originally created as a PHP based framework back in 2009, intended to support the rapid development of object-oriented web applications based on the Model-View-Controller design pattern that were to be rendered in well-formed XHTML.  It is from this that MooVC gets its name - the **M**odel-**o**bject-**o**riented-**V**iew-**C**ontroller.

While the original MooVC PHP based framework has long since been deprecated, many of the lessons learned from it have formed the basis of solutions the author has since developed.  This library, and those related to it, are all intended to support the rapid development of high quality software that addresses a variety of use-cases.