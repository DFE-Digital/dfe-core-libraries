using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Metadata.Resolvers;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;
using DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Chaining;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories.Contributors;
using DfE.Core.Libraries.QueryEngine.Projection;
using DfE.Core.Libraries.QueryEngine.Projection.Resolvers;
using DfE.Core.Libraries.QueryEngine.QueryEngines.EntityFramework;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DfE.Core.Libraries.QueryEngine;

public static class CompositionRoot
{
    private const string QueryEngineSectionName = "QueryEngine";
    private const string EntityMetadataSectionPath = $"{QueryEngineSectionName}:EntityMetadata";
    private const string SearchProfileSectionPath = $"{QueryEngineSectionName}:SearchSpecificationProfile";
    private const string ConfiguredProfileSectionPath = $"{QueryEngineSectionName}:ConfiguredSpecificationProfile";

    private sealed record QueryEngineConfigurationRegistered;

    public static IServiceCollection AddSqlQueryEngineServices<TEntity, TDbContext>(
        this IServiceCollection services,
        IConfiguration configuration,
        float defaultFuzzyThreshold = 0.3f)
        where TEntity : class
        where TDbContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        return services
            .AddQueryEngineConfiguration(configuration)
            .AddQueryEngineCore()
            .AddSearchSpecificationOrchestration<TEntity>(defaultFuzzyThreshold)
            .AddConfiguredSpecificationOrchestration<TEntity>()
            .AddQueryEngineExecution<TDbContext>();
    }

    public static IServiceCollection AddQueryEngineConfiguration(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(services);
        ArgumentNullException.ThrowIfNull(configuration);

        if (services.Any(descriptor =>
            descriptor.ServiceType == typeof(QueryEngineConfigurationRegistered)))
        {
            return services;
        }

        services.TryAddSingleton<QueryEngineConfigurationRegistered>();
        services.Configure<Metadata.Options.EntityMetadata>(
            configuration.GetSection(EntityMetadataSectionPath));
        services.Configure<SearchSpecificationProfile>(
            configuration.GetSection(SearchProfileSectionPath));

        IConfigurationSection configuredProfilesSection =
            configuration.GetSection(ConfiguredProfileSectionPath);

        services.Configure<Dictionary<string, ConfiguredSpecificationProfile>>(
            configuredProfilesSection);

        foreach (IConfigurationSection profileSection in configuredProfilesSection.GetChildren())
        {
            services.Configure<ConfiguredSpecificationProfile>(profileSection.Key, profileSection);
        }

        return services;
    }

    public static IServiceCollection AddQueryEngineCore(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<EntityMetadataProvider>();
        services.TryAddSingleton<IClrTypeResolver, ClrTypeResolver>();
        services.TryAddSingleton<IEntityMetadataProvider, ConfigurationEntityMetadataProvider>();
        services.TryAddSingleton<ISqlOperatorMapper, SqlOperatorMapper>();
        services.TryAddTransient<AliasAllocator>(_ => new AliasAllocator());

        // Method call strategies & registry
        services.TryAddEnumerable(
        [
            ServiceDescriptor.Singleton<IMethodCallStrategy, ContainsMethodCallStrategy>(),
            ServiceDescriptor.Singleton<IMethodCallStrategy, StartsWithMethodCallStrategy>(),
            ServiceDescriptor.Singleton<IMethodCallStrategy, EndsWithMethodCallStrategy>(),
            ServiceDescriptor.Singleton<IMethodCallStrategy, ILikeMethodCallStrategy>(),
            ServiceDescriptor.Singleton<IMethodCallStrategy, TrigramsWordSimilarityMethodCallStrategy>()
        ]);
        services.TryAddSingleton<MethodCallStrategyRegistry>();

        // Member path & expression evaluation pipeline
        services.TryAddSingleton<IExpressionEvaluator, ExpressionEvaluator>();
        services.TryAddSingleton<IPropertyChainExtractor, PropertyChainExtractor>();
        services.TryAddSingleton<IColumnMappingResolver, ColumnMappingResolver>();
        services.TryAddSingleton<IMemberPathResolver, MemberPathResolver>();

        // Projection column resolver & query builders
        services.TryAddTransient<IColumnResolver, ColumnResolver>();
        services.TryAddTransient<PredicateBuilder>();
        services.TryAddTransient<ProjectionBuilder>();
        services.TryAddTransient<ISqlQueryBuilder, SqlQueryBuilder>();

        return services;
    }

    public static IServiceCollection AddSearchSpecificationOrchestration<TEntity>(
        this IServiceCollection services,
        float defaultFuzzyThreshold = 0.3f)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<IFieldSpecificationFactory<TEntity>>(
            sp => new FieldSpecificationFactory<TEntity>(
                defaultFuzzyThreshold,
                sp.GetServices<IFieldSpecificationContributor<TEntity>>()));
        services.TryAddSingleton<IChainingPredicateRegistry<TEntity>, ChainingPredicateRegistry<TEntity>>();
        services.TryAddSingleton<ISpecificationOrchestrator<TEntity, IEnumerable<SearchTerm>>,
            SearchSpecificationOrchestrator<TEntity>>();

        return services;
    }

    public static IServiceCollection AddConfiguredSpecificationOrchestration<TEntity>(
        this IServiceCollection services)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddSingleton<ISpecificationOrchestrator<TEntity, ConfiguredSpecificationProfile>,
            ConfiguredSpecificationOrchestrator<TEntity>>();

        return services;
    }

    public static IServiceCollection AddQueryEngineExecution<TDbContext>(
        this IServiceCollection services)
        where TDbContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(services);

        // Built-in SQL AST node emitters (extendable via additional ISqlNodeEmitter registrations)
        services.TryAddEnumerable(
        [
            ServiceDescriptor.Singleton<ISqlNodeEmitter, SqlColumnEmitter>(),
            ServiceDescriptor.Singleton<ISqlNodeEmitter, SqlConstantEmitter>(),
            ServiceDescriptor.Singleton<ISqlNodeEmitter, SqlBinaryEmitter>(),
            ServiceDescriptor.Singleton<ISqlNodeEmitter, ILikeMatchNodeEmitter>(),
            ServiceDescriptor.Singleton<ISqlNodeEmitter, TrigramsWordSimilarityNodeEmitter>()
        ]);

        services.TryAddTransient<LinqSyntaxEmitter>();
        services.TryAddTransient<ILinqSyntaxEmitter>(
            serviceProvider => serviceProvider.GetRequiredService<LinqSyntaxEmitter>());
        services.TryAddTransient<IQueryEngine<IQueryable>, EntityFrameworkQueryEngine<TDbContext>>();

        return services.AddEfCoreQueryableSource<TDbContext>();
    }

    public static IServiceCollection AddEfCoreQueryableSource<TDbContext>(
        this IServiceCollection services)
        where TDbContext : DbContext
    {
        ArgumentNullException.ThrowIfNull(services);

        services.TryAddScoped<EntityFrameworkQuerySourceProvider<TDbContext>>();
        services.TryAddScoped<IQuerySourceProvider<IQueryable>>(
            serviceProvider =>
                serviceProvider
                    .GetRequiredService<EntityFrameworkQuerySourceProvider<TDbContext>>());

        return services;
    }
}
