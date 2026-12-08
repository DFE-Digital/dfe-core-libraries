using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Chaining;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.TestDoubles;

[ExcludeFromCodeCoverage]
internal sealed class ChainingPredicateRegistryTestDouble<TEntity>
    where TEntity : class
{
    private readonly Mock<IChainingPredicateRegistry<TEntity>> _mock = new();

    public IChainingPredicateRegistry<TEntity> Object => _mock.Object;

    public ChainingPredicateRegistryTestDouble<TEntity> ReturnsChained(
        ISpecification<TEntity> left,
        ISpecification<TEntity> right,
        string operatorName,
        ISpecification<TEntity> result)
    {
        _mock
            .Setup(r =>
                r.Chain(left, right, operatorName))
            .Returns(result);

        return this;
    }

    public void VerifyChainedOnce(
        ISpecification<TEntity> left,
        ISpecification<TEntity> right,
        string operatorName) =>
        _mock.Verify(r =>
            r.Chain(left, right, operatorName), Times.Once());

    public void VerifyNoCalls() =>
        _mock.VerifyNoOtherCalls();
}
