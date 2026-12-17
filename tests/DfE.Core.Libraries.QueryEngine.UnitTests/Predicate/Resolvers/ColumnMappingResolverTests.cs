using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.TestDoubles;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers;

public sealed class ColumnMappingResolverTests
{
    private static PropertyInfo Prop<T>(string name) =>
        typeof(T).GetProperty(name, BindingFlags.Public | BindingFlags.Instance)
        ?? throw new InvalidOperationException($"Test setup error: property '{name}' not found on '{typeof(T).Name}'.");

    [Fact]
    public void Resolve_WhenParamExprIsNull_ThrowsArgumentNullException()
    {
        // arrange
        PredicateBuildContext context = new(null!, null!);
        ColumnMappingResolver resolver = new();

        IReadOnlyList<PropertyInfo> props = [Prop<Establishment>(nameof(Establishment.Urn))];

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            resolver.Resolve(null!, props, context));
    }

    [Fact]
    public void Resolve_WhenPropsIsNull_ThrowsArgumentNullException()
    {
        // arrange
        PredicateBuildContext context = new(null!, null!);
        ColumnMappingResolver resolver = new();
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            resolver.Resolve(param, null!, context));
    }

    [Fact]
    public void Resolve_WhenContextIsNull_ThrowsArgumentNullException()
    {
        // arrange
        ColumnMappingResolver resolver = new();
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        IReadOnlyList<PropertyInfo> props = [Prop<Establishment>(nameof(Establishment.Urn))];

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            resolver.Resolve(param, props, null!));
    }

    [Fact]
    public void Resolve_SingleValueTypeProperty_SetsSqlColumnWithoutJoins()
    {
        // arrange
        EntityMetadata establishmentMeta = new()
        {
            ClrType = typeof(Establishment),
            Schema = "gias",
            Table = "Establishments",
            PropertyToColumn = new Dictionary<string, string>
            {
                [nameof(Establishment.Urn)] = "URN"
            }
        };

        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.MockFor(establishmentMeta);
        AliasAllocator allocator = new();
        PredicateBuildContext context = new(metadataMock.Object, allocator);
        ColumnMappingResolver resolver = new();

        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        IReadOnlyList<PropertyInfo> props = [Prop<Establishment>(nameof(Establishment.Urn))];
        string expectedAlias = allocator.GetOrCreate(typeof(Establishment));

        // act
        resolver.Resolve(param, props, context);

        // assert
        metadataMock.Verify(
            m => m.GetJoinsForNavigationChain(It.IsAny<IReadOnlyList<Type>>()),
            Times.Never);

        Assert.Empty(context.GetUniqueJoins());

        SqlColumn columnNode = Assert.IsType<SqlColumn>(context.CurrentNode, exactMatch: false);
        Assert.Equal(expectedAlias, columnNode.Alias);
        Assert.Equal("gias", columnNode.Schema);
        Assert.Equal("Establishments", columnNode.Table);
        Assert.Equal("URN", columnNode.Column);
        Assert.Equal("Urn", columnNode.PropertyPath);
        Assert.Null(columnNode.ProjectedName);
    }

    [Fact]
    public void Resolve_MultiLevelNavigationChain_AddsJoinsAndResolvesFinalNonValueType()
    {
        // arrange
        IReadOnlyList<PropertyInfo> props =
        [
            Prop<Establishment>(nameof(Establishment.LocalAuthority)),
            Prop<LocalAuthority>(nameof(LocalAuthority.Address)),
            Prop<Address>(nameof(Address.Postcode))
        ];

        JoinDescriptor expectedJoin1 = new()
        {
            LeftEntity = typeof(Establishment),
            RightEntity = typeof(LocalAuthority),
            LeftColumn = "LocalAuthorityId",
            RightColumn = "Id"
        };
        JoinDescriptor expectedJoin2 = new()
        {
            LeftEntity = typeof(LocalAuthority),
            RightEntity = typeof(Address),
            LeftColumn = "AddressId",
            RightColumn = "Id"
        };

        EntityMetadata addressMeta = new()
        {
            ClrType = typeof(Address),
            Schema = "gias",
            Table = "Addresses",
            PropertyToColumn = new Dictionary<string, string>
            {
                [nameof(Address.Postcode)] = "Postcode"
            }
        };

        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble
            .MockForJoins(addressMeta, [expectedJoin1, expectedJoin2]);
        AliasAllocator allocator = new();
        PredicateBuildContext context = new(metadataMock.Object, allocator);
        ColumnMappingResolver resolver = new();
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");

        string expectedAlias = allocator.GetOrCreate(typeof(Address));

        // act
        resolver.Resolve(param, props, context);

        // assert
        IReadOnlyList<JoinDescriptor> joins = context.GetUniqueJoins();
        Assert.Equal(2, joins.Count);
        Assert.Contains(expectedJoin1, joins);
        Assert.Contains(expectedJoin2, joins);

        SqlColumn columnNode = Assert.IsType<SqlColumn>(context.CurrentNode, exactMatch: false);
        Assert.Equal(expectedAlias, columnNode.Alias);
        Assert.Equal("gias", columnNode.Schema);
        Assert.Equal("Addresses", columnNode.Table);
        Assert.Equal("Postcode", columnNode.Column);
        Assert.Equal("LocalAuthority.Address.Postcode", columnNode.PropertyPath);
        Assert.Null(columnNode.ProjectedName);
    }

    [Fact]
    public void Resolve_WhenPropertyDoesNotExistOnCurrentType_ThrowsInvalidOperationException()
    {
        // arrange
        PredicateBuildContext context = new(null!, null!);
        ColumnMappingResolver resolver = new();

        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        IReadOnlyList<PropertyInfo> props =
            [Prop<UnrelatedEstablishment>(nameof(UnrelatedEstablishment.Ukprn))];

        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                resolver.Resolve(param, props, context));

        Assert.Contains(nameof(UnrelatedEstablishment.Ukprn), ex.Message);
        Assert.Contains(nameof(Establishment), ex.Message);
    }

    [Fact]
    public void Resolve_WhenColumnIsNotMapped_ThrowsInvalidOperationException()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        IReadOnlyList<PropertyInfo> props = [Prop<Establishment>(nameof(Establishment.Urn))];

        EntityMetadata establishmentMeta = new()
        {
            ClrType = typeof(Establishment),
            Schema = "gias",
            Table = "Establishments",
            PropertyToColumn = new Dictionary<string, string>()
        };

        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.MockFor(establishmentMeta);
        PredicateBuildContext context = new(metadataMock.Object, null!);
        ColumnMappingResolver resolver = new();

        // act/assert
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            resolver.Resolve(param, props, context));

        Assert.Contains(nameof(Establishment), ex.Message);
        Assert.Contains(nameof(Establishment.Urn), ex.Message);
    }

    public sealed class Address
    {
        public string Postcode { get; set; } = string.Empty;
    }

    public sealed class LocalAuthority
    {
        public string Name { get; set; } = string.Empty;
        public Address Address { get; set; } = new();
    }

    public sealed class Establishment
    {
        public int Urn { get; set; }
        public string EstablishmentName { get; set; } = string.Empty;
        public LocalAuthority LocalAuthority { get; set; } = new();
    }

    public sealed class UnrelatedEstablishment
    {
        public string Ukprn { get; set; } = string.Empty;
    }
}
