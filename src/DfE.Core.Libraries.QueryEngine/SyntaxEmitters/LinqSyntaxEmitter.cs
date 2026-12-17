using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters;

public sealed class LinqSyntaxEmitter : ILinqSyntaxEmitter
{
    private readonly IReadOnlyList<ISqlNodeEmitter> _nodeEmitters;

    public LinqSyntaxEmitter(IEnumerable<ISqlNodeEmitter> nodeEmitters)
    {
        ArgumentNullException.ThrowIfNull(nodeEmitters);
        _nodeEmitters = [.. nodeEmitters];
    }

    public Expression<Func<T, bool>> EmitPredicate<T>(SqlPredicate predicate)
    {
        ArgumentNullException.ThrowIfNull(predicate);

        ParameterExpression parameter = Expression.Parameter(typeof(T), "u");
        Expression body = EmitNode(predicate.Root, parameter);
        return Expression.Lambda<Func<T, bool>>(body, parameter);
    }

    public Expression<Func<T, TProjection>> EmitProjection<T, TProjection>(SqlProjection projection)
    {
        ArgumentNullException.ThrowIfNull(projection);

        ParameterExpression parameter = Expression.Parameter(typeof(T), "u");
        List<MemberBinding> bindings = new(projection.Columns.Count);

        foreach (SqlColumn col in projection.Columns)
        {
            if (string.IsNullOrWhiteSpace(col.ProjectedName))
            {
                throw new InvalidOperationException(
                    "Projection column projected name cannot be null or whitespace.");
            }

            PropertyInfo member = typeof(TProjection).GetProperty(col.ProjectedName)
                ?? throw new InvalidOperationException(
                    $"Projection target property not found: '{col.ProjectedName}'.");

            Expression propertyExpression =
                PropertyPathExpressionBuilder
                    .BuildPropertyAccess(
                        parameter,
                        col.PropertyPath);

            Expression boundValue =
                PropertyPathExpressionBuilder
                    .EnsureTargetType(
                        propertyExpression,
                        member.PropertyType);

            bindings.Add(Expression.Bind(member, boundValue));
        }

        MemberInitExpression body =
            Expression.MemberInit(Expression.New(typeof(TProjection)), bindings);

        return Expression.Lambda<Func<T, TProjection>>(body, parameter);
    }

    public IQueryable<TProjection> EmitQuery<T, TProjection>(
        IQueryable<T> source,
        SqlPredicate predicate,
        SqlProjection projection)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentNullException.ThrowIfNull(projection);

        return EmitQueryInternal<T, TProjection>(source, projection, predicate);
    }

    public IQueryable<TProjection> EmitQuery<T, TProjection>(
        IQueryable<T> source,
        SqlProjection projection)
    {
        return EmitQueryInternal<T, TProjection>(source, projection, predicate: null);
    }

    private IQueryable<TProjection> EmitQueryInternal<T, TProjection>(
        IQueryable<T> source,
        SqlProjection projection,
        SqlPredicate? predicate)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(projection);

        IQueryable<T> filtered = predicate is not null
            ? source.Where(EmitPredicate<T>(predicate))
            : source;

        return filtered
            .Select(EmitProjection<T, TProjection>(projection));
    }

    private Expression EmitNode(SqlNode node, ParameterExpression parameter)
    {
        ArgumentNullException.ThrowIfNull(node);

        SqlNodeEmitterContext context =
            new(parameter, child =>
                EmitNode(child, parameter));

        foreach (ISqlNodeEmitter emitter in _nodeEmitters)
        {
            if (emitter.CanEmit(node))
            {
                return emitter.Emit(node, context);
            }
        }

        throw new NotSupportedException(
            $"Unsupported SQL AST node: '{node.GetType().Name}'.");
    }
}
