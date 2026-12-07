namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;

using DfE.Core.Libraries.DesignPatterns.Specification;

public interface ISpecificationOrchestrator<TEntity, in TSource> where TEntity : class
{
    ISpecification<TEntity> Orchestrate(TSource source);
}
