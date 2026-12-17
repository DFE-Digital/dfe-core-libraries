using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;
using DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.TestDouble;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate;

public sealed class PredicateBuilderTests
{
    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public string Urn { get; set; } = string.Empty;
    }

    private static PredicateBuilder CreateBuilder(
        out MethodCallStrategyRegistry methodRegistry,
        out Mock<IMemberPathResolver> memberResolverMock,
        out Mock<IExpressionEvaluator> evaluatorMock,
        out Mock<ISqlOperatorMapper> operatorMapperMock)
    {
        methodRegistry = new MethodCallStrategyRegistry([]);
        memberResolverMock = MemberPathResolverTestDouble.Mock();
        evaluatorMock = ExpressionEvaluatorTestDouble.Mock();
        operatorMapperMock = SqlOperatorMapperTestDouble.Mock();

        return new PredicateBuilder(
            methodRegistry,
            memberResolverMock.Object,
            evaluatorMock.Object,
            operatorMapperMock.Object);
    }

    [Fact]
    public void Constructor_WhenMethodRegistryIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IMemberPathResolver> memberResolverMock =
            MemberPathResolverTestDouble.Mock();
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.Mock();
        Mock<ISqlOperatorMapper> operatorMapperMock =
            SqlOperatorMapperTestDouble.Mock();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            new PredicateBuilder(
                null!,
                memberResolverMock.Object,
                evaluatorMock.Object,
                operatorMapperMock.Object));

        Assert.Equal("methodRegistry", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenMemberResolverIsNull_ThrowsArgumentNullException()
    {
        // arrange
        MethodCallStrategyRegistry methodRegistry = new([]);
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.Mock();
        Mock<ISqlOperatorMapper> operatorMapperMock =
            SqlOperatorMapperTestDouble.Mock();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new PredicateBuilder(
                    methodRegistry,
                    null!,
                    evaluatorMock.Object,
                    operatorMapperMock.Object));

        Assert.Equal("memberResolver", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenEvaluatorIsNull_ThrowsArgumentNullException()
    {
        // arrange
        MethodCallStrategyRegistry methodRegistry = new([]);
        Mock<IMemberPathResolver> memberResolverMock =
            MemberPathResolverTestDouble.Mock();
        Mock<ISqlOperatorMapper> operatorMapperMock =
            SqlOperatorMapperTestDouble.Mock();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new PredicateBuilder(
                    methodRegistry,
                    memberResolverMock.Object,
                    null!,
                    operatorMapperMock.Object));

        Assert.Equal("evaluator", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenOperatorMapperIsNull_ThrowsArgumentNullException()
    {
        // arrange
        MethodCallStrategyRegistry methodRegistry = new([]);
        Mock<IMemberPathResolver> memberResolverMock =
            MemberPathResolverTestDouble.Mock();
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.Mock();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new PredicateBuilder(
                    methodRegistry,
                    memberResolverMock.Object,
                    evaluatorMock.Object,
                    null!));

        Assert.Equal("operatorMapper", ex.ParamName);
    }

    [Fact]
    public void Build_WhenBodyIsNull_ThrowsArgumentNullException()
    {
        // arrange
        PredicateBuilder builder =
            CreateBuilder(out _, out _, out _, out _);
        AliasAllocator allocator = new();
        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.Mock();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                builder.Build(null!, allocator, metadataMock.Object));

        Assert.Equal("body", ex.ParamName);
    }

    [Fact]
    public void Build_WhenAllocatorIsNull_ThrowsArgumentNullException()
    {
        // arrange
        PredicateBuilder builder =
            CreateBuilder(out _, out _, out _, out _);
        ConstantExpression body =
            Expression.Constant("100000");
        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.Mock();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                builder.Build(body, null!, metadataMock.Object));

        Assert.Equal("allocator", ex.ParamName);
    }

    [Fact]
    public void Build_WhenMetadataIsNull_ThrowsArgumentNullException()
    {
        // arrange
        PredicateBuilder builder =
            CreateBuilder(out _, out _, out _, out _);
        ConstantExpression body =
            Expression.Constant("100000");
        AliasAllocator allocator = new();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                builder.Build(body, allocator, null!));

        Assert.Equal("metadata", ex.ParamName);
    }

    [Fact]
    public void Build_ConstantExpression_AddsParameterAndReturnsSqlConstantPredicate()
    {
        // arrange
        PredicateBuilder builder =
            CreateBuilder(
                out _,
                out Mock<IMemberPathResolver> memberResolverMock,
                out Mock<IExpressionEvaluator> evaluatorMock,
                out Mock<ISqlOperatorMapper> operatorMapperMock);

        AliasAllocator allocator = new();
        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.Mock();
        ConstantExpression body =
            Expression.Constant("123456");

        // act
        PredicateBuildResult result =
            builder.Build(body, allocator, metadataMock.Object);

        // assert
        SqlConstant constantNode =
            Assert.IsType<SqlConstant>(result.Predicate.Root, exactMatch: false);
        Assert.Equal("123456", constantNode.Value);
        Assert.Equal(0, constantNode.ParameterIndex);
        Assert.Single(result.Parameters);
        Assert.Equal("123456", result.Parameters[0]);
        Assert.Empty(result.Joins);

        memberResolverMock.VerifyAll();
        evaluatorMock.VerifyAll();
        operatorMapperMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Build_MemberEqualToConstant_ResolvesMemberMapsOperatorAndBuildsSqlBinary()
    {
        // arrange
        ParameterExpression entityParam =
            Expression.Parameter(typeof(Establishment), "e");
        MemberExpression memberNode =
            Expression.Property(entityParam, nameof(Establishment.Urn));
        ConstantExpression constantNode =
            Expression.Constant("100000");
        BinaryExpression body =
            Expression.Equal(memberNode, constantNode);

        SqlNode resolvedColumnNode = new SqlConstant("e.Urn", -1);
        Mock<IMemberPathResolver> memberResolverMock =
            MemberPathResolverTestDouble
                .MockForResolve(nameof(Establishment.Urn), resolvedColumnNode);
        Mock<IExpressionEvaluator> evaluatorMock =
            ExpressionEvaluatorTestDouble.Mock();
        Mock<ISqlOperatorMapper> operatorMapperMock =
            SqlOperatorMapperTestDouble
                .MockForOperator(ExpressionType.Equal, "=");

        MethodCallStrategyRegistry methodRegistry = new([]);
        PredicateBuilder builder = new(
            methodRegistry,
            memberResolverMock.Object,
            evaluatorMock.Object,
            operatorMapperMock.Object);

        AliasAllocator allocator = new();
        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.Mock();

        // act
        PredicateBuildResult result =
            builder.Build(body, allocator, metadataMock.Object);

        // assert
        SqlBinary binaryNode =
            Assert.IsType<SqlBinary>(result.Predicate.Root, exactMatch: false);
        Assert.Same(resolvedColumnNode, binaryNode.Left);
        Assert.Equal("=", binaryNode.Operator);
        SqlConstant rightConstant =
            Assert.IsType<SqlConstant>(binaryNode.Right, exactMatch: false);
        Assert.Equal("100000", rightConstant.Value);
        Assert.Equal(0, rightConstant.ParameterIndex);
        Assert.Single(result.Parameters);
        Assert.Equal("100000", result.Parameters[0]);

        memberResolverMock.VerifyAll();
        evaluatorMock.VerifyAll();
        operatorMapperMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Build_WhenExpressionDoesNotSetCurrentNode_ThrowsInvalidOperationException()
    {
        // arrange
        PredicateBuilder builder =
            CreateBuilder(
                out _,
                out Mock<IMemberPathResolver> memberResolverMock,
                out Mock<IExpressionEvaluator> evaluatorMock,
                out Mock<ISqlOperatorMapper> operatorMapperMock);

        ParameterExpression body =
            Expression.Parameter(typeof(Establishment), "e");
        AliasAllocator allocator = new();
        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.Mock();

        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                builder.Build(body, allocator, metadataMock.Object));

        Assert.Equal("Predicate not built.", ex.Message);
        memberResolverMock.VerifyAll();
        evaluatorMock.VerifyAll();
        operatorMapperMock.VerifyAll();
        metadataMock.VerifyAll();
    }
}
