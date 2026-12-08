using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters;

public interface ILinqSyntaxEmitter
{
    Expression<Func<T, bool>> EmitPredicate<T>(SqlPredicate predicate);

    Expression<Func<T, TProjection>> EmitProjection<T, TProjection>(SqlProjection projection);

    IQueryable<TProjection> EmitQuery<T, TProjection>(
        IQueryable<T> source,
        SqlPredicate predicate,
        SqlProjection projection);

    IQueryable<TProjection> EmitQuery<T, TProjection>(
        IQueryable<T> source,
        SqlProjection projection);
}
