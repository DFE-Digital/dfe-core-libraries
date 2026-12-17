using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters;
using Microsoft.EntityFrameworkCore;

namespace DfE.Core.Libraries.QueryEngine.QueryEngines.EntityFramework;

public sealed class EntityFrameworkQueryEngine<TDbContext> :
    IQueryEngine<IQueryable> where TDbContext : DbContext
{
    private readonly ISqlQueryBuilder _sqlQueryBuilder;
    private readonly IQuerySourceProvider<IQueryable> _sourceProvider;
    private readonly ILinqSyntaxEmitter _linqSyntaxEmitter;

    public EntityFrameworkQueryEngine(
        ISqlQueryBuilder sqlQueryBuilder,
        IQuerySourceProvider<IQueryable> sourceProvider,
        ILinqSyntaxEmitter linqSyntaxEmitter)
    {
        _sqlQueryBuilder = sqlQueryBuilder ??
            throw new ArgumentNullException(nameof(sqlQueryBuilder));
        _sourceProvider = sourceProvider ??
            throw new ArgumentNullException(nameof(sourceProvider));
        _linqSyntaxEmitter = linqSyntaxEmitter ??
            throw new ArgumentNullException(nameof(linqSyntaxEmitter));
    }

    public IQueryable BuildQuery<TEntity, TProjection>(
        ISpecification<TEntity> spec,
        Expression<Func<TEntity, TProjection>> projection)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(projection);

        SqlQueryPlan plan = _sqlQueryBuilder.Build(spec, projection);

        if (plan.Predicate is null)
        {
            throw new InvalidOperationException(
                $"SqlQueryBuilder produced a null predicate for specification '{spec.GetType().Name}'.");
        }

        IQueryable source = _sourceProvider.GetSource<TEntity>();
        IQueryable<TEntity> typedSource =
            source as IQueryable<TEntity>
            ?? throw new InvalidOperationException(
                $"Query source for '{typeof(TEntity).Name}' must implement '{nameof(IQueryable<>)}', but resolved '{source.GetType().Name}'.");

        return _linqSyntaxEmitter.EmitQuery<TEntity, TProjection>(
            typedSource,
            plan.Predicate,
            plan.Select.Projection);
    }

    public IQueryable BuildQuery<TEntity, TProjection>(
        Expression<Func<TEntity, TProjection>> projection)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(projection);

        SqlQueryPlan plan = _sqlQueryBuilder.Build(projection);

        IQueryable source = _sourceProvider.GetSource<TEntity>();
        IQueryable<TEntity> typedSource =
            source as IQueryable<TEntity>
            ?? throw new InvalidOperationException(
                $"Query source for '{typeof(TEntity).Name}' must implement '{nameof(IQueryable<>)}', but resolved '{source.GetType().Name}'.");

        return _linqSyntaxEmitter
            .EmitQuery<TEntity, TProjection>(
                typedSource,
                plan.Select.Projection);
    }
}
