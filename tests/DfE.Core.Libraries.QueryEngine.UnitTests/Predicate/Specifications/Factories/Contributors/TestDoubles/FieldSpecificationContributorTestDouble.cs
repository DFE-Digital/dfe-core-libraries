using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Factories.Contributors;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.Factories.Contributors.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class FieldSpecificationContributorTestDouble
{
    public static Mock<IFieldSpecificationContributor<TEntity>> Mock<TEntity>()
        where TEntity : class =>
        new(MockBehavior.Strict);

    public static Mock<IFieldSpecificationContributor<TEntity>> MockForHandle<TEntity>(
        string expectedFieldName,
        string expectedBehaviourName,
        string expectedValue,
        ISpecification<TEntity> specificationToReturn)
        where TEntity : class
    {
        Mock<IFieldSpecificationContributor<TEntity>> contributorMock = Mock<TEntity>();

        contributorMock
            .Setup(c =>
                c.CanHandle(expectedFieldName, expectedBehaviourName))
            .Returns(true);
        contributorMock
            .Setup(c =>
                c.Create(expectedFieldName, expectedBehaviourName, expectedValue))
            .Returns(specificationToReturn);

        return contributorMock;
    }

    public static Mock<IFieldSpecificationContributor<TEntity>> MockForReject<TEntity>(
        string expectedFieldName,
        string expectedBehaviourName)
        where TEntity : class
    {
        Mock<IFieldSpecificationContributor<TEntity>> contributorMock = Mock<TEntity>();

        contributorMock
            .Setup(c =>
                c.CanHandle(expectedFieldName, expectedBehaviourName))
            .Returns(false);

        return contributorMock;
    }
}
