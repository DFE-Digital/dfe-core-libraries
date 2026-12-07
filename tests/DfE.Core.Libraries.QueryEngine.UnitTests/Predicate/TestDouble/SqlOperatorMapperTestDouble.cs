using DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;
using Moq;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.TestDouble;

[ExcludeFromCodeCoverage]
internal static class SqlOperatorMapperTestDouble
{
    public static Mock<ISqlOperatorMapper> Mock() =>
        new(MockBehavior.Strict);

    public static Mock<ISqlOperatorMapper> MockForOperator(
        ExpressionType nodeType,
        string sqlOperator)
    {
        Mock<ISqlOperatorMapper> mapperMock = Mock();

        mapperMock
            .Setup(m => m.GetSqlOperator(nodeType))
            .Returns(sqlOperator)
            .Verifiable();

        return mapperMock;
    }
}
