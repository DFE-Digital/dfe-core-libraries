using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies;

public sealed class ContainsMethodCallStrategyTests
{
    private static readonly MethodInfo StringContainsMethod =
        typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

    private static readonly MethodInfo StringContainsComparisonMethod =
        typeof(string).GetMethod(nameof(string.Contains), [typeof(string), typeof(StringComparison)])!;

    private static readonly MethodInfo StringStartsWithMethod =
        typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;

    private static readonly MethodInfo StringEndsWithMethod =
        typeof(string).GetMethod(nameof(string.EndsWith), [typeof(string)])!;

    private static readonly MethodInfo EnumerableContainsMethod =
        typeof(Enumerable)
            .GetMethods(BindingFlags.Public | BindingFlags.Static)
            .Single(method => method.Name == nameof(Enumerable.Contains) && method.GetParameters().Length == 2)
            .MakeGenericMethod(typeof(string));

    [Fact]
    public void CanHandle_StringContainsSingleArg_ReturnsTrue()
    {
        // arrange
        ContainsMethodCallStrategy strategy = new();
        ParameterExpression target = Expression.Parameter(typeof(string), "x");
        ConstantExpression value = Expression.Constant("academy");
        MethodCallExpression node = Expression.Call(target, StringContainsMethod, value);

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.True(canHandle);
    }

    [Fact]
    public void CanHandle_StringContainsWithStringComparison_ReturnsTrue()
    {
        // arrange
        ContainsMethodCallStrategy strategy = new();
        ParameterExpression target = Expression.Parameter(typeof(string), "x");
        ConstantExpression value = Expression.Constant("academy");
        ConstantExpression comparison = Expression.Constant(StringComparison.OrdinalIgnoreCase);
        MethodCallExpression node = Expression.Call(target, StringContainsComparisonMethod, value, comparison);

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.True(canHandle);
    }

    [Fact]
    public void CanHandle_OtherStringMethod_ReturnsFalse()
    {
        // arrange
        ContainsMethodCallStrategy strategy = new();
        ParameterExpression target = Expression.Parameter(typeof(string), "x");
        ConstantExpression value = Expression.Constant("academy");
        MethodCallExpression startsWithNode = Expression.Call(target, StringStartsWithMethod, value);
        MethodCallExpression endsWithNode = Expression.Call(target, StringEndsWithMethod, value);

        // act & assert
        Assert.False(strategy.CanHandle(startsWithNode));
        Assert.False(strategy.CanHandle(endsWithNode));
    }

    [Fact]
    public void CanHandle_NonStringDeclaringType_ReturnsFalse()
    {
        // arrange
        ContainsMethodCallStrategy strategy = new();
        ConstantExpression source = Expression.Constant(new[] { "a", "b" });
        ConstantExpression item = Expression.Constant("a");
        MethodCallExpression node = Expression.Call(EnumerableContainsMethod, source, item);

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.False(canHandle);
    }

    [Theory]
    [InlineData("academy", "%academy%")]
    [InlineData("", "%%")]
    [InlineData("100%_exact\\match", "%100%_exact\\match%")]
    public void Execute_StringContainsExpression_WrapsValueInLeadingAndTrailingWildcards(
    string inputValue,
    string expectedPattern)
    {
        // arrange
        ContainsMethodCallStrategy strategy = new();
        ParameterExpression target = Expression.Parameter(typeof(string), "name");
        ConstantExpression argument = Expression.Constant(inputValue);
        MethodCallExpression node = Expression.Call(target, StringContainsMethod, argument);

        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        StubSqlNode targetNode = new();
        string? evaluatedValue = null;

        SqlNode? VisitAndGetNode(Expression expr)
        {
            if (expr == node.Object)
            {
                context.CurrentNode = targetNode;
                return targetNode;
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
                _ => argument.Value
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
        Assert.Equal(expectedPattern, $"%{evaluatedValue}%");
    }

    private sealed record StubSqlNode : SqlNode;
}
