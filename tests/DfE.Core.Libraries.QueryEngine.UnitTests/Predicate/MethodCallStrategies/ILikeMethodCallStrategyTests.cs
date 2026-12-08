using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies.TestDoubles;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies;

public sealed class ILikeMethodCallStrategyTests
{
    [Fact]
    public void Constructor_NullMemberResolver_ThrowsArgumentNullException()
    {
        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            new ILikeMethodCallStrategy(null!));
    }

    [Fact]
    public void CanHandle_NpgsqlILikeMethod_ReturnsTrue()
    {
        // arrange
        ILikeMethodCallStrategy strategy = new(new StubMemberPathResolver());
        MethodCallExpression node = Expression.Call(
            ILikeMethodStubs.ILikeThreeArg,
            Expression.Constant(null, typeof(object)),
            Expression.Constant("ProviderName"),
            Expression.Constant("%poplar%"));

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.True(
            canHandle,
            $"Expected CanHandle to be true for Method='{node.Method.Name}', DeclaringType='{node.Method.DeclaringType?.Name}'.");
    }

    [Fact]
    public void CanHandle_DifferentMethodName_ReturnsFalse()
    {
        // arrange
        ILikeMethodCallStrategy strategy = new(new StubMemberPathResolver());
        MethodCallExpression node = Expression.Call(
            ILikeMethodStubs.OtherMethod,
            Expression.Constant(null, typeof(object)),
            Expression.Constant("ProviderName"),
            Expression.Constant("%poplar%"));

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.False(canHandle);
    }

    [Fact]
    public void CanHandle_DifferentDeclaringType_ReturnsFalse()
    {
        // arrange
        ILikeMethodCallStrategy strategy = new(new StubMemberPathResolver());
        MethodCallExpression node = Expression.Call(
            ILikeMethodStubs.NonMatchingTypeMethod,
            Expression.Constant(null, typeof(object)),
            Expression.Constant("ProviderName"),
            Expression.Constant("%poplar%"));

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.False(canHandle);
    }

    [Fact]
    public void Execute_FewerThanThreeArguments_ReturnsEarlyWithoutSettingCurrentNode()
    {
        // arrange
        ILikeMethodCallStrategy strategy = new(new StubMemberPathResolver());
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        MethodCallExpression node = Expression.Call(
            ILikeMethodStubs.ILikeTwoArg,
            Expression.Constant(null, typeof(object)),
            Expression.Constant("ProviderName"));

        // act
        strategy.Execute(
            node,
            context,
            _ => null,
            _ => throw new InvalidOperationException("Evaluator should not be called."));

        // assert
        Assert.Null(context.CurrentNode);
    }

    [Fact]
    public void Execute_MemberExpressionColumn_ResolvesMemberAndCreatesILikeMatchNode()
    {
        // arrange
        StubMemberPathResolver memberResolver = new();
        StubSqlNode resolvedColumnNode = new();
        memberResolver.OnResolve = (_, ctx) => ctx.CurrentNode = resolvedColumnNode;

        ILikeMethodCallStrategy strategy = new(memberResolver);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());

        ParameterExpression entityParam = Expression.Parameter(typeof(SampleProvider), "p");
        MemberExpression memberExpr = Expression.Property(entityParam, nameof(SampleProvider.Name));
        ConstantExpression patternExpr = Expression.Constant("%academy%");

        MethodCallExpression node = Expression.Call(
            ILikeMethodStubs.ILikeThreeArg,
            Expression.Constant(null, typeof(object)),
            memberExpr,
            patternExpr);

        bool visitCalled = false;
        object? evaluatedValue = null;

        // act
        strategy.Execute(
            node,
            context,
            _ =>
            {
                visitCalled = true;
                return null;
            },
            expr =>
            {
                evaluatedValue = expr is ConstantExpression constant ? constant.Value : null;
                return evaluatedValue;
            });

        // assert
        Assert.False(visitCalled);
        Assert.Same(memberExpr, memberResolver.LastMemberExpression);
        Assert.Same(context, memberResolver.LastContext);
        Assert.Equal("%academy%", evaluatedValue);
        Assert.IsType<ILikeMatchNode>(context.CurrentNode);
    }

    [Fact]
    public void Execute_NonMemberColumnExpression_CallsVisitAndGetNodeAndCreatesILikeMatchNode()
    {
        // arrange
        StubMemberPathResolver memberResolver = new();
        ILikeMethodCallStrategy strategy = new(memberResolver);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());

        StubSqlNode visitedColumnNode = new();
        ConstantExpression nonMemberColumnExpr = Expression.Constant("column_expr");
        ConstantExpression patternExpr = Expression.Constant("%college%");

        MethodCallExpression node = Expression.Call(
            ILikeMethodStubs.ILikeThreeArg,
            Expression.Constant(null, typeof(object)),
            nonMemberColumnExpr,
            patternExpr);

        Expression? visitedExpression = null;
        object? evaluatedValue = null;

        // act
        strategy.Execute(
            node,
            context,
            expr =>
            {
                visitedExpression = expr;
                context.CurrentNode = visitedColumnNode;
                return visitedColumnNode;
            },
            expr =>
            {
                evaluatedValue = expr is ConstantExpression constant ? constant.Value : null;
                return evaluatedValue;
            });

        // assert
        Assert.Null(memberResolver.LastMemberExpression);
        Assert.Same(nonMemberColumnExpr, visitedExpression);
        Assert.Equal("%college%", evaluatedValue);
        Assert.IsType<ILikeMatchNode>(context.CurrentNode);
    }

    private sealed class SampleProvider
    {
        public string Name { get; init; } = string.Empty;
    }

    private sealed record StubSqlNode : SqlNode;

    private static class OtherFunctions
    {
        public static bool ILike(object? _, string matchExpression, string pattern) => true;
    }
}
