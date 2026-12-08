using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Metadata.Options;
using DfE.Core.Libraries.QueryEngine.Metadata.Resolvers;
using DfE.Core.Libraries.QueryEngine.UnitTests.Metadata.TestDoubles;
using Microsoft.Extensions.Options;
using EntityMetadata = DfE.Core.Libraries.QueryEngine.Metadata.Options.EntityMetadata;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Metadata;

public sealed class ConfigurationEntityMetadataProviderTests
{
    [Fact]
    public void Constructor_NullInnerProvider_ThrowsArgumentNullException()
    {
        // arrange
        IOptions<EntityMetadata> optionsAccessor = Options.Create(new EntityMetadata());
        IClrTypeResolver clrTypeResolver = new StubClrTypeResolver();

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            new ConfigurationEntityMetadataProvider(null!, optionsAccessor, clrTypeResolver));
    }

    [Fact]
    public void Constructor_NullOptionsAccessor_ThrowsArgumentNullException()
    {
        // arrange
        EntityMetadataProvider innerProvider = new();
        IClrTypeResolver clrTypeResolver = new StubClrTypeResolver();

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            new ConfigurationEntityMetadataProvider(innerProvider, null!, clrTypeResolver));
    }

    [Fact]
    public void Constructor_NullClrTypeResolver_ThrowsArgumentNullException()
    {
        // arrange
        EntityMetadataProvider innerProvider = new();
        IOptions<EntityMetadata> optionsAccessor = Options.Create(new EntityMetadata());

        // act & assert
        Assert.Throws<ArgumentNullException>(() =>
            new ConfigurationEntityMetadataProvider(innerProvider, optionsAccessor, null!));
    }

    [Fact]
    public void Constructor_NullOptionsValue_ThrowsInvalidOperationException()
    {
        // arrange
        EntityMetadataProvider innerProvider = new();
        IOptions<EntityMetadata> optionsAccessor = Options.Create<EntityMetadata>(null!);
        IClrTypeResolver clrTypeResolver = new StubClrTypeResolver();

        // act & assert
        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() =>
                new ConfigurationEntityMetadataProvider(innerProvider, optionsAccessor, clrTypeResolver));

        Assert.Contains("cannot be null", exception.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Constructor_ValidEntitiesAndJoins_RegistersMetadataAndResolvesQueries()
    {
        // arrange
        EntityMetadataProvider innerProvider = new();
        StubClrTypeResolver clrTypeResolver = new();
        clrTypeResolver.Register<ConfigTestUser>();
        clrTypeResolver.Register<ConfigTestGroup>();

        EntityMetadata options = new()
        {
            Entities = new Dictionary<string, Entity>
            {
                [typeof(ConfigTestUser).FullName!] = new Entity
                {
                    Schema = "core",
                    Table = "user",
                    Properties = new Dictionary<string, string>
                    {
                        ["Id"] = "user_id",
                        ["GroupId"] = "group_id"
                    }
                },
                [typeof(ConfigTestGroup).FullName!] = new Entity
                {
                    Schema = "core",
                    Table = "group",
                    Properties = null!
                }
            },
            Joins =
            [
                new Join
                {
                    LeftEntity = typeof(ConfigTestUser).FullName!,
                    RightEntity = typeof(ConfigTestGroup).FullName!,
                    LeftColumn = "group_id",
                    RightColumn = "group_id",
                    JoinType = "LEFT"
                }
            ]
        };

        IOptions<EntityMetadata> optionsAccessor = Options.Create(options);

        // act
        ConfigurationEntityMetadataProvider provider = new(innerProvider, optionsAccessor, clrTypeResolver);
        QueryEngine.Metadata.EntityMetadata userMetadata = provider.Get(typeof(ConfigTestUser));
        QueryEngine.Metadata.EntityMetadata groupMetadata = provider.Get(typeof(ConfigTestGroup));
        IReadOnlyList<JoinDescriptor> joins = provider.GetJoinsForNavigationChain(
            [typeof(ConfigTestUser), typeof(ConfigTestGroup)]);

        // assert
        Assert.Equal(typeof(ConfigTestUser), userMetadata.ClrType);
        Assert.Equal("core", userMetadata.Schema);
        Assert.Equal("user", userMetadata.Table);
        Assert.Equal("user_id", userMetadata.PropertyToColumn["id"]);
        Assert.Equal("group_id", userMetadata.PropertyToColumn["GROUPID"]);
        Assert.Equal(typeof(ConfigTestGroup), groupMetadata.ClrType);
        Assert.Empty(groupMetadata.PropertyToColumn);
        JoinDescriptor join = Assert.Single(joins);
        Assert.Equal(typeof(ConfigTestUser), join.LeftEntity);
        Assert.Equal(typeof(ConfigTestGroup), join.RightEntity);
        Assert.Equal("group_id", join.LeftColumn);
        Assert.Equal("group_id", join.RightColumn);
        Assert.Equal("LEFT", join.JoinType);
    }

    [Fact]
    public void Constructor_NullEntityConfigEntry_ThrowsInvalidOperationException()
    {
        // arrange
        EntityMetadataProvider innerProvider = new();
        IClrTypeResolver clrTypeResolver = new StubClrTypeResolver();
        EntityMetadata options = new()
        {
            Entities = new Dictionary<string, Entity>
            {
                ["MissingConfigEntity"] = null!
            }
        };

        // act & assert
        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() =>
            new ConfigurationEntityMetadataProvider(
                innerProvider,
                Options.Create(options),
                clrTypeResolver));

        Assert.Contains("MissingConfigEntity", exception.Message);
    }

    [Theory]
    [InlineData(null, "users")]
    [InlineData("", "users")]
    [InlineData("   ", "users")]
    [InlineData("core", null)]
    [InlineData("core", "")]
    [InlineData("core", "   ")]
    public void Constructor_MissingSchemaOrTable_ThrowsArgumentException(string? schema, string? table)
    {
        // arrange
        EntityMetadataProvider innerProvider = new();
        StubClrTypeResolver clrTypeResolver = new();
        clrTypeResolver.Register<ConfigTestUser>();

        EntityMetadata options = new()
        {
            Entities = new Dictionary<string, Entity>
            {
                [typeof(ConfigTestUser).FullName!] = new Entity
                {
                    Schema = schema!,
                    Table = table!
                }
            }
        };

        // act & assert
        Assert.ThrowsAny<ArgumentException>(() =>
            new ConfigurationEntityMetadataProvider(
                innerProvider,
                Options.Create(options),
                clrTypeResolver));
    }

    [Fact]
    public void Constructor_UnresolvableEntityType_ThrowsInvalidOperationException()
    {
        // arrange
        EntityMetadataProvider innerProvider = new();
        IClrTypeResolver clrTypeResolver = new StubClrTypeResolver();
        EntityMetadata options = new()
        {
            Entities = new Dictionary<string, Entity>
            {
                ["Unknown.EntityType"] = new Entity
                {
                    Schema = "core",
                    Table = "unknown"
                }
            }
        };

        // act & assert
        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() =>
                new ConfigurationEntityMetadataProvider(
                    innerProvider,
                    Options.Create(options),
                    clrTypeResolver));

        Assert.Contains("Unknown.EntityType", exception.Message);
    }

    [Fact]
    public void Constructor_UnresolvableJoinLeftEntity_ThrowsInvalidOperationException()
    {
        // arrange
        EntityMetadataProvider innerProvider = new();
        StubClrTypeResolver clrTypeResolver = new();
        clrTypeResolver.Register<ConfigTestGroup>();

        EntityMetadata options = new()
        {
            Joins =
            [
                new Join
                {
                    LeftEntity = "Unknown.LeftEntity",
                    RightEntity = typeof(ConfigTestGroup).FullName!,
                    LeftColumn = "group_id",
                    RightColumn = "group_id",
                    JoinType = "LEFT"
                }
            ]
        };

        // act & assert
        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() =>
                new ConfigurationEntityMetadataProvider(
                    innerProvider,
                    Options.Create(options),
                    clrTypeResolver));

        Assert.Contains("Unknown.LeftEntity", exception.Message);
    }

    [Fact]
    public void Constructor_UnresolvableJoinRightEntity_ThrowsInvalidOperationException()
    {
        // arrange
        EntityMetadataProvider innerProvider = new();
        StubClrTypeResolver clrTypeResolver = new();
        clrTypeResolver.Register<ConfigTestUser>();

        EntityMetadata options = new()
        {
            Joins =
            [
                new Join
                {
                    LeftEntity = typeof(ConfigTestUser).FullName!,
                    RightEntity = "Unknown.RightEntity",
                    LeftColumn = "group_id",
                    RightColumn = "group_id",
                    JoinType = "LEFT"
                }
            ]
        };

        // act & assert
        InvalidOperationException exception =
            Assert.Throws<InvalidOperationException>(() =>
                new ConfigurationEntityMetadataProvider(
                    innerProvider,
                    Options.Create(options),
                    clrTypeResolver));

        Assert.Contains("Unknown.RightEntity", exception.Message);
    }

    private sealed class ConfigTestUser
    {
        public int Id { get; init; }
        public int GroupId { get; init; }
    }

    private sealed class ConfigTestGroup
    {
        public int Id { get; init; }
    }
}
