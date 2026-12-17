using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories.Contributors;

public interface IFieldSpecificationContributor<TEntity> where TEntity : class
{
    bool CanHandle(string fieldName, string behaviourName);
    ISpecification<TEntity> Create(string fieldName, string behaviourName, string value);
}
