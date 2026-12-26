namespace MooVC.ReadmeTests;

using MooVC.Linq;

public sealed class WhenExtensionExamplesAreRun
{
    [Test]
    [Arguments(true, "1,3")]
    [Arguments(false, "1,2,3")]
    public async Task GivenWhereIfThenAppliesOnlyRequestedFilter(bool filter, string expected)
    {
        // Arrange
        string program = $$"""
            Order[] allOrders = { new(1), new(2, false), new(3) };
            bool includeOnlyActive = {{(filter ? "true" : "false")}};
            {{Example("WhereIf")}}
            Console.WriteLine(string.Join(",", activeOrders.Select(order => order.Number)));
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo(expected);
    }

    [Test]
    public async Task GivenForAllThenProcessesEveryOrderOnce()
    {
        // Arrange
        string program = $$"""
            using System.Collections.Concurrent;

            Order[] activeOrders = { new(1), new(2), new(3) };
            var processed = new ConcurrentBag<int>();

            async Task ProcessOrderAsync(Order order)
            {
                await Task.Yield();
                processed.Add(order.Number);
            }

            {{Example("ForAll")}}
            Console.WriteLine(string.Join(",", processed.OrderBy(number => number)));
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo("1,2,3");
    }

    [Test]
    public async Task GivenCombineThenAppendsItemsInOrder()
    {
        // Arrange
        string program = $$"""
            int[] existing = { 1, 2, 3 };
            {{Example("Combine")}}
            Console.WriteLine(string.Join(",", combined));
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo("1,2,3,4,5");
    }

    [Test]
    public async Task GivenToIndexThenMapsEachOrderToItsIdentifier()
    {
        // Arrange
        string program = $$"""
            Order[] allOrders = { new(1), new(2) };
            {{Example("ToIndex")}}
            Console.WriteLine(orderIds.Count);
            Console.WriteLine(allOrders.All(order => orderIds[order] == order.Id));
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo("2\nTrue");
    }

    [Test]
    public async Task GivenAddRangeThenAddsEachNewOrder()
    {
        // Arrange
        string program = $$"""
            Order[] @new = { new(4), new(5) };
            {{Example("AddRange")}}
            Console.WriteLine(string.Join(",", pending.Select(order => order.Number)));
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo("4,5");
    }

    [Test]
    public async Task GivenReplaceThenUpdatesExistingCollectionInPlace()
    {
        // Arrange
        string program = $$"""
            var existing = new List<Order> { new(1) };
            ICollection<Order> GetExistingOrders() => existing;
            Order[] latest = { new(2), new(3) };
            {{Example("Replace")}}
            Console.WriteLine(string.Join(",", existing.Select(order => order.Number)));
            """;

        // Act
        string result = await Run(program);

        // Assert
        _ = await Assert.That(result).IsEqualTo("2,3");
    }

    private static string Example(string heading)
    {
        return Readme.Examples(heading)[1];
    }

    private static Task<string> Run(string program)
    {
        return Readme.Run(
            $$"""
            using System;
            using System.Collections.Generic;
            using System.Linq;
            using System.Threading.Tasks;
            using MooVC.Collections.Generic;
            using MooVC.Linq;

            {{program}}

            record Order(int Number, bool IsActive = true)
            {
                public Guid Id { get; } = Guid.NewGuid();
            }
            """,
            typeof(IEnumerableExtensions).Assembly);
    }
}