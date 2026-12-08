using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.TestDoubles;

[ExcludeFromCodeCoverage]
internal sealed class FieldSpecificationFactoryTestDouble<TEntity>
    where TEntity : class
{
    private readonly Mock<IFieldSpecificationFactory<TEntity>> _mock = new();

    public IFieldSpecificationFactory<TEntity> Object => _mock.Object;

    public FieldSpecificationFactoryTestDouble<TEntity> ReturnsSpecification(
        string field,
        string behaviour,
        string value,
        ISpecification<TEntity> specification)
    {
        _mock
            .Setup(f => f.Create(field, behaviour, value))
            .Returns(specification);

        return this;
    }

    public void VerifyCreatedOnce(string field, string behaviour, string value) =>
        _mock.Verify(f =>
            f.Create(field, behaviour, value), Times.Once());

    public void VerifyNoCalls() =>
        _mock.VerifyNoOtherCalls();
}



