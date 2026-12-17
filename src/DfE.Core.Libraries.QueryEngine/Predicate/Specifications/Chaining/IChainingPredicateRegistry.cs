using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Chaining;

public interface IChainingPredicateRegistry<TEntity> where TEntity : class
{
    ISpecification<TEntity> Chain(
        ISpecification<TEntity>? left,
        ISpecification<TEntity> right,
        string? predicateOperator);
}
