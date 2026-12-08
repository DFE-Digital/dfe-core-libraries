using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories.Contributors;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class FieldSpecificationFactoryTestDouble
{
    public sealed class GiasEstablishment
    {
        public int Urn { get; set; }
        public string EstablishmentName { get; set; } = string.Empty;
        public string? Postcode { get; set; }
    }

    public sealed class TestSpecification<T> : ISpecification<T>
    {
        private readonly Func<T, bool> _predicate;
        private readonly Expression<Func<T, bool>> _expression;

        public TestSpecification(
            string tag,
            Func<T, bool>? predicate = null,
            Expression<Func<T, bool>>? expression = null)
        {
            Tag = tag;
            _predicate = predicate ?? (_ => true);
            _expression = expression ?? (candidate => _predicate(candidate));
        }

        public string Tag { get; }

        public bool IsSatisfiedBy(T candidate) => _predicate(candidate);

        public Expression<Func<T, bool>> ToExpression() => _expression;
    }

    public sealed class TestFieldSpecificationContributor : IFieldSpecificationContributor<GiasEstablishment>
    {
        private readonly Func<string, string, bool> _canHandlePredicate;
        private readonly Func<string, string, string, ISpecification<GiasEstablishment>>? _createFactory;

        public TestFieldSpecificationContributor(
            Func<string, string, bool> canHandlePredicate,
            Func<string, string, string, ISpecification<GiasEstablishment>>? createFactory = null)
        {
            _canHandlePredicate = canHandlePredicate;
            _createFactory = createFactory;
        }

        public int CanHandleCallCount { get; private set; }

        public int CreateCallCount { get; private set; }

        public string? LastFieldName { get; private set; }

        public string? LastBehaviourName { get; private set; }

        public string? LastValue { get; private set; }

        public bool CanHandle(string fieldName, string behaviourName)
        {
            CanHandleCallCount++;
            return _canHandlePredicate(fieldName, behaviourName);
        }

        public ISpecification<GiasEstablishment> Create(string fieldName, string behaviourName, string value)
        {
            CreateCallCount++;
            LastFieldName = fieldName;
            LastBehaviourName = behaviourName;
            LastValue = value;

            return _createFactory is not null
                ? _createFactory(fieldName, behaviourName, value)
                : CreateSpecification("ContributedSpec");
        }
    }

    public static ISpecification<GiasEstablishment> CreateSpecification(
        string tag = "CustomSpec",
        Func<GiasEstablishment, bool>? predicate = null,
        Expression<Func<GiasEstablishment, bool>>? expression = null) =>
        new TestSpecification<GiasEstablishment>(tag, predicate, expression);

    public static TestFieldSpecificationContributor CreateContributor(
        Func<string, string, bool> canHandlePredicate,
        Func<string, string, string, ISpecification<GiasEstablishment>>? createFactory = null) =>
        new(canHandlePredicate, createFactory);
}
