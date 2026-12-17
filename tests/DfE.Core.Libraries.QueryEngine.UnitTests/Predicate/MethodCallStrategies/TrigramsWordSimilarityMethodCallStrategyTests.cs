using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies.TestDoubles;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies;

public sealed class TrigramsWordSimilarityMethodCallStrategyTests
{
    [Fact]
    public void Constructor_NullMemberResolver_ThrowsArgumentNullException()
    {
        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            new TrigramsWordSimilarityMethodCallStrategy(null!));
    }

    [Fact]
    public void CanHandle_NullNode_ThrowsArgumentNullException()
    {
        // arrange
        TrigramsWordSimilarityMethodCallStrategy strategy = new(new StubMemberPathResolver());

        // act & assert
        Assert.Throws<ArgumentNullException>(() => strategy.CanHandle(null!));
    }

    [Fact]
    public void CanHandle_NpgsqlTrigramsWordSimilarityMethod_ReturnsTrue()
    {
        // arrange
        TrigramsWordSimilarityMethodCallStrategy strategy = new(new StubMemberPathResolver());
        MethodCallExpression node = Expression.Call(
            TrigramsMethodStubs.TrigramsWordSimilarityThreeArg,
            Expression.Constant(null, typeof(object)),
            Expression.Constant("ProviderName"),
            Expression.Constant("poplar"));

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.True(canHandle);
    }

    [Fact]
    public void CanHandle_DifferentMethodName_ReturnsFalse()
    {
        // arrange
        TrigramsWordSimilarityMethodCallStrategy strategy = new(new StubMemberPathResolver());
        MethodCallExpression node = Expression.Call(
            TrigramsMethodStubs.OtherTrigramsMethod,
            Expression.Constant(null, typeof(object)),
            Expression.Constant("ProviderName"),
            Expression.Constant("poplar"));

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.False(canHandle);
    }

    [Fact]
    public void CanHandle_DifferentDeclaringType_ReturnsFalse()
    {
        // arrange
        TrigramsWordSimilarityMethodCallStrategy strategy = new(new StubMemberPathResolver());
        MethodCallExpression node = Expression.Call(
            TrigramsMethodStubs.NonMatchingTypeMethod,
            Expression.Constant(null, typeof(object)),
            Expression.Constant("ProviderName"),
            Expression.Constant("poplar"));

        // act
        bool canHandle = strategy.CanHandle(node);

        // assert
        Assert.False(canHandle);
    }

    [Fact]
    public void Execute_NullArguments_ThrowsArgumentNullException()
    {
        // arrange
        TrigramsWordSimilarityMethodCallStrategy strategy = new(new StubMemberPathResolver());
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        MethodCallExpression node = Expression.Call(
            TrigramsMethodStubs.TrigramsWordSimilarityThreeArg,
            Expression.Constant(null, typeof(object)),
            Expression.Constant("ProviderName"),
            Expression.Constant("poplar"));

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            strategy.Execute(null!, context, _ => null, _ => null));
        Assert.Throws<ArgumentNullException>(() =>
            strategy.Execute(node, null!, _ => null, _ => null));
        Assert.Throws<ArgumentNullException>(() =>
            strategy.Execute(node, context, null!, _ => null));
        Assert.Throws<ArgumentNullException>(() =>
            strategy.Execute(node, context, _ => null, null!));
    }

    [Fact]
    public void Execute_FewerThanThreeArguments_ReturnsEarlyWithoutSettingCurrentNode()
    {
        // arrange
        TrigramsWordSimilarityMethodCallStrategy strategy = new(new StubMemberPathResolver());
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        MethodCallExpression node = Expression.Call(
            TrigramsMethodStubs.TrigramsWordSimilarityTwoArg,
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
    public void Execute_MemberExpressionColumn_ResolvesMemberAndCreatesTrigramsWordSimilarityMatchNode()
    {
        // arrange
        SqlColumn resolvedColumnNode = CreateTestSqlColumn("Name");
        StubMemberPathResolver memberResolver = new()
        {
            OnResolve = (_, ctx) => ctx.CurrentNode = resolvedColumnNode
        };

        TrigramsWordSimilarityMethodCallStrategy strategy = new(memberResolver);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());

        ParameterExpression entityParam = Expression.Parameter(typeof(SampleProvider), "p");
        MemberExpression memberExpr = Expression.Property(entityParam, nameof(SampleProvider.Name));
        ConstantExpression termExpr = Expression.Constant("academy");

        MethodCallExpression node = Expression.Call(
            TrigramsMethodStubs.TrigramsWordSimilarityThreeArg,
            Expression.Constant(null, typeof(object)),
            memberExpr,
            termExpr);

        bool visitCalled = false;
        object? evaluatedTerm = null;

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
                evaluatedTerm = ((ConstantExpression)expr).Value;
                return evaluatedTerm;
            });

        // assert
        Assert.False(visitCalled);
        Assert.Same(memberExpr, memberResolver.LastMemberExpression);
        Assert.Same(context, memberResolver.LastContext);
        Assert.Equal("academy", evaluatedTerm);
        TrigramsWordSimilarityMatchNode matchNode =
            Assert.IsType<TrigramsWordSimilarityMatchNode>(context.CurrentNode);
        Assert.NotNull(matchNode);
    }

    [Fact]
    public void Execute_NonMemberColumnExpression_CallsVisitAndGetNodeAndCreatesMatchNode()
    {
        // arrange
        StubMemberPathResolver memberResolver = new();
        TrigramsWordSimilarityMethodCallStrategy strategy = new(memberResolver);
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());

        SqlColumn visitedColumnNode = CreateTestSqlColumn("Name");
        ConstantExpression nonMemberColumnExpr = Expression.Constant("column_expr");
        ConstantExpression termExpr = Expression.Constant("college");

        MethodCallExpression node = Expression.Call(
            TrigramsMethodStubs.TrigramsWordSimilarityThreeArg,
            Expression.Constant(null, typeof(object)),
            nonMemberColumnExpr,
            termExpr);

        Expression? visitedExpression = null;
        object? evaluatedTerm = null;

        // act
        strategy.Execute(
            node,
            context,
            expr =>
            {
                visitedExpression = expr;
                return visitedColumnNode;
            },
            expr =>
            {
                evaluatedTerm = ((ConstantExpression)expr).Value;
                return evaluatedTerm;
            });

        // assert
        Assert.Null(memberResolver.LastMemberExpression);
        Assert.Same(nonMemberColumnExpr, visitedExpression);
        Assert.Equal("college", evaluatedTerm);
        TrigramsWordSimilarityMatchNode matchNode =
            Assert.IsType<TrigramsWordSimilarityMatchNode>(context.CurrentNode);
        Assert.NotNull(matchNode);
    }

    [Fact]
    public void Execute_UnresolvedColumnNode_ThrowsInvalidOperationException()
    {
        // arrange
        TrigramsWordSimilarityMethodCallStrategy strategy = new(new StubMemberPathResolver());
        PredicateBuildContext context = new(new EntityMetadataProvider(), new AliasAllocator());
        MethodCallExpression node = Expression.Call(
            TrigramsMethodStubs.TrigramsWordSimilarityThreeArg,
            Expression.Constant(null, typeof(object)),
            Expression.Constant("unresolved_column"),
            Expression.Constant("academy"));

        // act & assert
        Assert.Throws<InvalidOperationException>(() =>
            strategy.Execute(node, context, _ => null, _ => "academy"));
    }

    private static SqlColumn CreateTestSqlColumn(string propertyPath) =>
        new(
            Alias: "s0",
            Schema: "public",
            Table: "search_aggregate",
            Column: "provider_name",
            PropertyPath: propertyPath,
            ProjectedName: null);

    private sealed class SampleProvider
    {
        public string Name { get; init; } = string.Empty;
    }
}
