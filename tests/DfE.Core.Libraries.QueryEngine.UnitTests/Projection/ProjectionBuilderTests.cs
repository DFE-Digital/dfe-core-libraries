using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Projection;
using DfE.Core.Libraries.QueryEngine.Projection.Model;
using DfE.Core.Libraries.QueryEngine.Projection.Resolvers;
using DfE.Core.Libraries.QueryEngine.UnitTests.Projection.TestDoubles;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Projection;

public sealed class ProjectionBuilderTests
{
    [Fact]
    public void Constructor_WhenColumnResolverIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        AliasAllocator allocator = new();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            new ProjectionBuilder(null!, metadataMock.Object, allocator));

        Assert.Equal("columnResolver", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenMetadataIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IColumnResolver> columnResolverMock = ColumnResolverTestDouble.Mock();
        AliasAllocator allocator = new();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            new ProjectionBuilder(columnResolverMock.Object, null!, allocator));

        Assert.Equal("metadata", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenAllocatorIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IColumnResolver> columnResolverMock = ColumnResolverTestDouble.Mock();
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            new ProjectionBuilder(columnResolverMock.Object, metadataMock.Object, null!));

        Assert.Equal("allocator", ex.ParamName);
    }

    [Fact]
    public void Build_WhenProjectionIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IColumnResolver> columnResolverMock = ColumnResolverTestDouble.Mock();
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        AliasAllocator allocator = new();
        ProjectionBuilder builder = new(columnResolverMock.Object, metadataMock.Object, allocator);

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            builder.Build(null!));

        Assert.Equal("projection", ex.ParamName);
    }

    [Fact]
    public void Build_SingleMemberProjection_BuildsSqlProjectionWithExpectedColumn()
    {
        // arrange
        AliasAllocator allocator = new();
        string alias = allocator.GetOrCreate(typeof(Establishment));

        TableColumn resolvedColumn = new(
            EntityType: typeof(Establishment),
            Column: "EstablishmentName",
            Alias: alias,
            PropertyPath: nameof(Establishment.EstablishmentName),
            ProjectedName: nameof(Establishment.EstablishmentName));

        EntityMetadata establishmentMeta = new()
        {
            ClrType = typeof(Establishment),
            Schema = "gias",
            Table = "Establishments"
        };

        Mock<IColumnResolver> columnResolverMock =
            ColumnResolverTestDouble.MockForResolve(allocator, resolvedColumn);
        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.MockForGet(typeof(Establishment), establishmentMeta);

        ProjectionBuilder builder =
            new(columnResolverMock.Object, metadataMock.Object, allocator);

        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression memberAccess = Expression.Property(param, nameof(Establishment.EstablishmentName));
        Expression<Func<Establishment, string>> projection =
            Expression.Lambda<Func<Establishment, string>>(memberAccess, param);

        // act
        SqlProjection result = builder.Build(projection);

        // assert
        SqlColumn column = Assert.Single(result.Columns);
        Assert.Equal(alias, column.Alias);
        Assert.Equal("gias", column.Schema);
        Assert.Equal("Establishments", column.Table);
        Assert.Equal("EstablishmentName", column.Column);
        Assert.Equal(nameof(Establishment.EstablishmentName), column.PropertyPath);
        Assert.Equal(nameof(Establishment.EstablishmentName), column.ProjectedName);
        columnResolverMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Build_MemberInitProjection_MapsAssignedDtoMembersToSqlColumns()
    {
        // arrange
        AliasAllocator allocator = new();
        string alias = allocator.GetOrCreate(typeof(Establishment));

        TableColumn urnColumn = new(
            EntityType: typeof(Establishment),
            Column: "URN",
            Alias: alias,
            PropertyPath: nameof(Establishment.Urn),
            ProjectedName: nameof(Establishment.Urn));

        TableColumn nameColumn = new(
            EntityType: typeof(Establishment),
            Column: "EstablishmentName",
            Alias: alias,
            PropertyPath: nameof(Establishment.EstablishmentName),
            ProjectedName: nameof(Establishment.EstablishmentName));

        EntityMetadata establishmentMeta = new()
        {
            ClrType = typeof(Establishment),
            Schema = "gias",
            Table = "Establishments"
        };

        Mock<IColumnResolver> columnResolverMock =
            ColumnResolverTestDouble.MockForResolveSequence(allocator, urnColumn, nameColumn);
        Mock<IEntityMetadataProvider> metadataMock = new(MockBehavior.Strict);
        metadataMock
            .Setup(m => m.Get(typeof(Establishment)))
            .Returns(establishmentMeta)
            .Verifiable();

        ProjectionBuilder builder = new(columnResolverMock.Object, metadataMock.Object, allocator);

        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        NewExpression newDto = Expression.New(typeof(EstablishmentSummaryDto));
        PropertyInfo dtoUrnProp =
            typeof(EstablishmentSummaryDto).GetProperty(nameof(EstablishmentSummaryDto.SchoolUrn))!;
        PropertyInfo dtoNameProp =
            typeof(EstablishmentSummaryDto).GetProperty(nameof(EstablishmentSummaryDto.SchoolName))!;

        MemberInitExpression memberInit = Expression.MemberInit(
            newDto,
            Expression.Bind(dtoUrnProp, Expression.Property(param, nameof(Establishment.Urn))),
            Expression.Bind(dtoNameProp, Expression.Property(param, nameof(Establishment.EstablishmentName))));

        Expression<Func<Establishment, EstablishmentSummaryDto>> projection =
            Expression.Lambda<Func<Establishment, EstablishmentSummaryDto>>(memberInit, param);

        // act
        SqlProjection result = builder.Build(projection);

        // assert
        Assert.Equal(2, result.Columns.Count);
        Assert.Equal("URN", result.Columns[0].Column);
        Assert.Equal(nameof(EstablishmentSummaryDto.SchoolUrn), result.Columns[0].ProjectedName);
        Assert.Equal("EstablishmentName", result.Columns[1].Column);
        Assert.Equal(nameof(EstablishmentSummaryDto.SchoolName), result.Columns[1].ProjectedName);
        columnResolverMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Build_WhenBindingIsNotMemberAssignment_ThrowsNotSupportedException()
    {
        // arrange
        Mock<IColumnResolver> columnResolverMock = ColumnResolverTestDouble.Mock();
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        AliasAllocator allocator = new();
        ProjectionBuilder builder = new(columnResolverMock.Object, metadataMock.Object, allocator);

        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        PropertyInfo tagsProp = typeof(EstablishmentSummaryDto).GetProperty(nameof(EstablishmentSummaryDto.Tags))!;
        MethodInfo addMethod = typeof(List<string>).GetMethod(nameof(List<string>.Add), [typeof(string)])!;
        ElementInit addInit = Expression.ElementInit(addMethod, Expression.Constant("Academy"));
        MemberListBinding listBinding = Expression.ListBind(tagsProp, addInit);

        MemberInitExpression memberInit = Expression.MemberInit(
            Expression.New(typeof(EstablishmentSummaryDto)),
            listBinding);

        Expression<Func<Establishment, EstablishmentSummaryDto>> projection =
            Expression.Lambda<Func<Establishment, EstablishmentSummaryDto>>(memberInit, param);

        // act/assert
        NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
            builder.Build(projection));

        Assert.Equal("Only MemberAssignment is supported in projections.", ex.Message);
        columnResolverMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Build_WhenAssignmentExpressionIsNotMemberExpression_ThrowsNotSupportedException()
    {
        // arrange
        Mock<IColumnResolver> columnResolverMock = ColumnResolverTestDouble.Mock();
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        AliasAllocator allocator = new();
        ProjectionBuilder builder = new(columnResolverMock.Object, metadataMock.Object, allocator);

        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        PropertyInfo dtoNameProp =
            typeof(EstablishmentSummaryDto).GetProperty(nameof(EstablishmentSummaryDto.SchoolName))!;
        MemberAssignment constantAssignment =
            Expression.Bind(dtoNameProp, Expression.Constant("Static School"));

        MemberInitExpression memberInit = Expression.MemberInit(
            Expression.New(typeof(EstablishmentSummaryDto)),
            constantAssignment);

        Expression<Func<Establishment, EstablishmentSummaryDto>> projection =
            Expression.Lambda<Func<Establishment, EstablishmentSummaryDto>>(memberInit, param);

        // act/assert
        NotSupportedException ex = Assert.Throws<NotSupportedException>(() =>
            builder.Build(projection));

        Assert.Equal("Projection assignments must be member expressions.", ex.Message);
        columnResolverMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Build_CalledTwice_ClearsPreviousColumnsBeforeBuildingNextProjection()
    {
        // arrange
        AliasAllocator allocator = new();
        string alias = allocator.GetOrCreate(typeof(Establishment));

        TableColumn urnColumn = new(
            EntityType: typeof(Establishment),
            Column: "URN",
            Alias: alias,
            PropertyPath: nameof(Establishment.Urn),
            ProjectedName: nameof(Establishment.Urn));

        TableColumn nameColumn = new(
            EntityType: typeof(Establishment),
            Column: "EstablishmentName",
            Alias: alias,
            PropertyPath: nameof(Establishment.EstablishmentName),
            ProjectedName: nameof(Establishment.EstablishmentName));

        EntityMetadata establishmentMeta = new()
        {
            ClrType = typeof(Establishment),
            Schema = "gias",
            Table = "Establishments"
        };

        Mock<IColumnResolver> columnResolverMock =
            ColumnResolverTestDouble.MockForResolveSequence(allocator, urnColumn, nameColumn);
        Mock<IEntityMetadataProvider> metadataMock = new(MockBehavior.Strict);
        metadataMock
            .Setup(m => m.Get(typeof(Establishment)))
            .Returns(establishmentMeta)
            .Verifiable();

        ProjectionBuilder builder = new(columnResolverMock.Object, metadataMock.Object, allocator);

        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        Expression<Func<Establishment, int>> firstProjection =
            Expression.Lambda<Func<Establishment, int>>(
                Expression.Property(param, nameof(Establishment.Urn)),
                param);
        Expression<Func<Establishment, string>> secondProjection =
            Expression.Lambda<Func<Establishment, string>>(
                Expression.Property(param, nameof(Establishment.EstablishmentName)),
                param);

        // act
        SqlProjection firstResult = builder.Build(firstProjection);
        SqlProjection secondResult = builder.Build(secondProjection);

        // assert
        Assert.Single(firstResult.Columns);
        Assert.Equal("URN", firstResult.Columns[0].Column);
        SqlColumn secondColumn = Assert.Single(secondResult.Columns);
        Assert.Equal("EstablishmentName", secondColumn.Column);
        columnResolverMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    public sealed class Establishment
    {
        public int Urn { get; set; }
        public string EstablishmentName { get; set; } = string.Empty;
    }

    public sealed class EstablishmentSummaryDto
    {
        public int SchoolUrn { get; set; }
        public string SchoolName { get; set; } = string.Empty;
        public List<string> Tags { get; set; } = [];
    }
}
