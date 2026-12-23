namespace MooVC.Syntax.Validation.ConversionOperatorTests;

using static MooVC.Syntax.Validation.ObjectExtensions_Resources;

public sealed class WhenImplicitOperatorIsCalled
{
    public static IEnumerable<(Type Source, Type Destination, Action Convert)> Conversions()
    {
        yield return Conversion<CSharp.Argument, Snippet>(value => value);
        yield return Conversion<CSharp.Argument, string>(value => value);
        yield return Conversion<CSharp.Argument.Modes, Snippet>(value => value);
        yield return Conversion<CSharp.Argument.Modes, string>(value => value);
        yield return Conversion<CSharp.Argument.Options, CSharp.Argument.Options.Formatters>(value => value);
        yield return Conversion<CSharp.Argument.Options, CSharp.Variable.Options>(value => value);
        yield return Conversion<CSharp.Argument.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Argument.Options.Formatters, Snippet>(value => value);
        yield return Conversion<CSharp.Argument.Options.Formatters, string>(value => value);
        yield return Conversion<CSharp.Attribute, Snippet>(value => value);
        yield return Conversion<CSharp.Attribute, string>(value => value);
        yield return Conversion<CSharp.Attribute.Options, CSharp.Attribute.Options.Styles>(value => value);
        yield return Conversion<CSharp.Attribute.Options, CSharp.Qualification.Options>(value => value);
        yield return Conversion<CSharp.Attribute.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Attribute.Specifiers, Snippet>(value => value);
        yield return Conversion<CSharp.Attribute.Specifiers, string>(value => value);
        yield return Conversion<CSharp.Base, Snippet>(value => value);
        yield return Conversion<CSharp.Base, string>(value => value);
        yield return Conversion<CSharp.Constraint, Snippet>(value => value);
        yield return Conversion<CSharp.Constraint, string>(value => value);
        yield return Conversion<CSharp.Constructor, Snippet>(value => value);
        yield return Conversion<CSharp.Constructor, string>(value => value);
        yield return Conversion<CSharp.Declaration, Snippet>(value => value);
        yield return Conversion<CSharp.Declaration, string>(value => value);
        yield return Conversion<CSharp.Directive, Snippet>(value => value);
        yield return Conversion<CSharp.Directive, string>(value => value);
        yield return Conversion<CSharp.Event, Snippet>(value => value);
        yield return Conversion<CSharp.Event, string>(value => value);
        yield return Conversion<CSharp.Event.Methods, Snippet>(value => value);
        yield return Conversion<CSharp.Event.Methods, string>(value => value);
        yield return Conversion<CSharp.Event.Options, CSharp.Scopes>(value => value);
        yield return Conversion<CSharp.Event.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Extension, Snippet>(value => value);
        yield return Conversion<CSharp.Extension, string>(value => value);
        yield return Conversion<CSharp.Field, Snippet>(value => value);
        yield return Conversion<CSharp.Field, string>(value => value);
        yield return Conversion<CSharp.Generic, Snippet>(value => value);
        yield return Conversion<CSharp.Generic, string>(value => value);
        yield return Conversion<CSharp.Implementation, Snippet>(value => value);
        yield return Conversion<CSharp.Implementation, string>(value => value);
        yield return Conversion<CSharp.Indexer, Snippet>(value => value);
        yield return Conversion<CSharp.Indexer, string>(value => value);
        yield return Conversion<CSharp.Indexer.Methods, Snippet>(value => value);
        yield return Conversion<CSharp.Indexer.Methods, string>(value => value);
        yield return Conversion<CSharp.Indexer.Options, CSharp.Parameter.Options>(value => value);
        yield return Conversion<CSharp.Indexer.Options, CSharp.Qualification.Options>(value => value);
        yield return Conversion<CSharp.Indexer.Options, CSharp.Scopes>(value => value);
        yield return Conversion<CSharp.Indexer.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Method, Snippet>(value => value);
        yield return Conversion<CSharp.Method, string>(value => value);
        yield return Conversion<CSharp.Method.Options, CSharp.Attribute.Options>(value => value);
        yield return Conversion<CSharp.Method.Options, CSharp.Parameter.Options>(value => value);
        yield return Conversion<CSharp.Method.Options, CSharp.Qualification.Options>(value => value);
        yield return Conversion<CSharp.Method.Options, CSharp.Scopes>(value => value);
        yield return Conversion<CSharp.Method.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Modifiers, Snippet>(value => value);
        yield return Conversion<CSharp.Modifiers, string>(value => value);
        yield return Conversion<CSharp.Moniker, CSharp.Qualification>(value => value);
        yield return Conversion<CSharp.Moniker, Name>(value => value);
        yield return Conversion<CSharp.Moniker, Snippet>(value => value);
        yield return Conversion<CSharp.Moniker, string>(value => value);
        yield return Conversion<CSharp.Natures, Snippet>(value => value);
        yield return Conversion<CSharp.Natures, string>(value => value);
        yield return Conversion<CSharp.New, Snippet>(value => value);
        yield return Conversion<CSharp.New, string>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Attribute.Options>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Attribute.Options.Styles>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Event.Options>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Indexer.Options>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Method.Options>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Parameter.Options>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Property.Options>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Qualification.Options>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Qualification.Options.Formats>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Type.Options>(value => value);
        yield return Conversion<CSharp.Options, CSharp.Variable.Options>(value => value);
        yield return Conversion<CSharp.Options, Identifier.Casing>(value => value);
        yield return Conversion<CSharp.Options, Identifier.Options>(value => value);
        yield return Conversion<CSharp.Options, Qualifier.Options>(value => value);
        yield return Conversion<CSharp.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Parameter, Snippet>(value => value);
        yield return Conversion<CSharp.Parameter, string>(value => value);
        yield return Conversion<CSharp.Parameter.Modes, Snippet>(value => value);
        yield return Conversion<CSharp.Parameter.Modes, string>(value => value);
        yield return Conversion<CSharp.Parameter.Options, CSharp.Attribute.Options>(value => value);
        yield return Conversion<CSharp.Parameter.Options, CSharp.Qualification.Options>(value => value);
        yield return Conversion<CSharp.Parameter.Options, CSharp.Variable.Options>(value => value);
        yield return Conversion<CSharp.Parameter.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Property, Snippet>(value => value);
        yield return Conversion<CSharp.Property, string>(value => value);
        yield return Conversion<CSharp.Property.Methods, Snippet>(value => value);
        yield return Conversion<CSharp.Property.Methods, string>(value => value);
        yield return Conversion<CSharp.Property.Options, CSharp.Attribute.Options>(value => value);
        yield return Conversion<CSharp.Property.Options, CSharp.Qualification.Options>(value => value);
        yield return Conversion<CSharp.Property.Options, CSharp.Scopes>(value => value);
        yield return Conversion<CSharp.Property.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Qualification, CSharp.Base>(value => value);
        yield return Conversion<CSharp.Qualification, CSharp.Implementation>(value => value);
        yield return Conversion<CSharp.Qualification, CSharp.Symbol>(value => value);
        yield return Conversion<CSharp.Qualification, Snippet>(value => value);
        yield return Conversion<CSharp.Qualification, string>(value => value);
        yield return Conversion<CSharp.Qualification.Options, CSharp.Qualification.Options.Formats>(value => value);
        yield return Conversion<CSharp.Qualification.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Result, Snippet>(value => value);
        yield return Conversion<CSharp.Result, string>(value => value);
        yield return Conversion<CSharp.Scopes, Snippet>(value => value);
        yield return Conversion<CSharp.Scopes, string>(value => value);
        yield return Conversion<CSharp.Symbol, CSharp.Attribute>(value => value);
        yield return Conversion<CSharp.Symbol, CSharp.Base>(value => value);
        yield return Conversion<CSharp.Symbol, CSharp.Implementation>(value => value);
        yield return Conversion<CSharp.Symbol, CSharp.Result>(value => value);
        yield return Conversion<CSharp.Symbol, Snippet>(value => value);
        yield return Conversion<CSharp.Symbol, string>(value => value);
        yield return Conversion<CSharp.Token, Snippet>(value => value);
        yield return Conversion<CSharp.Token, string>(value => value);
        yield return Conversion<CSharp.Type.Options, CSharp.Attribute.Options>(value => value);
        yield return Conversion<CSharp.Type.Options, CSharp.Event.Options>(value => value);
        yield return Conversion<CSharp.Type.Options, CSharp.Indexer.Options>(value => value);
        yield return Conversion<CSharp.Type.Options, CSharp.Method.Options>(value => value);
        yield return Conversion<CSharp.Type.Options, CSharp.Property.Options>(value => value);
        yield return Conversion<CSharp.Type.Options, CSharp.Qualification.Options>(value => value);
        yield return Conversion<CSharp.Type.Options, Snippet.Options>(value => value);
        yield return Conversion<CSharp.Variable, Snippet>(value => value);
        yield return Conversion<CSharp.Variable, string>(value => value);
        yield return Conversion<CSharp.Variable.Options, Identifier.Casing>(value => value);
        yield return Conversion<CSharp.Variable.Options, Identifier.Options>(value => value);
        yield return Conversion<Identifier, Snippet>(value => value);
        yield return Conversion<Identifier, string>(value => value);
        yield return Conversion<Name, CSharp.Declaration>(value => value);
        yield return Conversion<Name, CSharp.Generic>(value => value);
        yield return Conversion<Name, CSharp.Moniker>(value => value);
        yield return Conversion<Name, CSharp.Variable>(value => value);
        yield return Conversion<Name, Snippet>(value => value);
        yield return Conversion<Name, string>(value => value);
        yield return Conversion<Name[], Qualifier>(value => value);
        yield return Conversion<Path, string>(value => value);
        yield return Conversion<Qualifier, CSharp.Directive>(value => value);
        yield return Conversion<Qualifier, Name[]>(value => value);
        yield return Conversion<Qualifier, Snippet>(value => value);
        yield return Conversion<Qualifier, string>(value => value);
        yield return Conversion<Snippet, string>(value => value);
        yield return Conversion<Snippet.Options.IChain[], Snippet.Options.Strategies>(value => value);
        yield return Conversion<string, CSharp.Declaration>(value => value);
        yield return Conversion<string, CSharp.Qualification>(value => value);
        yield return Conversion<string, Qualifier>(value => value);
        yield return Conversion<string, Snippet>(value => value);
        yield return Conversion<Type, CSharp.Attribute>(value => value);
        yield return Conversion<Type, CSharp.Base>(value => value);
        yield return Conversion<Type, CSharp.Implementation>(value => value);
        yield return Conversion<Type, CSharp.Moniker>(value => value);
        yield return Conversion<Type, CSharp.Qualification>(value => value);
        yield return Conversion<Type, CSharp.Result>(value => value);
        yield return Conversion<Type, CSharp.Symbol>(value => value);
        yield return Conversion<Type, CSharp.Token>(value => value);
        yield return Conversion<Type, Qualifier>(value => value);

        static (Type Source, Type Destination, Action Convert) Conversion<TSource, TDestination>(Func<TSource, TDestination> convert)
            where TSource : class
        {
            return (typeof(TSource), typeof(TDestination), () => convert(null!));
        }
    }

    [Test]
    [MethodDataSource(nameof(Conversions))]
    public async Task GivenANullSourceThenTheExceptionIdentifiesBothTypes(Type source, Type destination, Action convert)
    {
        // Arrange
        const string ParameterName = "from";
        string expectedMessage = ConversionSourceRequired.Format(source, destination);

        // Act & Assert
        await GuardAssert.Throws<ArgumentNullException>(convert, ParameterName, expectedMessage);
    }
}