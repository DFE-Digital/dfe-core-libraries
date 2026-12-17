using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories;

public interface IFieldSpecificationFactory<TEntity> where TEntity : class
{
    ISpecification<TEntity> Create(string fieldName, string behaviourName, string value);
}
