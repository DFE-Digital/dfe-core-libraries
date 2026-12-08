using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;
using DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.TestDoubles;
using Moq;
using GiasEstablishment =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.TestDoubles.LinqSyntaxEmitterTestDouble.GiasEstablishment;
using GiasEstablishmentSummaryDto =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.TestDoubles.LinqSyntaxEmitterTestDouble.GiasEstablishmentSummaryDto;
using GiasLocalAuthority =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.TestDoubles.LinqSyntaxEmitterTestDouble.GiasLocalAuthority;
using GiasNodeStub =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.TestDoubles.LinqSyntaxEmitterTestDouble.GiasNodeStub;
using UnsupportedSqlNode =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.TestDoubles.LinqSyntaxEmitterTestDouble.UnsupportedSqlNode;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters;

public sealed class LinqSyntaxEmitterTests
{
    [Fact]
    public void Constructor_WhenNodeEmittersIsNull_ThrowsArgumentNullException()
    {
        // arrange
        IEnumerable<ISqlNodeEmitter>? nullEmitters = null;

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new LinqSyntaxEmitter(nullEmitters!));

        Assert.Equal("nodeEmitters", ex.ParamName);
    }

    [Fact]
    public void EmitPredicate_WhenPredicateIsNull_ThrowsArgumentNullException()
    {
        // arrange
        LinqSyntaxEmitter emitter = new([]);
        SqlPredicate? nullPredicate = null;

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                emitter.EmitPredicate<GiasEstablishment>(nullPredicate!));

        Assert.Equal("predicate", ex.ParamName);
    }

    [Fact]
    public void EmitPredicate_WhenNodeIsUnsupported_ThrowsNotSupportedException()
    {
        // arrange
        UnsupportedSqlNode unsupportedRoot = new() { Info = "RAW_SQL" };
        SqlPredicate predicate =
            LinqSyntaxEmitterTestDouble
                .CreatePredicate(unsupportedRoot);

        Mock<ISqlNodeEmitter> emitterMock =
            LinqSyntaxEmitterTestDouble
                .CreateNodeEmitterMock(
                    canEmitPredicate: _ => false);

        LinqSyntaxEmitter emitter = new([emitterMock.Object]);

        // act/assert
        NotSupportedException ex =
            Assert.Throws<NotSupportedException>(() =>
                emitter.EmitPredicate<GiasEstablishment>(predicate));

        Assert.Contains(nameof(UnsupportedSqlNode), ex.Message);
    }

    [Fact]
    public void EmitPredicate_ValidNode_CompilesAndEvaluatesPredicateAgainstEntity()
    {
        // arrange
        GiasNodeStub rootNode = new() { Label = "Urn > 100000" };
        SqlPredicate predicate =
            LinqSyntaxEmitterTestDouble
                .CreatePredicate(rootNode);

        Mock<ISqlNodeEmitter> emitterMock =
            LinqSyntaxEmitterTestDouble.CreateNodeEmitterMock(
                canEmitPredicate: node => node is GiasNodeStub,
                emitHandler: (node, context) =>
                {
                    MemberExpression urnAccess =
                        Expression.Property(
                            context.Parameter,
                            nameof(GiasEstablishment.Urn));

                    return Expression.GreaterThan(urnAccess, Expression.Constant(100000));
                });

        LinqSyntaxEmitter emitter = new([emitterMock.Object]);

        // act
        Expression<Func<GiasEstablishment, bool>> lambda =
            emitter.EmitPredicate<GiasEstablishment>(predicate);

        Func<GiasEstablishment, bool> compiled = lambda.Compile();

        // assert
        Assert.True(compiled(new GiasEstablishment { Urn = 108456, EstablishmentName = "Gosforth Academy" }));
        Assert.False(compiled(new GiasEstablishment { Urn = 90001, EstablishmentName = "Small School" }));
    }

    [Fact]
    public void EmitProjection_WhenProjectionIsNull_ThrowsArgumentNullException()
    {
        // arrange
        LinqSyntaxEmitter emitter = new([]);
        SqlProjection? nullProjection = null;

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                emitter.EmitProjection<GiasEstablishment, GiasEstablishmentSummaryDto>(nullProjection!));

        Assert.Equal("projection", ex.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void EmitProjection_WhenProjectedNameIsNullOrWhitespace_ThrowsInvalidOperationException(
        string? projectedName)
    {
        // arrange
        SqlColumn column =
            LinqSyntaxEmitterTestDouble.CreateColumn(
                propertyPath: nameof(GiasEstablishment.Urn),
                projectedName: projectedName);
        SqlProjection projection =
            LinqSyntaxEmitterTestDouble.CreateProjection(column);
        LinqSyntaxEmitter emitter = new([]);

        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                emitter.EmitProjection<GiasEstablishment, GiasEstablishmentSummaryDto>(projection));

        Assert.Contains("projected name cannot be null or whitespace", ex.Message);
    }

    [Fact]
    public void EmitProjection_WhenTargetPropertyDoesNotExist_ThrowsInvalidOperationException()
    {
        // arrange
        SqlColumn column = LinqSyntaxEmitterTestDouble.CreateColumn(
            propertyPath: nameof(GiasEstablishment.Urn),
            projectedName: "MissingDtoProperty");
        SqlProjection projection =
            LinqSyntaxEmitterTestDouble.CreateProjection(column);
        LinqSyntaxEmitter emitter = new([]);

        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                emitter.EmitProjection<GiasEstablishment, GiasEstablishmentSummaryDto>(projection));

        Assert.Contains("MissingDtoProperty", ex.Message);
        Assert.Contains("Projection target property not found", ex.Message);
    }

    [Fact]
    public void EmitProjection_ValidColumnsIncludingNestedPath_ProjectsDtoMembers()
    {
        // arrange
        SqlColumn urnColumn = LinqSyntaxEmitterTestDouble.CreateColumn(
            propertyPath: nameof(GiasEstablishment.Urn),
            projectedName: nameof(GiasEstablishmentSummaryDto.SchoolUrn));
        SqlColumn nameColumn = LinqSyntaxEmitterTestDouble.CreateColumn(
            propertyPath: nameof(GiasEstablishment.EstablishmentName),
            projectedName: nameof(GiasEstablishmentSummaryDto.SchoolName));
        SqlColumn authorityNameColumn = LinqSyntaxEmitterTestDouble.CreateColumn(
            propertyPath: $"{nameof(GiasEstablishment.LocalAuthority)}.{nameof(GiasLocalAuthority.Name)}",
            projectedName: nameof(GiasEstablishmentSummaryDto.AuthorityName));

        SqlProjection projection =
            LinqSyntaxEmitterTestDouble.CreateProjection(
                urnColumn,
                nameColumn,
                authorityNameColumn);

        LinqSyntaxEmitter emitter = new([]);
        GiasEstablishment source = new()
        {
            Urn = 108456,
            EstablishmentName = "Gosforth Academy",
            LocalAuthority = new GiasLocalAuthority { Code = 391, Name = "Newcastle upon Tyne" }
        };

        // act
        Expression<Func<GiasEstablishment, GiasEstablishmentSummaryDto>> projectionLambda =
            emitter.EmitProjection<GiasEstablishment, GiasEstablishmentSummaryDto>(projection);
        GiasEstablishmentSummaryDto projected = projectionLambda.Compile()(source);

        // assert
        Assert.Equal(108456, projected.SchoolUrn);
        Assert.Equal("Gosforth Academy", projected.SchoolName);
        Assert.Equal("Newcastle upon Tyne", projected.AuthorityName);
    }

    [Fact]
    public void EmitQuery_WithPredicate_WhenSourceIsNull_ThrowsArgumentNullException()
    {
        // arrange
        IQueryable<GiasEstablishment>? nullSource = null;
        SqlPredicate predicate = LinqSyntaxEmitterTestDouble.CreatePredicate();
        SqlProjection projection = LinqSyntaxEmitterTestDouble.CreateProjection();
        LinqSyntaxEmitter emitter = new([]);

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                emitter.EmitQuery<GiasEstablishment, GiasEstablishmentSummaryDto>(
                    nullSource!,
                    predicate,
                    projection));

        Assert.Equal("source", ex.ParamName);
    }

    [Fact]
    public void EmitQuery_WithPredicate_WhenPredicateIsNull_ThrowsArgumentNullException()
    {
        // arrange
        IQueryable<GiasEstablishment> source = new List<GiasEstablishment>().AsQueryable();
        SqlPredicate? nullPredicate = null;
        SqlProjection projection = LinqSyntaxEmitterTestDouble.CreateProjection();
        LinqSyntaxEmitter emitter = new([]);

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            emitter.EmitQuery<GiasEstablishment, GiasEstablishmentSummaryDto>(
                source,
                nullPredicate!,
                projection));

        Assert.Equal("predicate", ex.ParamName);
    }

    [Fact]
    public void EmitQuery_WithPredicate_WhenProjectionIsNull_ThrowsArgumentNullException()
    {
        // arrange
        IQueryable<GiasEstablishment> source = new List<GiasEstablishment>().AsQueryable();
        SqlPredicate predicate = LinqSyntaxEmitterTestDouble.CreatePredicate();
        SqlProjection? nullProjection = null;
        LinqSyntaxEmitter emitter = new([]);

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                emitter.EmitQuery<GiasEstablishment, GiasEstablishmentSummaryDto>(
                    source,
                    predicate,
                    nullProjection!));

        Assert.Equal("projection", ex.ParamName);
    }

    [Fact]
    public void EmitQuery_WithPredicate_FiltersAndProjectsMatchingEstablishments()
    {
        // arrange
        List<GiasEstablishment> establishments =
        [
            new()
            {
                Urn = 108456,
                EstablishmentName = "Gosforth Academy",
                LocalAuthority = new GiasLocalAuthority { Code = 391, Name = "Newcastle upon Tyne" }
            },
            new()
            {
                Urn = 136892,
                EstablishmentName = "Studio West",
                LocalAuthority = new GiasLocalAuthority { Code = 391, Name = "Newcastle upon Tyne" }
            },
            new()
            {
                Urn = 50001,
                EstablishmentName = "Filtered Out School",
                LocalAuthority = new GiasLocalAuthority { Code = 391, Name = "Newcastle upon Tyne" }
            }
        ];
        IQueryable<GiasEstablishment> source = establishments.AsQueryable();

        SqlPredicate predicate =
            LinqSyntaxEmitterTestDouble.CreatePredicate(
                new GiasNodeStub { Label = "Urn > 100000" });
        SqlProjection projection =
            LinqSyntaxEmitterTestDouble.CreateProjection(
                LinqSyntaxEmitterTestDouble.CreateColumn(
                    nameof(GiasEstablishment.Urn),
                    nameof(GiasEstablishmentSummaryDto.SchoolUrn)),
                LinqSyntaxEmitterTestDouble.CreateColumn(
                    nameof(GiasEstablishment.EstablishmentName),
                    nameof(GiasEstablishmentSummaryDto.SchoolName)),
                LinqSyntaxEmitterTestDouble.CreateColumn(
                    $"{nameof(GiasEstablishment.LocalAuthority)}.{nameof(GiasLocalAuthority.Name)}",
                    nameof(GiasEstablishmentSummaryDto.AuthorityName)));

        Mock<ISqlNodeEmitter> emitterMock =
            LinqSyntaxEmitterTestDouble
                .CreateNodeEmitterMock(
                    canEmitPredicate: node => node is GiasNodeStub,
                    emitHandler: (_, context) =>
                    {
                        MemberExpression urnAccess = Expression.Property(
                            context.Parameter,
                            nameof(GiasEstablishment.Urn));
                        return Expression.GreaterThan(urnAccess, Expression.Constant(100000));
                    });

        LinqSyntaxEmitter emitter = new([emitterMock.Object]);

        // act
        IQueryable<GiasEstablishmentSummaryDto> resultQuery =
            emitter.EmitQuery<GiasEstablishment, GiasEstablishmentSummaryDto>(
                source,
                predicate,
                projection);

        List<GiasEstablishmentSummaryDto> results = [.. resultQuery];

        // assert
        Assert.Equal(2, results.Count);
        Assert.Contains(results, dto => dto.SchoolUrn == 108456 && dto.SchoolName == "Gosforth Academy");
        Assert.Contains(results, dto => dto.SchoolUrn == 136892 && dto.SchoolName == "Studio West");
        Assert.DoesNotContain(results, dto => dto.SchoolUrn == 50001);
    }

    [Fact]
    public void EmitQuery_ProjectionOnly_WhenSourceIsNull_ThrowsArgumentNullException()
    {
        // arrange
        IQueryable<GiasEstablishment>? nullSource = null;
        SqlProjection projection = LinqSyntaxEmitterTestDouble.CreateProjection();
        LinqSyntaxEmitter emitter = new([]);

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                emitter.EmitQuery<GiasEstablishment, GiasEstablishmentSummaryDto>(
                    nullSource!,
                    projection));

        Assert.Equal("source", ex.ParamName);
    }

    [Fact]
    public void EmitQuery_ProjectionOnly_WhenProjectionIsNull_ThrowsArgumentNullException()
    {
        // arrange
        IQueryable<GiasEstablishment> source = new List<GiasEstablishment>().AsQueryable();
        SqlProjection? nullProjection = null;
        LinqSyntaxEmitter emitter = new([]);

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                emitter.EmitQuery<GiasEstablishment, GiasEstablishmentSummaryDto>(
                    source,
                    nullProjection!));

        Assert.Equal("projection", ex.ParamName);
    }

    [Fact]
    public void EmitQuery_ProjectionOnly_ProjectsAllSourceEntitiesWithoutFiltering()
    {
        // arrange
        List<GiasEstablishment> establishments =
        [
            new()
            {
                Urn = 108456,
                EstablishmentName = "Gosforth Academy",
                LocalAuthority = new GiasLocalAuthority { Code = 391, Name = "Newcastle upon Tyne" }
            },
            new()
            {
                Urn = 50001,
                EstablishmentName = "Early Years Centre",
                LocalAuthority = new GiasLocalAuthority { Code = 391, Name = "Newcastle upon Tyne" }
            }
        ];
        IQueryable<GiasEstablishment> source = establishments.AsQueryable();

        SqlProjection projection =
            LinqSyntaxEmitterTestDouble.CreateProjection(
                LinqSyntaxEmitterTestDouble.CreateColumn(
                    nameof(GiasEstablishment.Urn),
                    nameof(GiasEstablishmentSummaryDto.SchoolUrn)),
                LinqSyntaxEmitterTestDouble.CreateColumn(
                    nameof(GiasEstablishment.EstablishmentName),
                    nameof(GiasEstablishmentSummaryDto.SchoolName)));

        LinqSyntaxEmitter emitter = new([]);

        // act
        IQueryable<GiasEstablishmentSummaryDto> resultQuery =
            emitter.EmitQuery<GiasEstablishment, GiasEstablishmentSummaryDto>(
                source,
                projection);

        List<GiasEstablishmentSummaryDto> results = [.. resultQuery];

        // assert
        Assert.Equal(2, results.Count);
        Assert.Equal(108456, results[0].SchoolUrn);
        Assert.Equal(50001, results[1].SchoolUrn);
    }
}
