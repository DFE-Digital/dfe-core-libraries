using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.TestDoubles;

[ExcludeFromCodeCoverage]
internal sealed class SpecificationTestDouble<TEntity>
{
    private readonly Mock<ISpecification<TEntity>> _mock = new();

    public ISpecification<TEntity> Object => _mock.Object;

    public SpecificationTestDouble<TEntity> ReturnsExpression(
        Expression<Func<TEntity, bool>> predicate)
    {
        _mock
            .Setup(s => s.ToExpression())
            .Returns(predicate);

        return this;
    }

    public void VerifyExpressionRequestedOnce() =>
        _mock.Verify(s =>
            s.ToExpression(), Times.Once());

    public static ISpecification<TEntity> FromPredicate(
        Expression<Func<TEntity, bool>> predicate) =>
        new SpecificationTestDouble<TEntity>()
            .ReturnsExpression(predicate)
            .Object;
}
