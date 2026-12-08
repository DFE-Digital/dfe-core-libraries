using System.Collections.Frozen;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Chaining;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories;
using Microsoft.Extensions.Options;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search;

public sealed record SearchTerm(string Key, string Value);

public sealed class SearchSpecificationOrchestrator<TEntity>
    : ISpecificationOrchestrator<TEntity, IEnumerable<SearchTerm>>
    where TEntity : class
{
    private const string TermOperator = "AND";

    private readonly IFieldSpecificationFactory<TEntity> _fieldSpecFactory;
    private readonly IChainingPredicateRegistry<TEntity> _chainingRegistry;
    private readonly FrozenDictionary<string, SearchSpecificationIndexKey> _keyLookup;

    public SearchSpecificationOrchestrator(
        IFieldSpecificationFactory<TEntity> fieldSpecFactory,
        IChainingPredicateRegistry<TEntity> chainingRegistry,
        IOptions<SearchSpecificationProfile> searchConfiguration)
    {
        _fieldSpecFactory = fieldSpecFactory ??
            throw new ArgumentNullException(nameof(fieldSpecFactory));

        _chainingRegistry = chainingRegistry ??
            throw new ArgumentNullException(nameof(chainingRegistry));

        SearchSpecificationProfile config =
            (searchConfiguration ??
                throw new ArgumentNullException(nameof(searchConfiguration))).Value
                    ?? throw new InvalidOperationException($"{nameof(SearchSpecificationProfile)} cannot be null.");

        _keyLookup = (config.Keys ?? [])
            .Where(k => k is not null && !string.IsNullOrWhiteSpace(k.SearchTermKey))
            .ToFrozenDictionary(k => k.SearchTermKey, StringComparer.OrdinalIgnoreCase);
    }

    public ISpecification<TEntity> Orchestrate(IEnumerable<SearchTerm> searchTerms)
    {
        ArgumentNullException.ThrowIfNull(searchTerms);

        ISpecification<TEntity>? rootSpec =
            searchTerms
                .Where(term => term is not null && !string.IsNullOrWhiteSpace(term.Value))
                .Select(term => BuildTermSpecification(term.Key, term.Value))
                .OfType<ISpecification<TEntity>>()
                .Aggregate(
                    seed: (ISpecification<TEntity>?)null,
                    func: (current, termSpec) => _chainingRegistry.Chain(current, termSpec, TermOperator));

        return rootSpec ?? throw new InvalidOperationException(
            "No valid search specifications could be orchestrated from the supplied search terms.");
    }

    private ISpecification<TEntity>? BuildTermSpecification(string key, string value)
    {
        SearchSpecificationIndexKey keyConfig = GetConfiguredKey(key);

        return keyConfig.IndexedFields!
            .Select(field => BuildFieldSpecification(field, value))
            .OfType<ISpecification<TEntity>>()
            .Aggregate(
                seed: (ISpecification<TEntity>?)null,
                func: (current, fieldSpec) =>
                    _chainingRegistry.Chain(current, fieldSpec, keyConfig.FieldChainingPredicate));
    }

    private SearchSpecificationIndexKey GetConfiguredKey(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        if (!_keyLookup.TryGetValue(key, out SearchSpecificationIndexKey? keyConfig))
        {
            throw new KeyNotFoundException(
                $"Search key '{key}' is not configured.");
        }

        if (keyConfig.IndexedFields is null || keyConfig.IndexedFields.Count == 0)
        {
            throw new InvalidOperationException(
                $"Search key '{key}' has no indexed fields configured.");
        }

        return keyConfig;
    }

    private ISpecification<TEntity>? BuildFieldSpecification(SearchSpecificationIndexedField field, string value)
    {
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(field.SearchBehaviours);

        ISpecification<TEntity>? fieldSpec = null;

        foreach (SearchSpecificationBehaviour behaviour in field.SearchBehaviours)
        {
            ISpecification<TEntity> leaf = _fieldSpecFactory.Create(field.FieldName, behaviour.Name, value);
            string op = behaviour.ChainingPredicate ?? field.DefaultBehaviourChainingPredicate;
            fieldSpec = _chainingRegistry.Chain(fieldSpec, leaf, op);
        }

        return fieldSpec;
    }
}
