namespace MooVC.Syntax.CSharp.UnionTests;

public sealed class WhenConstructorIsCalled
{
    [Test]
    public async Task GivenDefaultsThenUnionIsUndefined()
    {
        // Act
        var subject = new Union();

        // Assert
        _ = await Assert.That(subject.IsUndefined).IsTrue();
        _ = await Assert.That(subject.Cases).IsEmpty();
        _ = await Assert.That(subject.Constructors).IsEmpty();
        _ = await Assert.That(subject.Fields).IsEmpty();
    }
}