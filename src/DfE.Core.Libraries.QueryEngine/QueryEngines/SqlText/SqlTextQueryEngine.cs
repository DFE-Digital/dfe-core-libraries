using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.QueryEngines.SqlText;

public sealed record SqlQueryResult(
    string QueryText,
    IReadOnlyList<object?> Parameters,
    IReadOnlyDictionary<Type, string> Aliases);

public interface ISqlStringEmitter
{
    string EmitSelect(SqlSelect select, SqlPredicate? predicate);
}

public sealed class SqlTextQueryEngine : IQueryEngine<SqlQueryResult>
{
    private readonly ISqlQueryBuilder _sqlQueryBuilder;
    private readonly ISqlStringEmitter _sqlStringEmitter;

    public SqlTextQueryEngine(
        ISqlQueryBuilder sqlQueryBuilder,
        ISqlStringEmitter sqlStringEmitter)
    {
        _sqlQueryBuilder = sqlQueryBuilder ??
            throw new ArgumentNullException(nameof(sqlQueryBuilder));
        _sqlStringEmitter = sqlStringEmitter ??
            throw new ArgumentNullException(nameof(sqlStringEmitter));
    }

    public SqlQueryResult BuildQuery<TEntity, TProjection>(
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

        string commandText =
            _sqlStringEmitter.EmitSelect(plan.Select, plan.Predicate);

        return new SqlQueryResult(
            commandText,
            plan.Parameters,
            plan.Aliases);
    }

    public SqlQueryResult BuildQuery<TEntity, TProjection>(
        Expression<Func<TEntity, TProjection>> projection)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(projection);

        SqlQueryPlan plan = _sqlQueryBuilder.Build(projection);

        string commandText =
            _sqlStringEmitter.EmitSelect(plan.Select, predicate: null);

        return new SqlQueryResult(
            commandText,
            plan.Parameters,
            plan.Aliases);
    }
}
