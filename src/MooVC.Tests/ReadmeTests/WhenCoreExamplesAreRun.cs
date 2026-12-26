namespace MooVC.ReadmeTests;

using System.Reflection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MooVC.Compression;
using Binder = Microsoft.CSharp.RuntimeBinder.Binder;

public sealed class WhenCoreExamplesAreRun
{
    [Test]
    public async Task GivenCompressionThenGZipRoundTripsOriginalBytes()
    {
        // Arrange
        string program = $$"""
            using MooVC.Compression;

            byte[] original = { 0, 1, 2, 255 };
            {{Usage("Compression")}}
            Console.WriteLine(Convert.ToHexString(compressed.Take(2).ToArray()));
            Console.WriteLine(Convert.ToHexString(restored.ToArray()));
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo("1F8B\n000102FF");
    }

    [Test]
    public async Task GivenSerializationThenClonedOrderHasSameValuesAndSeparateItems()
    {
        // Arrange
        string program = $$"""
            var purchaseOrder = new Order(42, new[] { "Book", "Pen" });
            {{Usage("Serialization and Cloning")}}
            clonedOrder.Items[0] = "Bag";
            Console.WriteLine($"{clonedOrder.Id} {string.Join(",", clonedOrder.Items)}");
            Console.WriteLine(purchaseOrder.Items[0]);

            record Order(int Id, string[] Items);
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo("42 Bag,Pen\nBook");
    }

    [Test]
    public async Task GivenPagingThenReturnsSecondPageAndTotal()
    {
        // Arrange
        string program = $$"""
            using MooVC.Linq;
            using MooVC.Paging;

            var customerQuery = Enumerable.Range(1, 60).Select(id => new Customer(id)).AsQueryable();
            {{Usage("Paging")}}
            Console.WriteLine($"{customerPage.Count} of {customerPage.Total}");
            Console.WriteLine($"{customerPage.First().Id}-{customerPage.Last().Id}");

            record Customer(int Id);
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo("25 of 60\n26-50");
    }

    [Test]
    public async Task GivenThreadingThenConfigurationIsCachedAndOrdersAreLocked()
    {
        // Arrange
        string program = $$"""
            using MooVC.Threading;
            using MooVC.Threading.Coordination;

            Task<Configuration> LoadConfigAsync() => Task.FromResult(new Configuration());
            {{Usage("Threading")}}
            var cached = await initializer.Initialize(CancellationToken.None);
            Console.WriteLine(ReferenceEquals(configuration, cached));
            try
            {
                using var second = await coordinator.Apply("orders", CancellationToken.None, TimeSpan.Zero);
            }
            catch (TimeoutException)
            {
                Console.WriteLine(context.Subject);
            }

            class Configuration { }
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo("True\norders");
    }

    [Test]
    public async Task GivenHostingThenStartsAndStopsTheHostedServiceInOrder()
    {
        // Arrange
        string program = $$"""
            using Microsoft.Extensions.Hosting;
            using Microsoft.Extensions.Logging.Abstractions;
            using MooVC.Hosting;

            var example = new ExampleService();
            var logger = NullLogger<ThreadSafeHostedService>.Instance;
            {{Usage("Hosting")}}

            class ExampleService : IHostedService
            {
                public Task StartAsync(CancellationToken cancellationToken)
                {
                    Console.WriteLine("Started");
                    return Task.CompletedTask;
                }

                public Task StopAsync(CancellationToken cancellationToken)
                {
                    Console.WriteLine("Stopped");
                    return Task.CompletedTask;
                }
            }
            """;

        // Act
        string result = await Run(program, typeof(IHostedService).Assembly, typeof(ILogger).Assembly);

        // Assert
        _ = await Assert.That(result).IsEqualTo("Started\nStopped");
    }

    [Test]
    public async Task GivenDynamicCloneThenNestedChangesDoNotAffectOriginal()
    {
        // Arrange
        string program = $$"""
            using System.Dynamic;
            using MooVC.Dynamic;

            var original = new ExpandoObject();
            dynamic order = original;
            order.Customer = new ExpandoObject();
            order.Customer.Name = "Ada";
            {{Usage("Dynamic and I/O Helpers")}}
            Console.WriteLine(cloned.Customer.Name);
            cloned.Customer.Name = "Grace";
            Console.WriteLine(order.Customer.Name);
            """;

        // Act
        string result = await Run(program, typeof(Binder).Assembly);

        // Assert
        _ = await Assert.That(result).IsEqualTo("Ada\nAda");
    }

    private static Task<string> Run(string program, params Assembly[] dependencies)
    {
        return Readme.Run(
            $$"""
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Threading;
            using System.Threading.Tasks;
            {{program}}
            """,
            [typeof(ICompressor).Assembly, .. dependencies]);
    }

    private static string Usage(string heading)
    {
        return Readme.Examples(heading, level: 3).Single();
    }
}