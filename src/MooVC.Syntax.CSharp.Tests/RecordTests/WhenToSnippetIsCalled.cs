namespace MooVC.Syntax.CSharp.RecordTests;

using System.Diagnostics.CodeAnalysis;
using static MooVC.Syntax.CSharp.Type_Resources;

public sealed class WhenToSnippetIsCalled
{
    [Test]
    public async Task GivenADelegatingConstructorWithDirectivesThenTheyWrapOnlyTheConstructor()
    {
        // Arrange
        Attribute attribute = typeof(SetsRequiredMembersAttribute);
        Constructor constructor = Constructor.Undefined
            .WithInitializer(Constructor.Initializers.This)
            .WithArguments("default(string)")
            .AttributedWith(attribute.WithCondition("NET7_0_OR_GREATER"))
            .SuppressWarnings("CS8604", "CS8625");
        Record subject = RecordTestsData.Create(isPartial: true, constructors: [constructor]);
        Type.Options options = Type.Options.Default
            .WithQualifications(qualifications => qualifications.WithFormat(Qualification.Options.Formats.Global));

        // Act
        string result = subject.ToSnippet(options);

        // Assert
        const string Expected = """
            public sealed partial record Sample
            {
                #pragma warning disable CS8604, CS8625

                #if NET7_0_OR_GREATER
                [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute]
                #endif
                public Sample()
                    : this(default(string))
                {
                }

                #pragma warning restore CS8604, CS8625
            }
            """;

        _ = await Assert.That(result).IsEqualTo(Expected);
    }

    [Test]
    public async Task GivenOptionsNotProvidedThenArgumentNullExceptionIsThrown()
    {
        // Arrange
        Record subject = RecordTestsData.Create();
        Type.Options? options = default;

        // Act
        Action act = () => _ = subject.ToSnippet(options!);

        // Assert
        await GuardAssert.Throws<ArgumentNullException>(
            act,
            nameof(options),
            ToSnippetOptionsRequired.Format(typeof(Type)));
    }
}