using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;
using DfE.Core.Libraries.QueryEngine.Projection;

namespace DfE.Core.Libraries.QueryEngine.Builder;

public sealed class SqlQueryBuilder : ISqlQueryBuilder
{
    private readonly IEntityMetadataProvider _metadata;
    private readonly ProjectionBuilder _projectionBuilder;
    private readonly AliasAllocator _aliasAllocator;
    private readonly PredicateBuilder _predicateBuilder;

    public SqlQueryBuilder(
        IEntityMetadataProvider metadata,
        ProjectionBuilder projectionBuilder,
        AliasAllocator aliasAllocator,
        PredicateBuilder predicateBuilder)
    {
        _metadata = metadata ??
            throw new ArgumentNullException(nameof(metadata));
        _projectionBuilder = projectionBuilder ??
            throw new ArgumentNullException(nameof(projectionBuilder));
        _aliasAllocator = aliasAllocator ??
            throw new ArgumentNullException(nameof(aliasAllocator));
        _predicateBuilder = predicateBuilder ??
            throw new ArgumentNullException(nameof(predicateBuilder));
    }

    public SqlQueryPlan Build<TEntity, TProjection>(
        ISpecification<TEntity> spec,
        Expression<Func<TEntity, TProjection>> projection)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(projection);

        Expression<Func<TEntity, bool>> expr =
            spec.ToExpression() ??
                throw new InvalidOperationException(
                    $"Specification '{spec.GetType().FullName}' returned a null expression.");

        PredicateBuildResult predicateResult =
            _predicateBuilder.Build(expr.Body, _aliasAllocator, _metadata);

        return BuildInternal(
            projection,
            predicateResult.Predicate,
            predicateResult.Joins,
            predicateResult.Parameters);
    }

    public SqlQueryPlan Build<TEntity, TProjection>(
        Expression<Func<TEntity, TProjection>> projection)
    {
        ArgumentNullException.ThrowIfNull(projection);

        return BuildInternal(
            projection,
            predicate: null,
            joins: [],
            parameters: []);
    }

    private SqlQueryPlan BuildInternal<TEntity, TProjection>(
        Expression<Func<TEntity, TProjection>> projection,
        SqlPredicate? predicate,
        IReadOnlyList<JoinDescriptor> joins,
        IReadOnlyList<object?> parameters)
    {
        SqlProjection sqlProjection =
            _projectionBuilder.Build(projection);

        EntityMetadata rootMeta =
            _metadata.Get(typeof(TEntity));

        string rootAlias =
            _aliasAllocator.GetOrCreate(typeof(TEntity));

        IReadOnlyDictionary<Type, string> aliases =
            _aliasAllocator.Snapshot();

        SqlSelect select =
            new(
                rootMeta.Schema,
                rootMeta.Table,
                rootAlias,
                sqlProjection,
                joins,
                predicate);

        return new SqlQueryPlan(select, predicate, parameters, aliases);
    }
}
