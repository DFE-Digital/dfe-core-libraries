using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine;

public interface IQueryEngine<out TQuery>
{
    TQuery BuildQuery<TEntity, TProjection>(
        ISpecification<TEntity> spec,
        Expression<Func<TEntity, TProjection>> projection)
        where TEntity : class;

    TQuery BuildQuery<TEntity, TProjection>(
        Expression<Func<TEntity, TProjection>> projection)
        where TEntity : class;
}
