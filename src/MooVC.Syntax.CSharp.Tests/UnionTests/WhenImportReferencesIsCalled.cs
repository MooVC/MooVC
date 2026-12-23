namespace MooVC.Syntax.CSharp.UnionTests;

public sealed class WhenImportReferencesIsCalled
{
    [Test]
    public async Task GivenNestedCasesThenReferencesUseTheContainingUnionWithoutImportingIt()
    {
        // Arrange
        Definition subject = Builder
            .New<Definition>()
            .From("Orders")
            .For<Union>(result => result
                .Named("Result")
                .WithCases(Symbol.Undefined.Named("Result.Success"), Symbol.Undefined.Named("Failure"))
                .Containing(Type.New<Record>().Named("Success"), Type.New<Record>().Named("Failure")));

        // Act
        Definition result = subject.ImportReferences();

        // Assert
        const string Expected = """
            namespace Orders;

            public partial union Result(Result.Success, Result.Failure)
            {
                public sealed partial record Success;

                public sealed partial record Failure;
            }
            """;

        _ = await Assert.That(result.ToString()).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenUnionDefinitionThenCaseAndMemberNamespacesAreImported()
    {
        // Arrange
        Definition subject = Builder
            .New<Definition>()
            .From("Shelter")
            .For<Union>(pet => pet
                .Named("Pet")
                .WithCases((Name: "Cat", Qualifier: "Animals"), (Name: "Dog", Qualifier: "Animals"))
                .WithFields(field => field
                    .IsStatic(true)
                    .Named("Records")
                    .OfType((Name: "Registry", Qualifier: "Tracking"))
                    .WithDefault("new()"))
                .WithConstructors(constructor => constructor
                    .WithParameters(
                        (Name: "Tag", Type: Symbol.Undefined.Named("Identity.Tag")),
                        (Name: "Name", Type: Symbol.Undefined.Named("Identity.Label")))
                    .WithArguments("new Cat(tag, name)")
                    .WithBody("Records.Add(tag);"))
                .WithProperties(property => property
                    .Named("Status")
                    .OfType((Name: "Status", Qualifier: "Reports"))
                    .WithBehaviours(methods => methods
                        .WithGet("Records.Status;")
                        .WithSet(setter => setter.WithMode(Property.Methods.Setter.Modes.ReadOnly)))));

        // Act
        Definition result = subject.ImportReferences();

        // Assert
        const string Expected = """
            namespace Shelter;

            using Animals;
            using Identity;
            using Reports;
            using Tracking;

            public partial union Pet(Cat, Dog)
            {
                private static readonly Registry Records = new();

                public Pet(Tag tag, Label name)
                    : this(new Cat(tag, name))
                {
                    Records.Add(tag);
                }

                public Status Status => Records.Status;
            }
            """;

        _ = await Assert.That(result.ToString()).IsEqualTo(Expected);
    }
}