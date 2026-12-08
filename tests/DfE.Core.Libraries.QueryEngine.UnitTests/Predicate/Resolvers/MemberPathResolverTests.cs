using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.TestDoubles;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers;

public sealed class MemberPathResolverTests
{
    [Fact]
    public void Constructor_WhenExtractorIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IColumnMappingResolver> columnResolverMock =
            ColumnMappingResolverTestDouble.Mock();
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.Mock();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new MemberPathResolver(null!, columnResolverMock.Object, evaluatorMock.Object));

        Assert.Equal("extractor", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenColumnResolverIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.Mock();
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.Mock();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new MemberPathResolver(extractorMock.Object, null!, evaluatorMock.Object));

        Assert.Equal("columnResolver", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenEvaluatorIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.Mock();
        Mock<IColumnMappingResolver> columnResolverMock =
            ColumnMappingResolverTestDouble.Mock();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new MemberPathResolver(extractorMock.Object, columnResolverMock.Object, null!));

        Assert.Equal("evaluator", ex.ParamName);
    }

    [Fact]
    public void Resolve_WhenNodeIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.Mock();
        Mock<IColumnMappingResolver> columnResolverMock =
            ColumnMappingResolverTestDouble.Mock();
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.Mock();
        MemberPathResolver resolver = new(
            extractorMock.Object,
            columnResolverMock.Object,
            evaluatorMock.Object);

        PredicateBuildContext context = StubPredicateBuildContext.CreateContext();

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            resolver.Resolve(null!, context));
    }

    [Fact]
    public void Resolve_WhenContextIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.Mock();
        Mock<IColumnMappingResolver> columnResolverMock =
            ColumnMappingResolverTestDouble.Mock();
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.Mock();
        MemberPathResolver resolver = new(
            extractorMock.Object,
            columnResolverMock.Object,
            evaluatorMock.Object);

        MemberExpression node =
            StubMemberExpression.CreateMemberExpression(
                typeof(Establishment), nameof(Establishment.EstablishmentName));

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            resolver.Resolve(node, null!));
    }

    [Fact]
    public void Resolve_WhenExtractionSucceedsWithParameter_DelegatesToColumnResolver()
    {
        // arrange
        MemberExpression node =
            StubMemberExpression.CreateMemberExpression(
                typeof(Establishment), nameof(Establishment.EstablishmentName));

        ParameterExpression param =
            Expression.Parameter(typeof(Establishment), "e");
        IReadOnlyList<PropertyInfo> props =
            [typeof(Establishment).GetProperty(nameof(Establishment.EstablishmentName))!];

        PropertyChainResult chainResult = new(param, props, true);

        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockFor(node, chainResult);
        Mock<IColumnMappingResolver> columnResolverMock =
            ColumnMappingResolverTestDouble.MockForExactResolve(param, props);
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.Mock();

        PredicateBuildContext context =
            StubPredicateBuildContext.CreateContext();
        MemberPathResolver resolver = new(
            extractorMock.Object,
            columnResolverMock.Object,
            evaluatorMock.Object);

        // act
        resolver.Resolve(node, context);

        // assert
        extractorMock.VerifyAll();
        columnResolverMock.VerifyAll();
        Assert.Empty(context.GetParameters());
    }

    [Fact]
    public void Resolve_WhenExtractionFails_EvaluatesExpressionAddsParameterAndSetsSqlConstant()
    {
        // arrange
        MemberExpression node =
            StubMemberExpression.CreateMemberExpression(
                typeof(Establishment), nameof(Establishment.EstablishmentName));

        PropertyChainResult chainResult = new(null, [], false);

        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockFor(node, chainResult);
        Mock<IColumnMappingResolver> columnResolverMock =
            ColumnMappingResolverTestDouble.Mock();
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.MockFor(node, "Newcastle High School");

        PredicateBuildContext context =
            StubPredicateBuildContext.CreateContext();
        MemberPathResolver resolver = new(
            extractorMock.Object,
            columnResolverMock.Object,
            evaluatorMock.Object);

        // act
        resolver.Resolve(node, context);

        // assert
        extractorMock.VerifyAll();
        evaluatorMock.VerifyAll();

        IReadOnlyList<object?> parameters = context.GetParameters();
        Assert.Single(parameters);
        Assert.Equal("Newcastle High School", parameters[0]);

        SqlConstant constantNode = Assert.IsType<SqlConstant>(context.CurrentNode, exactMatch: false);
        Assert.Equal("Newcastle High School", constantNode.Value);
        Assert.Equal(0, constantNode.ParameterIndex);
    }

    [Fact]
    public void Resolve_WhenExtractionSucceedsButParameterIsNull_EvaluatesExpressionAndSetsSqlConstant()
    {
        // arrange
        MemberExpression node =
            StubMemberExpression.CreateMemberExpression(
                typeof(Establishment), nameof(Establishment.Urn));

        PropertyChainResult chainResult = new(null, [], true);

        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockFor(node, chainResult);
        Mock<IColumnMappingResolver> columnResolverMock =
            ColumnMappingResolverTestDouble.Mock();
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.MockFor(node, 108456);

        PredicateBuildContext context =
            StubPredicateBuildContext.CreateContext();
        MemberPathResolver resolver = new(
            extractorMock.Object,
            columnResolverMock.Object,
            evaluatorMock.Object);

        // act
        resolver.Resolve(node, context);

        // assert
        extractorMock.VerifyAll();
        evaluatorMock.VerifyAll();

        SqlConstant constantNode = Assert.IsType<SqlConstant>(context.CurrentNode, exactMatch: false);
        Assert.Equal(108456, constantNode.Value);
        Assert.Equal(0, constantNode.ParameterIndex);
    }

    public sealed class LocalAuthority
    {
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public sealed class Establishment
    {
        public int Urn { get; set; }
        public string EstablishmentName { get; set; } = string.Empty;
        public LocalAuthority LocalAuthority { get; set; } = new();
    }
}
