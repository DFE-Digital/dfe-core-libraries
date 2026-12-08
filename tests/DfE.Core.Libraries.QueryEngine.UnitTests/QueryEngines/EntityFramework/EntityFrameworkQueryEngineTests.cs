using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.QueryEngines.EntityFramework;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters;
using DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles;
using Moq;
using Establishment =
    DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles.EntityFrameworkQueryEngineTestDouble.Establishment;
using EstablishmentSummaryDto =
    DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles.EntityFrameworkQueryEngineTestDouble.EstablishmentSummaryDto;
using GiasDbContext =
    DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles.EntityFrameworkQueryEngineTestDouble.EmptyDbContext;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework;

public sealed class EntityFrameworkQueryEngineTests
{
    [Fact]
    public void Constructor_WhenSqlQueryBuilderIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMock();
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMock();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            new EntityFrameworkQueryEngine<GiasDbContext>(
                null!,
                sourceProviderMock.Object,
                emitterMock.Object));

        Assert.Equal("sqlQueryBuilder", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenSourceProviderIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<ISqlQueryBuilder> builderMock = SqlQueryBuilderTestDouble.Mock();
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMock();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            new EntityFrameworkQueryEngine<GiasDbContext>(
                builderMock.Object,
                null!,
                emitterMock.Object));

        Assert.Equal("sourceProvider", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenLinqSyntaxEmitterIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<ISqlQueryBuilder> builderMock = SqlQueryBuilderTestDouble.Mock();
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMock();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            new EntityFrameworkQueryEngine<GiasDbContext>(
                builderMock.Object,
                sourceProviderMock.Object,
                null!));

        Assert.Equal("linqSyntaxEmitter", ex.ParamName);
    }

    [Fact]
    public void BuildQuery_WithSpec_WhenSpecIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<ISqlQueryBuilder> builderMock = SqlQueryBuilderTestDouble.Mock();
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMock();
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMock();

        EntityFrameworkQueryEngine<GiasDbContext> engine =
            new(builderMock.Object, sourceProviderMock.Object, emitterMock.Object);

        Expression<Func<Establishment, EstablishmentSummaryDto>> projection =
            CreateProjection();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            engine.BuildQuery<Establishment, EstablishmentSummaryDto>(null!, projection));

        Assert.Equal("spec", ex.ParamName);
    }

    [Fact]
    public void BuildQuery_WithSpec_WhenProjectionIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<ISqlQueryBuilder> builderMock = SqlQueryBuilderTestDouble.Mock();
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMock();
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMock();

        EntityFrameworkQueryEngine<GiasDbContext> engine =
            new(builderMock.Object, sourceProviderMock.Object, emitterMock.Object);

        ISpecification<Establishment> spec =
            EntityFrameworkQueryEngineTestDouble.CreateSpecification();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            engine.BuildQuery<Establishment, EstablishmentSummaryDto>(spec, null!));

        Assert.Equal("projection", ex.ParamName);
    }

    [Fact]
    public void BuildQuery_ProjectionOnly_WhenProjectionIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<ISqlQueryBuilder> builderMock = SqlQueryBuilderTestDouble.Mock();
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMock();
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMock();

        EntityFrameworkQueryEngine<GiasDbContext> engine =
            new(builderMock.Object, sourceProviderMock.Object, emitterMock.Object);

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            engine.BuildQuery<Establishment, EstablishmentSummaryDto>(null!));

        Assert.Equal("projection", ex.ParamName);
    }

    [Fact]
    public void BuildQuery_WithSpec_WhenPlanPredicateIsNull_ThrowsInvalidOperationException()
    {
        // arrange
        ISpecification<Establishment> spec = EntityFrameworkQueryEngineTestDouble.CreateSpecification();
        Expression<Func<Establishment, EstablishmentSummaryDto>> projection = CreateProjection();
        SqlQueryPlan planWithoutPredicate = SqlQueryBuilderTestDouble.CreatePlan(predicate: null);

        Mock<ISqlQueryBuilder> builderMock =
            SqlQueryBuilderTestDouble.MockForBuildWithSpec(spec, projection, planWithoutPredicate);
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMock();
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMock();

        EntityFrameworkQueryEngine<GiasDbContext> engine =
            new(builderMock.Object, sourceProviderMock.Object, emitterMock.Object);

        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                engine.BuildQuery<Establishment, EstablishmentSummaryDto>(spec, projection));

        Assert.Contains("SqlQueryBuilder produced a null predicate", ex.Message);
        Assert.Contains(spec.GetType().Name, ex.Message);
        builderMock.VerifyAll();
    }

    [Fact]
    public void BuildQuery_WithSpec_WhenSourceIsNotTypedQueryable_ThrowsInvalidOperationException()
    {
        // arrange
        ISpecification<Establishment> spec = EntityFrameworkQueryEngineTestDouble.CreateSpecification();
        Expression<Func<Establishment, EstablishmentSummaryDto>> projection = CreateProjection();
        SqlPredicate predicateNode = SqlQueryBuilderTestDouble.CreatePredicate();
        SqlQueryPlan plan = SqlQueryBuilderTestDouble.CreatePlan(predicate: predicateNode);
        IQueryable nonTypedSource = new EntityFrameworkQueryEngineTestDouble.NonGenericQueryable();

        Mock<ISqlQueryBuilder> builderMock =
            SqlQueryBuilderTestDouble.MockForBuildWithSpec(spec, projection, plan);
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMockFor<Establishment>(nonTypedSource);
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMock();

        EntityFrameworkQueryEngine<GiasDbContext> engine =
            new(builderMock.Object, sourceProviderMock.Object, emitterMock.Object);

        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                engine.BuildQuery<Establishment, EstablishmentSummaryDto>(spec, projection));

        Assert.Contains(nameof(Establishment), ex.Message);
        Assert.Contains(nonTypedSource.GetType().Name, ex.Message);
        builderMock.VerifyAll();
        sourceProviderMock.VerifyAll();
    }

    [Fact]
    public void BuildQuery_WithSpec_ValidPlanAndSource_EmitsQueryWithPredicateAndProjection()
    {
        // arrange
        Establishment gosforth = new() { Urn = 108456, EstablishmentName = "Gosforth Academy" };
        IQueryable<Establishment> typedSource = new List<Establishment> { gosforth }.AsQueryable();
        IQueryable source = typedSource;

        ISpecification<Establishment> spec = EntityFrameworkQueryEngineTestDouble.CreateSpecification();
        Expression<Func<Establishment, EstablishmentSummaryDto>> projection = CreateProjection();
        SqlProjection sqlProjection = new([]);
        SqlSelect select = SqlQueryBuilderTestDouble.CreateSelect(sqlProjection);
        SqlPredicate predicateNode = SqlQueryBuilderTestDouble.CreatePredicate();
        SqlQueryPlan plan = SqlQueryBuilderTestDouble.CreatePlan(select: select, predicate: predicateNode);

        IQueryable<EstablishmentSummaryDto> expectedQuery =
            new List<EstablishmentSummaryDto>
            {
                new() { SchoolUrn = 108456, SchoolName = "Gosforth Academy" }
            }
            .AsQueryable();

        Mock<ISqlQueryBuilder> builderMock =
            SqlQueryBuilderTestDouble.MockForBuildWithSpec(spec, projection, plan);
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMockFor<Establishment>(source);
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMockForQueryWithPredicate(
                typedSource,
                predicateNode,
                sqlProjection,
                expectedQuery);

        EntityFrameworkQueryEngine<GiasDbContext> engine =
            new(builderMock.Object, sourceProviderMock.Object, emitterMock.Object);

        // act
        IQueryable actualResult =
            engine.BuildQuery<Establishment, EstablishmentSummaryDto>(spec, projection);

        // assert
        Assert.Same(expectedQuery, actualResult);
        builderMock.VerifyAll();
        sourceProviderMock.VerifyAll();
        emitterMock.VerifyAll();
    }

    [Fact]
    public void BuildQuery_ProjectionOnly_WhenSourceIsNotTypedQueryable_ThrowsInvalidOperationException()
    {
        // arrange
        Expression<Func<Establishment, EstablishmentSummaryDto>> projection = CreateProjection();
        SqlQueryPlan plan = SqlQueryBuilderTestDouble.CreatePlan(predicate: null);
        IQueryable nonTypedSource = new EntityFrameworkQueryEngineTestDouble.NonGenericQueryable();

        Mock<ISqlQueryBuilder> builderMock =
            SqlQueryBuilderTestDouble.MockForBuildProjectionOnly(projection, plan);
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMockFor<Establishment>(nonTypedSource);
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMock();

        EntityFrameworkQueryEngine<GiasDbContext> engine =
            new(builderMock.Object, sourceProviderMock.Object, emitterMock.Object);

        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                engine.BuildQuery<Establishment, EstablishmentSummaryDto>(projection));

        Assert.Contains(nameof(Establishment), ex.Message);
        Assert.Contains(nonTypedSource.GetType().Name, ex.Message);
        builderMock.VerifyAll();
        sourceProviderMock.VerifyAll();
    }

    [Fact]
    public void BuildQuery_ProjectionOnly_ValidPlanAndSource_EmitsQueryWithProjection()
    {
        // arrange
        Establishment studioWest = new() { Urn = 136892, EstablishmentName = "Studio West" };
        IQueryable<Establishment> typedSource = new List<Establishment> { studioWest }.AsQueryable();
        IQueryable source = typedSource;

        Expression<Func<Establishment, EstablishmentSummaryDto>> projection = CreateProjection();
        SqlProjection sqlProjection = new([]);
        SqlSelect select = SqlQueryBuilderTestDouble.CreateSelect(sqlProjection);
        SqlQueryPlan plan = SqlQueryBuilderTestDouble.CreatePlan(select: select, predicate: null);

        IQueryable<EstablishmentSummaryDto> expectedQuery =
            new List<EstablishmentSummaryDto>
            {
                new() { SchoolUrn = 136892, SchoolName = "Studio West" }
            }
            .AsQueryable();

        Mock<ISqlQueryBuilder> builderMock =
            SqlQueryBuilderTestDouble.MockForBuildProjectionOnly(projection, plan);
        Mock<IQuerySourceProvider<IQueryable>> sourceProviderMock =
            EntityFrameworkQueryEngineTestDouble.CreateSourceProviderMockFor<Establishment>(source);
        Mock<ILinqSyntaxEmitter> emitterMock =
            EntityFrameworkQueryEngineTestDouble.CreateSyntaxEmitterMockForProjectionOnly(
                typedSource,
                sqlProjection,
                expectedQuery);

        EntityFrameworkQueryEngine<GiasDbContext> engine =
            new(builderMock.Object, sourceProviderMock.Object, emitterMock.Object);

        // act
        IQueryable actualResult =
            engine.BuildQuery<Establishment, EstablishmentSummaryDto>(projection);

        // assert
        Assert.Same(expectedQuery, actualResult);
        builderMock.VerifyAll();
        sourceProviderMock.VerifyAll();
        emitterMock.VerifyAll();
    }

    private static Expression<Func<Establishment, EstablishmentSummaryDto>> CreateProjection()
    {
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        return Expression.Lambda<Func<Establishment, EstablishmentSummaryDto>>(
            Expression.New(typeof(EstablishmentSummaryDto)),
            param);
    }
}
