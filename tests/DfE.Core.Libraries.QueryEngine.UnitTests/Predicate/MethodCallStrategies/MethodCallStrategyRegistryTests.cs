using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies;

public sealed class MethodCallStrategyRegistryTests
{
    private static readonly MethodInfo SupportedMethod =
        typeof(SampleMethods).GetMethod(
            nameof(SampleMethods.Supported),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(string)])!;

    private static readonly MethodInfo UnsupportedMethod =
        typeof(SampleMethods).GetMethod(
            nameof(SampleMethods.Unsupported),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(string)])!;

    [Fact]
    public void Execute_MatchingStrategy_DispatchesWithExactArguments()
    {
        // arrange
        Mock<IMethodCallStrategy> nonMatchingStrategy = new();
        nonMatchingStrategy
            .Setup(s => s.CanHandle(It.IsAny<MethodCallExpression>()))
            .Returns(false);

        Mock<IMethodCallStrategy> matchingStrategy = new();
        matchingStrategy
            .Setup(s => s.CanHandle(It.IsAny<MethodCallExpression>()))
            .Returns(true);

        MethodCallStrategyRegistry registry = new([nonMatchingStrategy.Object, matchingStrategy.Object]);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        MethodCallExpression node = Expression.Call(SupportedMethod, Expression.Constant("value"));

        SqlNode? expectedVisitedNode = CreateTestSqlColumn("Name");
        object? expectedEvaluatedValue = "evaluated";

        Func<Expression, SqlNode?> visitAndGetNode = _ => expectedVisitedNode;
        Func<Expression, object?> evaluator = _ => expectedEvaluatedValue;

        // act
        registry.Execute(node, context, visitAndGetNode, evaluator);

        // assert
        nonMatchingStrategy.Verify(s => s.CanHandle(node), Times.Once());
        nonMatchingStrategy.Verify(
            s => s.Execute(
                It.IsAny<MethodCallExpression>(),
                It.IsAny<PredicateBuildContext>(),
                It.IsAny<Func<Expression, SqlNode?>>(),
                It.IsAny<Func<Expression, object?>>()),
            Times.Never());

        matchingStrategy.Verify(s => s.CanHandle(node), Times.Once());
        matchingStrategy.Verify(
            s => s.Execute(node, context, visitAndGetNode, evaluator),
            Times.Once());
    }

    [Fact]
    public void Execute_MultipleMatchingStrategies_SelectsFirstMatchingStrategyInOrder()
    {
        // arrange
        Mock<IMethodCallStrategy> firstMatchingStrategy = new();
        firstMatchingStrategy
            .Setup(s => s.CanHandle(It.IsAny<MethodCallExpression>()))
            .Returns(true);

        Mock<IMethodCallStrategy> secondMatchingStrategy = new();
        secondMatchingStrategy
            .Setup(s => s.CanHandle(It.IsAny<MethodCallExpression>()))
            .Returns(true);

        MethodCallStrategyRegistry registry = new([firstMatchingStrategy.Object, secondMatchingStrategy.Object]);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        MethodCallExpression node = Expression.Call(SupportedMethod, Expression.Constant("value"));

        // act
        registry.Execute(node, context, _ => null, _ => null);

        // assert
        firstMatchingStrategy.Verify(
            s => s.Execute(
                node,
                context,
                It.IsAny<Func<Expression, SqlNode?>>(),
                It.IsAny<Func<Expression, object?>>()),
            Times.Once());
        secondMatchingStrategy.Verify(
            s => s.Execute(
                It.IsAny<MethodCallExpression>(),
                It.IsAny<PredicateBuildContext>(),
                It.IsAny<Func<Expression, SqlNode?>>(),
                It.IsAny<Func<Expression, object?>>()),
            Times.Never());
        secondMatchingStrategy.Verify(
            s => s.CanHandle(It.IsAny<MethodCallExpression>()),
            Times.Never());
    }

    [Fact]
    public void Execute_NoMatchingStrategy_ThrowsNotSupportedExceptionWithMethodName()
    {
        // arrange
        Mock<IMethodCallStrategy> nonMatchingStrategy = new();
        nonMatchingStrategy
            .Setup(s => s.CanHandle(It.IsAny<MethodCallExpression>()))
            .Returns(false);

        MethodCallStrategyRegistry registry = new([nonMatchingStrategy.Object]);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        MethodCallExpression node = Expression.Call(UnsupportedMethod, Expression.Constant("value"));

        // act & assert
        NotSupportedException exception = Assert.Throws<NotSupportedException>(() =>
            registry.Execute(node, context, _ => null, _ => null));

        Assert.Contains(nameof(SampleMethods.Unsupported), exception.Message, StringComparison.Ordinal);
        nonMatchingStrategy.Verify(s => s.CanHandle(node), Times.Once());
        nonMatchingStrategy.Verify(
            s => s.Execute(
                It.IsAny<MethodCallExpression>(),
                It.IsAny<PredicateBuildContext>(),
                It.IsAny<Func<Expression, SqlNode?>>(),
                It.IsAny<Func<Expression, object?>>()),
            Times.Never());
    }

    [Fact]
    public void Execute_EmptyStrategiesCollection_ThrowsNotSupportedException()
    {
        // arrange
        MethodCallStrategyRegistry registry = new([]);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        MethodCallExpression node = Expression.Call(SupportedMethod, Expression.Constant("value"));

        // act & assert
        Assert.Throws<NotSupportedException>(() =>
            registry.Execute(node, context, _ => null, _ => null));
    }

    [Fact]
    public void Execute_NullStrategiesCollection_ThrowsArgumentNullException()
    {
        // arrange
        MethodCallStrategyRegistry registry = new(null!);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        MethodCallExpression node = Expression.Call(SupportedMethod, Expression.Constant("value"));

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            registry.Execute(node, context, _ => null, _ => null));
    }

    [Fact]
    public void Execute_NullNode_ThrowsNullReferenceException()
    {
        // arrange
        Mock<IMethodCallStrategy> strategy = new();
        strategy
            .Setup(s => s.CanHandle(It.IsAny<MethodCallExpression>()))
            .Returns<MethodCallExpression>(n => n.Method == SupportedMethod);

        MethodCallStrategyRegistry registry = new([strategy.Object]);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());

        // act & assert
        Assert.Throws<NullReferenceException>(() =>
            registry.Execute(null!, context, _ => null, _ => null));
    }

    private static SqlColumn CreateTestSqlColumn(string propertyPath) =>
        new(
            Alias: "s0",
            Schema: "public",
            Table: "search_aggregate",
            Column: "provider_name",
            PropertyPath: propertyPath,
            ProjectedName: null);

    private static class SampleMethods
    {
        public static bool Supported(string value) => !string.IsNullOrEmpty(value);
        public static bool Unsupported(string value) => !string.IsNullOrEmpty(value);
    }
}
