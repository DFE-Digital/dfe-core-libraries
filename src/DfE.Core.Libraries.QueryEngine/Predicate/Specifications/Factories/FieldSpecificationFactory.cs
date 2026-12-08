using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories.Contributors;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories;

public sealed class FieldSpecificationFactory<TEntity> : IFieldSpecificationFactory<TEntity>
    where TEntity : class
{
    private readonly IReadOnlyDictionary<string, Func<string, string, ISpecification<TEntity>>> _builtInCreators;
    private readonly IReadOnlyList<IFieldSpecificationContributor<TEntity>> _contributors;

    public FieldSpecificationFactory(
        float defaultFuzzyThreshold = 0.3f,
        IEnumerable<IFieldSpecificationContributor<TEntity>>? contributors = null)
    {
        _builtInCreators = new Dictionary<string, Func<string, string, ISpecification<TEntity>>>(
            StringComparer.OrdinalIgnoreCase)
        {
            ["exact"] = (field, val) => new ExactMatchSpecification<TEntity>(field, val),
            ["startswith"] = (field, val) => new StartsWithSpecification<TEntity>(field, val),
            ["contains"] = (field, val) => new ContainsSpecification<TEntity>(field, val),
            ["fuzzy"] = (field, val) => new TrigramFuzzySpecification<TEntity>(field, val, defaultFuzzyThreshold)
        };

        _contributors = contributors?.ToArray() ?? [];
    }

    public ISpecification<TEntity> Create(string fieldName, string behaviourName, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(fieldName);
        ArgumentException.ThrowIfNullOrWhiteSpace(behaviourName);
        ArgumentNullException.ThrowIfNull(value);

        foreach (IFieldSpecificationContributor<TEntity> contributor in _contributors)
        {
            if (contributor.CanHandle(fieldName, behaviourName))
            {
                return contributor.Create(fieldName, behaviourName, value);
            }
        }

        if (_builtInCreators.TryGetValue(behaviourName, out Func<string, string, ISpecification<TEntity>>? creator))
        {
            return creator(fieldName, value);
        }

        throw new NotSupportedException(
            $"Unsupported search behaviour '{behaviourName}' for field '{fieldName}'.");
    }
}
