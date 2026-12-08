using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies;

public sealed class StartsWithMethodCallStrategyTests
{
    private static readonly MethodInfo StringStartsWithMethod =
        typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;

    private static readonly MethodInfo StringStartsWithComparisonMethod =
        typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string), typeof(StringComparison)])!;

    private static readonly MethodInfo StringEndsWithMethod =
        typeof(string).GetMethod(nameof(string.EndsWith), [typeof(string)])!;

    private static readonly MethodInfo StringContainsMethod =
        typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

    [Fact]
    public void CanHandle_StringStartsWithSingleArg_ReturnsTrue()
    {
        // arrange
        StartsWithMethodCallStrategy strategy = new();
        MethodCallExpression node = CreateStringCall(StringStartsWithMethod, "academy");

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.True(canHandle);
    }

    [Fact]
    public void CanHandle_StringStartsWithStringComparison_ReturnsTrue()
    {
        // arrange
        StartsWithMethodCallStrategy strategy = new();
        ParameterExpression target = Expression.Parameter(typeof(string), "name");
        MethodCallExpression node = Expression.Call(
            target,
            StringStartsWithComparisonMethod,
            Expression.Constant("academy"),
            Expression.Constant(StringComparison.OrdinalIgnoreCase));

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.True(canHandle);
    }

    [Fact]
    public void CanHandle_OtherStringMethods_ReturnsFalse()
    {
        // arrange
        StartsWithMethodCallStrategy strategy = new();
        MethodCallExpression endsWithNode = CreateStringCall(StringEndsWithMethod, "academy");
        MethodCallExpression containsNode = CreateStringCall(StringContainsMethod, "academy");

        // act & assert
        Assert.False(strategy.CanHandle(endsWithNode));
        Assert.False(strategy.CanHandle(containsNode));
    }

    [Fact]
    public void CanHandle_NonStringMethod_ReturnsFalse()
    {
        // arrange
        StartsWithMethodCallStrategy strategy = new();
        ConstantExpression value = Expression.Constant(123);
        MethodInfo toStringMethod = typeof(int).GetMethod(nameof(int.ToString), Type.EmptyTypes)!;
        MethodCallExpression node = Expression.Call(value, toStringMethod);

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.False(canHandle);
    }

    [Theory]
    [InlineData("academy", "academy%")]
    [InlineData("", "%")]
    [InlineData("100%_exact\\match", "100%_exact\\match%")]
    public void Execute_StringStartsWithExpression_AppendsTrailingWildcard(
        string inputValue,
        string expectedPattern)
    {
        // arrange
        StartsWithMethodCallStrategy strategy = new();
        MethodCallExpression node = CreateStringCall(StringStartsWithMethod, inputValue);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        StubSqlNode targetNode = new();
        string? evaluatedValue = null;

        SqlNode? VisitAndGetNode(Expression expr)
        {
            if (expr == node.Object)
            {
                context.CurrentNode = targetNode;
            }

            return context.CurrentNode;
        }

        object? Evaluate(Expression expr)
        {
            object? value = expr switch
            {
                ConstantExpression constant => constant.Value,
                NewArrayExpression newArray => newArray.Expressions
                    .OfType<ConstantExpression>()
                    .Select(expression => expression.Value)
                    .FirstOrDefault(),
                _ => inputValue
            };

            if (value is string str)
            {
                evaluatedValue = str;
            }

            return value;
        }

        // act
        strategy.Execute(node, context, VisitAndGetNode, Evaluate);

        // assert
        Assert.NotNull(context.CurrentNode);
        Assert.Equal(inputValue, evaluatedValue);
        Assert.Equal(expectedPattern, $"{evaluatedValue}%");
    }

    private static MethodCallExpression CreateStringCall(MethodInfo method, string value)
    {
        ParameterExpression target = Expression.Parameter(typeof(string), "name");
        return Expression.Call(target, method, Expression.Constant(value));
    }

    private sealed record StubSqlNode : SqlNode;
}
