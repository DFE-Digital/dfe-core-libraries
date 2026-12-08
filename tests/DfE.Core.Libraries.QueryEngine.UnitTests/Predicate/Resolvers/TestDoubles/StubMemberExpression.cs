using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.TestDoubles;

[ExcludeFromCodeCoverage]
public static class StubMemberExpression
{
    public static MemberExpression CreateMemberExpression(Type paramType, string propertyName)
    {
        ParameterExpression param = Expression.Parameter(paramType, "c");
        return Expression.Property(param, propertyName);
    }
}
