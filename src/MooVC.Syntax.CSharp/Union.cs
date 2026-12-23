namespace MooVC.Syntax.CSharp
{
    using System.Collections.Generic;
    using System.Collections.Immutable;
    using System.ComponentModel.DataAnnotations;
    using System.Diagnostics;
    using System.Linq;
    using Fluentify;
    using Light.GuardClauses;
    using MooVC.Syntax.CSharp.Syntax;
    using MooVC.Syntax.Formatting;
    using MooVC.Syntax.Validation;
    using Valuify;
    using static MooVC.Syntax.CSharp.Union_Resources;
    using Ignore = Valuify.IgnoreAttribute;

    /// <summary>
    /// Represents a C# 15 union declaration with an ordered list of case types.
    /// </summary>
    /// <remarks>
    /// The compiler supplies the <c>Value</c> property and a constructor for each case.
    /// A declaration without additional members ends in a semicolon. A partial declaration that
    /// contributes members to a union defined elsewhere can omit the case list.
    /// </remarks>
    /// <example>
    /// <code>
    /// Union numberOrText = Type.New&lt;Union&gt;()
    ///     .Named("NumberOrText")
    ///     .WithCases(typeof(int), typeof(string))
    ///     .IsPartial(false);
    /// // public union NumberOrText(int, string);
    /// </code>
    /// </example>
    [AutoInitializeWith(nameof(Undefined))]
    [DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
    [Fluentify]
    [Valuify]
    public sealed partial class Union
        : Type
    {
        /// <summary>
        /// Represents the absence of a union declaration.
        /// </summary>
        public static readonly Union Undefined = new Union();
        private static readonly Qualification _void = typeof(void);

        /// <summary>
        /// Gets the case types accepted by the union.
        /// </summary>
        /// <value>The case symbols in declaration order.</value>
        public ImmutableArray<Symbol> Cases { get; internal set; } = ImmutableArray<Symbol>.Empty;

        /// <summary>
        /// Gets the explicitly declared constructors.
        /// </summary>
        /// <value>Additional constructors whose initializer arguments delegate to another union constructor.</value>
        public ImmutableArray<Constructor> Constructors { get; internal set; } = ImmutableArray<Constructor>.Empty;

        /// <summary>
        /// Gets the fields declared in the union body.
        /// </summary>
        /// <value>The static fields of the union.</value>
        public ImmutableArray<Field> Fields { get; internal set; } = ImmutableArray<Field>.Empty;

        /// <summary>
        /// Gets a value indicating whether the union is read-only.
        /// </summary>
        /// <value><see langword="true"/> to emit the <c>readonly</c> modifier.</value>
        public bool IsReadOnly { get; internal set; }

        /// <inheritdoc/>
        [Ignore]
        public override bool IsUndefined => !Cases.IsDefault
            && !Constructors.IsDefault
            && !Fields.IsDefault
            && this == Undefined;

        /// <inheritdoc/>
        public override IEnumerator<Qualifier> GetEnumerator()
        {
            using (IEnumerator<Qualifier> qualifiers = base.GetEnumerator())
            {
                while (qualifiers.MoveNext())
                {
                    yield return qualifiers.Current;
                }
            }

            foreach (Qualifier qualifier in Cases
                .SelectMany(symbol => IsNestedCase(symbol) ? symbol.Arguments.SelectMany(argument => argument) : symbol)
                .Concat(Constructors.SelectMany(constructor => constructor))
                .Concat(Fields.SelectMany(field => field)))
            {
                yield return qualifier;
            }
        }

        /// <summary>
        /// Validates the case types, declaration, and members of the union.
        /// </summary>
        /// <param name="validationContext">The validation context for this declaration.</param>
        /// <returns>The validation errors for the union and its children.</returns>
        public override IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            _ = validationContext.MustNotBeNull(message: ValidateContextRequired);

            if (IsUndefined)
            {
                return Enumerable.Empty<ValidationResult>();
            }

            IEnumerable<ValidationResult> results = base.Validate(validationContext)
                .Concat(ValidateCases())
                .Concat(ValidateMembers())
                .Concat(ValidateReservedNames());

            return validationContext
                .IncludeIf(!Cases.IsDefaultOrEmpty, nameof(Cases), symbol => !symbol.IsUndefined, results, Cases)
                .AndIf(!Constructors.IsDefaultOrEmpty, nameof(Constructors), constructor => !constructor.IsUndefined, Constructors)
                .AndIf(!Fields.IsDefaultOrEmpty, nameof(Fields), field => !field.IsUndefined, Fields)
                .Results;

            IEnumerable<ValidationResult> ValidateCases()
            {
                if (Cases.IsDefaultOrEmpty)
                {
                    if (!IsPartial || !ContributesToPartialDeclaration())
                    {
                        yield return new ValidationResult(ValidateCasesRequired, new[] { nameof(Cases) });
                    }

                    yield break;
                }

                var options = Qualification.Options.Default.WithFormat(Qualification.Options.Formats.Full);

                if (Cases.Select(symbol => RenderCase(symbol, options)).Distinct().Count() != Cases.Length)
                {
                    yield return new ValidationResult(ValidateCasesDuplicate, new[] { nameof(Cases) });
                }

                if (Cases.Any(symbol => symbol.Name.Moniker.ToString() == "void" || symbol.Name == _void))
                {
                    yield return new ValidationResult(ValidateCasesInvalid, new[] { nameof(Cases) });
                }
            }

            bool ContributesToPartialDeclaration()
            {
                return !Attributes.IsDefaultOrEmpty
                    || !Constructors.IsDefaultOrEmpty
                    || !Events.IsDefaultOrEmpty
                    || !Fields.IsDefaultOrEmpty
                    || !Indexers.IsDefaultOrEmpty
                    || !Interfaces.IsDefaultOrEmpty
                    || !Methods.IsDefaultOrEmpty
                    || !Operators.IsUndefined
                    || !Properties.IsDefaultOrEmpty
                    || !Types.IsDefaultOrEmpty;
            }

            IEnumerable<ValidationResult> ValidateMembers()
            {
                if (!Fields.IsDefaultOrEmpty && Fields.Any(field => !field.IsStatic))
                {
                    yield return new ValidationResult(ValidateFieldsInvalid, new[] { nameof(Fields) });
                }

                if (Properties.Any(property => property.Extensibility != Modifiers.Static
                    && ((property.Behaviours.HasGetter && property.Behaviours.Get.IsEmpty)
                    || (!property.Behaviours.Set.Mode.IsReadOnly && property.Behaviours.Set.Behaviour.IsEmpty))))
                {
                    yield return new ValidationResult(ValidatePropertiesInvalid, new[] { nameof(Properties) });
                }

                if (Events.Any(member => member.Extensibility != Modifiers.Static
                    && (member.Behaviours.Add.IsEmpty || member.Behaviours.Remove.IsEmpty)))
                {
                    yield return new ValidationResult(ValidateEventsInvalid, new[] { nameof(Events) });
                }

                if (Constructors.IsDefaultOrEmpty)
                {
                    yield break;
                }

                foreach (Constructor constructor in Constructors.Where(item => item.Extensibility != Modifiers.Static))
                {
                    if (constructor.Scope == Scopes.Public && constructor.Parameters.Length == 1)
                    {
                        yield return new ValidationResult(ValidateConstructorParametersInvalid, new[] { nameof(Constructors) });
                    }

                    if (constructor.Arguments.IsDefaultOrEmpty)
                    {
                        yield return new ValidationResult(ValidateConstructorInitializerRequired, new[] { nameof(Constructors) });
                    }
                }
            }

            IEnumerable<ValidationResult> ValidateReservedNames()
            {
                const string Value = "Value";

                if (Events.Any(member => member.Name.ToString() == Value))
                {
                    yield return new ValidationResult(ValidateValueReserved, new[] { nameof(Events) });
                }

                if (!Fields.IsDefaultOrEmpty && Fields.Any(field => field.Name.ToSnippet(Variable.Options.Pascal).ToString() == Value))
                {
                    yield return new ValidationResult(ValidateValueReserved, new[] { nameof(Fields) });
                }

                if (Methods.Any(method => method.ExplicitInterface.IsUndefined && method.Name.Name.ToString() == Value))
                {
                    yield return new ValidationResult(ValidateValueReserved, new[] { nameof(Methods) });
                }

                if (Properties.Any(property => property.ExplicitInterface.IsUndefined && property.Name.ToString() == Value))
                {
                    yield return new ValidationResult(ValidateValueReserved, new[] { nameof(Properties) });
                }

                if (Types.Any(type => type.Declaration.Name.ToString() == Value))
                {
                    yield return new ValidationResult(ValidateValueReserved, new[] { nameof(Types) });
                }
            }
        }

        /// <inheritdoc/>
        protected override Snippet PerformToSnippet(Options options)
        {
            Snippet signature = GetSignature();
            Snippet body = RenderMembers(options, Constructors, Fields);
            Snippet declaration = body.IsEmpty ? signature.Append(';') : body.Block(options, signature);

            return declaration.Prepend(options, Attributes.ToSnippet(options));

            Snippet GetSignature()
            {
                const string Separator = ", ";
                string name = Declaration;

                if (!Cases.IsDefaultOrEmpty)
                {
                    string cases = Separator.Combine(Cases, symbol => RenderCase(symbol, options));
                    name = $"{name}({cases})";
                }

                string header = " ".Combine(Scope, IsReadOnly.ReadOnly(), IsPartial.Partial(), "union", name);
                var result = Snippet.From(options, header);

                if (!Interfaces.IsDefaultOrEmpty)
                {
                    string interfaces = Separator.Combine(Interfaces, symbol => symbol.ToSnippet(options));
                    result = result.Append(options, Snippet.From(options, $": {interfaces}").Shift(options));
                }

                foreach (Generic argument in Declaration.Arguments.Where(item => !item.Constraints.IsDefaultOrEmpty))
                {
                    string constraints = Separator.Combine(argument.Constraints, constraint => constraint.ToSnippet(options));
                    result = result.Append(options, Snippet.From(options, $"where {argument.Name} : {constraints}").Shift(options));
                }

                return result;
            }
        }

        private string GetDebuggerDisplay()
        {
            return $"{nameof(Union)} {{ " +
                $"{nameof(Declaration)} = `{DebuggerDisplayFormatter.Format(Declaration)}`, " +
                $"{nameof(Cases)} = `{DebuggerDisplayFormatter.Format(Cases)}`, " +
                $"{nameof(IsUndefined)} = `{DebuggerDisplayFormatter.Format(IsUndefined)}` }}";
        }

        private bool IsNestedCase(Symbol symbol)
        {
            return !Types.IsDefaultOrEmpty
                && (symbol.Name.Qualifier.IsUnqualified || symbol.Name.Qualifier.ToString() == Declaration.Name.ToString())
                && Types.Any(type => type.Declaration.Name.ToString() == symbol.Name.Moniker.ToString());
        }

        private string RenderCase(Symbol symbol, Qualification.Options options)
        {
            if (!IsNestedCase(symbol))
            {
                return symbol.ToSnippet(options);
            }

            Symbol nested = symbol.Named(symbol.Name.From(Qualifier.Unqualified));

            return $"{Declaration}.{nested.ToSnippet(options)}";
        }
    }
}