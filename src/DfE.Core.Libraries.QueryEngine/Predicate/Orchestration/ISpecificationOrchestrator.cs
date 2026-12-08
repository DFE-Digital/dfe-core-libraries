
using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Orchestration;

public interface ISpecificationOrchestrator<TEntity, in TSource> where TEntity : class
{
    ISpecification<TEntity> Orchestrate(TSource source);
}
