using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using DfE.Core.Libraries.QueryEngine.Projection;
using DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles;
using DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Builders;
using DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Stubs;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder;

public sealed class SqlQueryBuilderTests
{
    [Fact]
    public void Constructor_NullMetadata_ThrowsArgumentNullException()
    {
        // arrange
        AliasAllocator aliasAllocator = new();
        ProjectionBuilder projectionBuilder =
            new ProjectionBuilderTestBuilder()
                .WithAliasAllocator(aliasAllocator)
                .Build();

        PredicateBuilder predicateBuilder = new PredicateBuilderTestBuilder().Build();

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            new SqlQueryBuilder(null!, projectionBuilder, aliasAllocator, predicateBuilder));
    }

    [Fact]
    public void Constructor_NullProjectionBuilder_ThrowsArgumentNullException()
    {
        // arrange
        IEntityMetadataProvider metadata = EntityMetadataProviderTestDouble.CreateDefaultProvider();
        AliasAllocator aliasAllocator = new();
        PredicateBuilder predicateBuilder = new PredicateBuilderTestBuilder().Build();

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            new SqlQueryBuilder(metadata, null!, aliasAllocator, predicateBuilder));
    }

    [Fact]
    public void Constructor_NullAliasAllocator_ThrowsArgumentNullException()
    {
        // arrange
        IEntityMetadataProvider metadata = EntityMetadataProviderTestDouble.CreateDefaultProvider();
        ProjectionBuilder projectionBuilder =
            new ProjectionBuilderTestBuilder()
                .WithMetadata(metadata)
                .Build();

        PredicateBuilder predicateBuilder = new PredicateBuilderTestBuilder().Build();

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            new SqlQueryBuilder(metadata, projectionBuilder, null!, predicateBuilder));
    }

    [Fact]
    public void Constructor_NullPredicateBuilder_ThrowsArgumentNullException()
    {
        // arrange
        IEntityMetadataProvider metadata = EntityMetadataProviderTestDouble.CreateDefaultProvider();
        AliasAllocator aliasAllocator = new();
        ProjectionBuilder projectionBuilder =
            new ProjectionBuilderTestBuilder()
                .WithMetadata(metadata)
                .WithAliasAllocator(aliasAllocator)
                .Build();

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            new SqlQueryBuilder(metadata, projectionBuilder, aliasAllocator, null!));
    }

    [Fact]
    public void Build_WithSpecAndProjection_NullSpec_ThrowsArgumentNullException()
    {
        // arrange
        SqlQueryBuilder builder = new SqlQueryBuilderTestBuilder().Build();
        Expression<Func<StubProvider, StubProjection>> projection = p => new StubProjection
        {
            ProviderName = p.ProviderName
        };

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            builder.Build<StubProvider, StubProjection>(null!, projection));
    }

    [Fact]
    public void Build_WithSpecAndProjection_NullProjection_ThrowsArgumentNullException()
    {
        // arrange
        SqlQueryBuilder builder = new SqlQueryBuilderTestBuilder().Build();
        ISpecification<StubProvider> spec =
            new SpecificationBuilder<StubProvider>()
                .Where(p => p.ProviderName == "Test")
                .Build();

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            builder.Build<StubProvider, StubProjection>(spec, null!));
    }

    [Fact]
    public void Build_ProjectionOnly_NullProjection_ThrowsArgumentNullException()
    {
        // arrange
        SqlQueryBuilder builder = new SqlQueryBuilderTestBuilder().Build();

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            builder.Build<StubProvider, StubProjection>(null!));
    }

    [Fact]
    public void Build_SpecificationReturnsNullExpression_ThrowsInvalidOperationException()
    {
        // arrange
        SqlQueryBuilder builder = new SqlQueryBuilderTestBuilder().Build();
        ISpecification<StubProvider> nullExpressionSpec =
            new SpecificationBuilder<StubProvider>()
                .ReturningNullExpression()
                .Build();

        Expression<Func<StubProvider, StubProjection>> projection = p => new StubProjection
        {
            ProviderName = p.ProviderName
        };

        // act & assert
        Assert.Throws<InvalidOperationException>(() =>
            builder.Build(nullExpressionSpec, projection));
    }

    [Fact]
    public void Build_WithSpecAndProjection_ReturnsPlanWithSelectPredicateAndAliases()
    {
        // arrange
        AliasAllocator aliasAllocator = new();
        Mock<IMemberPathResolver> memberResolverMock = MemberPathResolverTestDouble.MockWithAction((_, _) => { });
        Mock<IExpressionEvaluator> evaluatorMock = ExpressionEvaluatorTestDouble.MockReturning("Alpha");
        Mock<ISqlOperatorMapper> operatorMapperMock = SqlOperatorMapperTestDouble.MockReturning("=");

        SqlQueryBuilder builder =
            new SqlQueryBuilderTestBuilder()
                .WithAliasAllocator(aliasAllocator)
                .WithMemberPathResolver(memberResolverMock.Object)
                .WithExpressionEvaluator(evaluatorMock.Object)
                .WithSqlOperatorMapper(operatorMapperMock.Object)
                .Build();

        ISpecification<StubProvider> spec =
            new SpecificationBuilder<StubProvider>()
                .Where(p => p.ProviderName == "Alpha")
                .Build();

        Expression<Func<StubProvider, StubProjection>> projection = p => new StubProjection
        {
            ProviderName = p.ProviderName
        };

        // act
        SqlQueryPlan plan = builder.Build(spec, projection);

        // assert
        Assert.NotNull(plan);
        Assert.NotNull(plan.Select);
        Assert.NotNull(plan.Predicate);
        Assert.Single(plan.Select.Projection.Columns);
        Assert.True(plan.Aliases.ContainsKey(typeof(StubProvider)));
        Assert.Equal("s", plan.Aliases[typeof(StubProvider)]);
    }

    [Fact]
    public void Build_WithSpec_BuildsPredicateAndPopulatesParameters()
    {
        // arrange
        const string filterValue = "North East Academy";

        Mock<IMemberPathResolver> memberResolverMock = MemberPathResolverTestDouble.MockWithAction((_, _) => { });
        Mock<IExpressionEvaluator> evaluatorMock = ExpressionEvaluatorTestDouble.MockReturning(filterValue);
        Mock<ISqlOperatorMapper> operatorMapperMock = SqlOperatorMapperTestDouble.MockReturning("=");

        SqlQueryBuilder builder =
            new SqlQueryBuilderTestBuilder()
                .WithMemberPathResolver(memberResolverMock.Object)
                .WithExpressionEvaluator(evaluatorMock.Object)
                .WithSqlOperatorMapper(operatorMapperMock.Object)
                .Build();

        ISpecification<StubProvider> spec =
            new SpecificationBuilder<StubProvider>()
                .Where(p => p.ProviderName == filterValue)
                .Build();

        Expression<Func<StubProvider, StubProjection>> projection = p => new StubProjection
        {
            ProviderName = p.ProviderName
        };

        // act
        SqlQueryPlan plan = builder.Build(spec, projection);

        // assert
        Assert.NotNull(plan.Predicate);
        Assert.NotEmpty(plan.Parameters);
        Assert.Contains(filterValue, plan.Parameters);
        operatorMapperMock.Verify(
            mapper => mapper.GetSqlOperator(It.IsAny<ExpressionType>()),
            Times.AtLeastOnce());
    }

    [Fact]
    public void Build_ProjectionOnly_ReturnsPlanWithoutPredicateAndNeverCallsPredicateCollaborators()
    {
        // arrange
        AliasAllocator aliasAllocator = new();
        Mock<IMemberPathResolver> memberResolverMock = MemberPathResolverTestDouble.Mock();
        Mock<IExpressionEvaluator> evaluatorMock = ExpressionEvaluatorTestDouble.Mock();
        Mock<ISqlOperatorMapper> operatorMapperMock = SqlOperatorMapperTestDouble.Mock();

        SqlQueryBuilder builder =
            new SqlQueryBuilderTestBuilder()
                .WithAliasAllocator(aliasAllocator)
                .WithMemberPathResolver(memberResolverMock.Object)
                .WithExpressionEvaluator(evaluatorMock.Object)
                .WithSqlOperatorMapper(operatorMapperMock.Object)
                .Build();

        Expression<Func<StubProvider, StubProjection>> projection = p => new StubProjection
        {
            ProviderName = p.ProviderName
        };

        // act
        SqlQueryPlan plan = builder.Build(projection);

        // assert
        Assert.NotNull(plan);
        Assert.NotNull(plan.Select);
        Assert.Null(plan.Predicate);
        Assert.Empty(plan.Parameters);
        Assert.True(plan.Aliases.ContainsKey(typeof(StubProvider)));
        Assert.Equal("s", plan.Aliases[typeof(StubProvider)]);
        memberResolverMock.Verify(
            resolver => resolver.Resolve(It.IsAny<MemberExpression>(), It.IsAny<PredicateBuildContext>()),
            Times.Never());
        evaluatorMock.Verify(
            evaluator => evaluator.Evaluate(It.IsAny<Expression>()),
            Times.Never());
        operatorMapperMock.Verify(
            mapper => mapper.GetSqlOperator(It.IsAny<ExpressionType>()),
            Times.Never());
    }

    [Fact]
    public void Build_MutatingAliasAllocatorAfterBuild_DoesNotMutateReturnedPlanSnapshot()
    {
        // arrange
        AliasAllocator aliasAllocator = new();
        SqlQueryBuilder firstBuilder = new SqlQueryBuilderTestBuilder()
            .WithAliasAllocator(aliasAllocator)
            .Build();

        Expression<Func<StubProvider, StubProjection>> projection = p => new StubProjection
        {
            ProviderName = p.ProviderName
        };

        SqlQueryPlan firstPlan = firstBuilder.Build(projection);
        int initialAliasCount = firstPlan.Aliases.Count;

        EntityMetadata secondaryMetadata =
            new EntityMetadataBuilder()
                .WithSchema("core")
                .WithTable("providers_secondary")
                .WithColumn(nameof(StubSecondaryEntity.Code), "code")
                .Build();

        IEntityMetadataProvider secondaryProvider =
            EntityMetadataProviderTestDouble.CreateFor(
                new Dictionary<Type, EntityMetadata>
                {
                    [typeof(StubSecondaryEntity)] = secondaryMetadata
                });

        SqlQueryBuilder secondBuilder =
            new SqlQueryBuilderTestBuilder()
                .WithMetadata(secondaryProvider)
                .WithAliasAllocator(aliasAllocator)
                .Build();

        // act
        _ = secondBuilder.Build<StubSecondaryEntity, StubSecondaryProjection>(
            s => new StubSecondaryProjection { Code = s.Code });

        // assert
        Assert.Equal(initialAliasCount, firstPlan.Aliases.Count);
        Assert.False(firstPlan.Aliases.ContainsKey(typeof(StubSecondaryEntity)));
        Assert.Equal("s", firstPlan.Aliases[typeof(StubProvider)]);
    }

    [Fact]
    public void Build_MultiColumnProjection_ReturnsAllProjectedColumns()
    {
        // arrange
        EntityMetadata providerMetadata =
            new EntityMetadataBuilder()
                .WithSchema("core")
                .WithTable("search_aggregate")
                .WithColumn(nameof(StubMultiColumnProvider.ProviderName), "provider_name")
                .WithColumn(nameof(StubMultiColumnProvider.Ukprn), "ukprn")
                .WithColumn(nameof(StubMultiColumnProvider.IsActive), "is_active")
                .Build();

        IEntityMetadataProvider metadata =
            EntityMetadataProviderTestDouble.CreateFor(
                new Dictionary<Type, EntityMetadata>
                {
                    [typeof(StubMultiColumnProvider)] = providerMetadata
                });

        SqlQueryBuilder builder =
            new SqlQueryBuilderTestBuilder()
                .WithMetadata(metadata)
                .Build();

        Expression<Func<StubMultiColumnProvider, StubMultiColumnProjection>> projection = p => new StubMultiColumnProjection
        {
            ProviderName = p.ProviderName,
            Ukprn = p.Ukprn,
            IsActive = p.IsActive
        };

        // act
        SqlQueryPlan plan = builder.Build(projection);

        // assert
        Assert.Equal(3, plan.Select.Projection.Columns.Count);
        Assert.All(plan.Select.Projection.Columns, Assert.NotNull);
    }
}
