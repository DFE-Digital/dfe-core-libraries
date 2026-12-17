using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Chaining;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories;
using Microsoft.Extensions.Options;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured;

public sealed class ConfiguredSpecificationOrchestrator<TEntity>
    : ISpecificationOrchestrator<TEntity, ConfiguredSpecificationProfile>
        where TEntity : class
{
    private const string DefaultOperator = "AND";

    private readonly IFieldSpecificationFactory<TEntity> _fieldSpecFactory;
    private readonly IChainingPredicateRegistry<TEntity> _chainingRegistry;
    private readonly IOptionsMonitor<ConfiguredSpecificationProfile> _profileOptions;

    public ConfiguredSpecificationOrchestrator(
        IFieldSpecificationFactory<TEntity> fieldSpecFactory,
        IChainingPredicateRegistry<TEntity> chainingRegistry,
        IOptionsMonitor<ConfiguredSpecificationProfile> profileOptions)
    {
        _fieldSpecFactory = fieldSpecFactory ??
            throw new ArgumentNullException(nameof(fieldSpecFactory));
        _chainingRegistry = chainingRegistry ??
            throw new ArgumentNullException(nameof(chainingRegistry));
        _profileOptions = profileOptions ??
            throw new ArgumentNullException(nameof(profileOptions));
    }

    public ISpecification<TEntity> Orchestrate(string profileName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(profileName);

        ConfiguredSpecificationProfile profile = _profileOptions.Get(profileName);

        if (profile is null || profile.SpecificationGroups is null or { Count: 0 })
        {
            throw new InvalidOperationException(
                $"Export profile '{profileName}' was not found or has no specification groups.");
        }

        return Orchestrate(profile);
    }

    public ISpecification<TEntity> Orchestrate(ConfiguredSpecificationProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);

        if (profile.SpecificationGroups is null or { Count: 0 })
        {
            throw new InvalidOperationException(
                "No specification groups were found in the export profile configuration.");
        }

        ISpecification<TEntity>? rootSpec = profile.SpecificationGroups
            .Where(group => group is not null && group.Conditions is { Count: > 0 })
            .Select(group => (
                Spec: BuildGroupSpecification(group!),
                Operator: group!.GroupOperator ?? DefaultOperator))
            .Where(item => item.Spec is not null)
            .Aggregate(
                seed: (ISpecification<TEntity>?)null,
                func: (current, item) => ChainOrSeed(current, item.Spec!, item.Operator));

        return rootSpec ?? throw new InvalidOperationException(
            "No valid search specifications could be built from export profile configuration.");
    }

    private ISpecification<TEntity>? BuildGroupSpecification(ConfiguredSpecificationGroup group)
    {
        return group.Conditions!
            .Select(condition =>
            {
                ArgumentNullException.ThrowIfNull(condition);

                ISpecification<TEntity> spec = _fieldSpecFactory.Create(
                    condition.Field,
                    condition.Behaviour,
                    condition.Value);

                return (Spec: spec, Operator: condition.Operator ?? DefaultOperator);
            })
            .Aggregate(
                seed: (ISpecification<TEntity>?)null,
                func: (current, item) => ChainOrSeed(current, item.Spec, item.Operator));
    }

    private ISpecification<TEntity> ChainOrSeed(
        ISpecification<TEntity>? current,
        ISpecification<TEntity> next,
        string operatorName) =>
        current is null
            ? next
            : _chainingRegistry.Chain(current, next, operatorName);
}
