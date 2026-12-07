using DfE.Core.Libraries.DesignPatterns.Specification;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Builder;

public interface ISqlQueryBuilder
{
    SqlQueryPlan Build<TEntity, TProjection>(
        ISpecification<TEntity> spec,
        Expression<Func<TEntity, TProjection>> projection);

    SqlQueryPlan Build<TEntity, TProjection>(
        Expression<Func<TEntity, TProjection>> projection);
}