using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;
using DfE.Core.Libraries.QueryEngine.Projection.Model;
using DfE.Core.Libraries.QueryEngine.Projection.Resolvers;
using DfE.Core.Libraries.QueryEngine.UnitTests.Projection.Resolvers.TestDoubles;
using Moq;
using Xunit;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Projection.Resolvers;

public sealed class ColumnResolverTests
{
    private static PropertyInfo Prop<T>(string name) =>
        typeof(T).GetProperty(name, BindingFlags.Public | BindingFlags.Instance)
        ?? throw new InvalidOperationException($"Test setup error: property '{name}' not found on '{typeof(T).Name}'.");

    [Fact]
    public void Constructor_WhenMetadataIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IPropertyChainExtractor> extractorMock = PropertyChainExtractorTestDouble.Mock();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            new ColumnResolver(null!, extractorMock.Object));

        Assert.Equal("metadata", ex.ParamName);
    }

    [Fact]
    public void Constructor_WhenPropertyChainExtractorIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            new ColumnResolver(metadataMock.Object, null!));

        Assert.Equal("propertyChainExtractor", ex.ParamName);
    }

    [Fact]
    public void Resolve_WhenNodeIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        Mock<IPropertyChainExtractor> extractorMock = PropertyChainExtractorTestDouble.Mock();
        ColumnResolver resolver = new(metadataMock.Object, extractorMock.Object);
        AliasAllocator allocator = new();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            resolver.Resolve(null!, allocator));

        Assert.Equal("node", ex.ParamName);
    }

    [Fact]
    public void Resolve_WhenAllocatorIsNull_ThrowsArgumentNullException()
    {
        // arrange
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        Mock<IPropertyChainExtractor> extractorMock = PropertyChainExtractorTestDouble.Mock();
        ColumnResolver resolver = new(metadataMock.Object, extractorMock.Object);

        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression node = Expression.Property(param, nameof(Establishment.EstablishmentName));

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            resolver.Resolve(node, null!));

        Assert.Equal("allocator", ex.ParamName);
    }

    [Fact]
    public void Resolve_WhenExtractionFails_ThrowsInvalidOperationException()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression node = Expression.Property(param, nameof(Establishment.EstablishmentName));

        PropertyChainResult failedResult = new(param, [], false);
        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockForExtract(node, failedResult);
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        ColumnResolver resolver = new(metadataMock.Object, extractorMock.Object);
        AliasAllocator allocator = new();

        // act/assert
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            resolver.Resolve(node, allocator));

        Assert.Equal("Projection expression must start at a lambda parameter.", ex.Message);
        extractorMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Resolve_WhenParameterIsNull_ThrowsInvalidOperationException()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression node = Expression.Property(param, nameof(Establishment.EstablishmentName));

        PropertyChainResult nullParamResult =
            new(null, [Prop<Establishment>(nameof(Establishment.EstablishmentName))], true);
        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockForExtract(node, nullParamResult);
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        ColumnResolver resolver = new(metadataMock.Object, extractorMock.Object);
        AliasAllocator allocator = new();

        // act/assert
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            resolver.Resolve(node, allocator));

        Assert.Equal("Projection expression must start at a lambda parameter.", ex.Message);
        extractorMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Resolve_WhenPropertiesAreEmpty_ThrowsInvalidOperationException()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression node = Expression.Property(param, nameof(Establishment.EstablishmentName));

        PropertyChainResult emptyPropsResult = new(param, [], true);
        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockForExtract(node, emptyPropsResult);
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        ColumnResolver resolver = new(metadataMock.Object, extractorMock.Object);
        AliasAllocator allocator = new();

        // act/assert
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            resolver.Resolve(node, allocator));

        Assert.Equal("Projection expression must access at least one property.", ex.Message);
        extractorMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Resolve_WhenPropertyNotFoundOnCurrentType_ThrowsInvalidOperationException()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression node = Expression.Property(param, nameof(Establishment.EstablishmentName));

        IReadOnlyList<PropertyInfo> mismatchedProps =
            [Prop<LocalAuthority>(nameof(LocalAuthority.Name))];
        PropertyChainResult chainResult = new(param, mismatchedProps, true);

        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockForExtract(node, chainResult);
        Mock<IEntityMetadataProvider> metadataMock = EntityMetadataProviderTestDouble.Mock();
        ColumnResolver resolver = new(metadataMock.Object, extractorMock.Object);
        AliasAllocator allocator = new();

        // act/assert
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            resolver.Resolve(node, allocator));

        Assert.Equal(
            $"Property '{nameof(LocalAuthority.Name)}' not found on type '{nameof(Establishment)}'.",
            ex.Message);
        extractorMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Resolve_WhenColumnNotMappedOrBlank_ThrowsInvalidOperationException(string? mappedColumn)
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression node = Expression.Property(param, nameof(Establishment.EstablishmentName));

        IReadOnlyList<PropertyInfo> props =
            [Prop<Establishment>(nameof(Establishment.EstablishmentName))];
        PropertyChainResult chainResult = new(param, props, true);

        Dictionary<string, string> propertyToColumn = [];
        if (mappedColumn is not null)
        {
            propertyToColumn[nameof(Establishment.EstablishmentName)] = mappedColumn;
        }

        EntityMetadata meta = new()
        {
            ClrType = typeof(Establishment),
            Schema = "gias",
            Table = "Establishments",
            PropertyToColumn = propertyToColumn
        };

        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockForExtract(node, chainResult);
        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.MockForGet(typeof(Establishment), meta);
        ColumnResolver resolver = new(metadataMock.Object, extractorMock.Object);
        AliasAllocator allocator = new();

        // act/assert
        InvalidOperationException ex = Assert.Throws<InvalidOperationException>(() =>
            resolver.Resolve(node, allocator));

        Assert.Equal(
            $"Column not mapped for property '{nameof(Establishment)}.{nameof(Establishment.EstablishmentName)}'.",
            ex.Message);
        extractorMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Resolve_DirectProperty_ReturnsMappedTableColumnWithAlias()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression node = Expression.Property(param, nameof(Establishment.EstablishmentName));

        IReadOnlyList<PropertyInfo> props =
            [Prop<Establishment>(nameof(Establishment.EstablishmentName))];
        PropertyChainResult chainResult = new(param, props, true);

        EntityMetadata meta = new()
        {
            ClrType = typeof(Establishment),
            Schema = "gias",
            Table = "Establishments",
            PropertyToColumn = new Dictionary<string, string>
            {
                [nameof(Establishment.EstablishmentName)] = "EstablishmentName"
            }
        };

        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockForExtract(node, chainResult);
        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.MockForGet(typeof(Establishment), meta);
        ColumnResolver resolver = new(metadataMock.Object, extractorMock.Object);

        AliasAllocator allocator = new();
        string expectedAlias = allocator.GetOrCreate(typeof(Establishment));

        // act
        TableColumn result = resolver.Resolve(node, allocator);

        // assert
        Assert.Equal(typeof(Establishment), result.EntityType);
        Assert.Equal("EstablishmentName", result.Column);
        Assert.Equal(expectedAlias, result.Alias);
        Assert.Equal(nameof(Establishment.EstablishmentName), result.PropertyPath);
        Assert.Equal(nameof(Establishment.EstablishmentName), result.ProjectedName);
        extractorMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    [Fact]
    public void Resolve_NestedNavigationProperty_ResolvesFinalDeclaringTypeAndFullPropertyPath()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(Establishment), "e");
        MemberExpression laPropExpr = Expression.Property(param, nameof(Establishment.LocalAuthority));
        MemberExpression node = Expression.Property(laPropExpr, nameof(LocalAuthority.Name));

        IReadOnlyList<PropertyInfo> props =
        [
            Prop<Establishment>(nameof(Establishment.LocalAuthority)),
            Prop<LocalAuthority>(nameof(LocalAuthority.Name))
        ];
        PropertyChainResult chainResult = new(param, props, true);

        EntityMetadata laMeta = new()
        {
            ClrType = typeof(LocalAuthority),
            Schema = "gias",
            Table = "LocalAuthorities",
            PropertyToColumn = new Dictionary<string, string>
            {
                [nameof(LocalAuthority.Name)] = "LAName"
            }
        };

        Mock<IPropertyChainExtractor> extractorMock =
            PropertyChainExtractorTestDouble.MockForExtract(node, chainResult);
        Mock<IEntityMetadataProvider> metadataMock =
            EntityMetadataProviderTestDouble.MockForGet(typeof(LocalAuthority), laMeta);
        ColumnResolver resolver = new(metadataMock.Object, extractorMock.Object);

        AliasAllocator allocator = new();
        string expectedAlias = allocator.GetOrCreate(typeof(LocalAuthority));

        // act
        TableColumn result = resolver.Resolve(node, allocator);

        // assert
        Assert.Equal(typeof(LocalAuthority), result.EntityType);
        Assert.Equal("LAName", result.Column);
        Assert.Equal(expectedAlias, result.Alias);
        Assert.Equal("LocalAuthority.Name", result.PropertyPath);
        Assert.Equal(nameof(LocalAuthority.Name), result.ProjectedName);
        extractorMock.VerifyAll();
        metadataMock.VerifyAll();
    }

    public sealed class LocalAuthority
    {
        public string Name { get; set; } = string.Empty;
    }

    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public LocalAuthority LocalAuthority { get; set; } = new();
    }
}
