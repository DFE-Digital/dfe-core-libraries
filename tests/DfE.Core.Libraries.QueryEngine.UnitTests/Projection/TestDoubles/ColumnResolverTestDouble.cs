using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Projection.Model;
using DfE.Core.Libraries.QueryEngine.Projection.Resolvers;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Projection.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class ColumnResolverTestDouble
{
    public static Mock<IColumnResolver> Mock() =>
        new(MockBehavior.Strict);

    public static Mock<IColumnResolver> MockForResolve(
        AliasAllocator allocator,
        TableColumn columnToReturn)
    {
        Mock<IColumnResolver> mock = Mock();

        mock
            .Setup(r =>
                r.Resolve(It.IsAny<MemberExpression>(), allocator))
            .Returns(columnToReturn)
            .Verifiable();

        return mock;
    }

    public static Mock<IColumnResolver> MockForResolveSequence(
        AliasAllocator allocator,
        params TableColumn[] columnsInOrder)
    {
        Mock<IColumnResolver> mock = Mock();
        Queue<TableColumn> queue = new(columnsInOrder);

        mock
            .Setup(r =>
                r.Resolve(It.IsAny<MemberExpression>(), allocator))
            .Returns(() => queue.Dequeue())
            .Verifiable();

        return mock;
    }
}
