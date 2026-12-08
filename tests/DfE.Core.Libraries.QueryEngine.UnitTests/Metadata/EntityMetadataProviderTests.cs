using DfE.Core.Libraries.QueryEngine.Metadata;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Metadata;

public sealed class EntityMetadataProviderTests
{
    [Fact]
    public void AddEntity_NullMetadata_ThrowsArgumentNullException()
    {
        // arrange
        EntityMetadataProvider provider = new();

        // act & assert
        Assert.Throws<ArgumentNullException>(() => provider.AddEntity(null!));
    }

    [Fact]
    public void AddEntity_NullClrType_ThrowsArgumentNullException()
    {
        // arrange
        EntityMetadataProvider provider = new();
        EntityMetadata metadata = new()
        {
            ClrType = null!,
            Schema = "core",
            Table = "users"
        };

        // act & assert
        Assert.Throws<ArgumentNullException>(() => provider.AddEntity(metadata));
    }

    [Fact]
    public void AddEntity_OverwritesExistingMetadataForSameClrType()
    {
        // arrange
        EntityMetadataProvider provider = new();
        EntityMetadata initialMetadata = new()
        {
            ClrType = typeof(TestUser),
            Schema = "core",
            Table = "users_old"
        };
        EntityMetadata replacementMetadata = new()
        {
            ClrType = typeof(TestUser),
            Schema = "core",
            Table = "users_new"
        };

        // act
        provider.AddEntity(initialMetadata);
        provider.AddEntity(replacementMetadata);
        EntityMetadata resolved = provider.Get(typeof(TestUser));

        // assert
        Assert.Same(replacementMetadata, resolved);
        Assert.Equal("users_new", resolved.Table);
    }

    [Fact]
    public void Get_NullClrType_ThrowsArgumentNullException()
    {
        // arrange
        EntityMetadataProvider provider = new();

        // act & assert
        Assert.Throws<ArgumentNullException>(() => provider.Get(null!));
    }

    [Fact]
    public void Get_UnregisteredClrType_ThrowsKeyNotFoundException()
    {
        // arrange
        EntityMetadataProvider provider = new();

        // act & assert
        KeyNotFoundException exception = Assert.Throws<KeyNotFoundException>(
            () => provider.Get(typeof(TestUser)));

        Assert.Contains(typeof(TestUser).FullName!, exception.Message);
    }

    [Fact]
    public void AddJoin_NullJoin_ThrowsArgumentNullException()
    {
        // arrange
        EntityMetadataProvider provider = new();

        // act & assert
        Assert.Throws<ArgumentNullException>(() => provider.AddJoin(null!));
    }

    [Fact]
    public void AddJoin_NullLeftEntity_ThrowsArgumentNullException()
    {
        // arrange
        EntityMetadataProvider provider = new();
        JoinDescriptor join = new()
        {
            LeftEntity = null!,
            RightEntity = typeof(TestGroup),
            LeftColumn = "group_id",
            RightColumn = "group_id",
            JoinType = "LEFT"
        };

        // act & assert
        Assert.Throws<ArgumentNullException>(() => provider.AddJoin(join));
    }

    [Fact]
    public void AddJoin_NullRightEntity_ThrowsArgumentNullException()
    {
        // arrange
        EntityMetadataProvider provider = new();
        JoinDescriptor join = new()
        {
            LeftEntity = typeof(TestUser),
            RightEntity = null!,
            LeftColumn = "group_id",
            RightColumn = "group_id",
            JoinType = "LEFT"
        };

        // act & assert
        Assert.Throws<ArgumentNullException>(() => provider.AddJoin(join));
    }

    [Fact]
    public void GetJoinsForNavigationChain_NullChain_ThrowsArgumentNullException()
    {
        // arrange
        EntityMetadataProvider provider = new();

        // act & assert
        Assert.Throws<ArgumentNullException>(() => provider.GetJoinsForNavigationChain(null!));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    public void GetJoinsForNavigationChain_EmptyOrSingleEntityChain_ReturnsEmptyList(int count)
    {
        // arrange
        EntityMetadataProvider provider = new();
        provider.AddJoin(new JoinDescriptor
        {
            LeftEntity = typeof(TestUser),
            RightEntity = typeof(TestGroup),
            LeftColumn = "group_id",
            RightColumn = "group_id",
            JoinType = "LEFT"
        });

        Type[] chain = count == 0 ? [] : [typeof(TestUser)];

        // act
        IReadOnlyList<JoinDescriptor> joins = provider.GetJoinsForNavigationChain(chain);

        // assert
        Assert.Empty(joins);
    }

    [Fact]
    public void GetJoinsForNavigationChain_MultiHopChain_ReturnsMatchingJoinsInOrder()
    {
        // arrange
        EntityMetadataProvider provider = new();
        JoinDescriptor userToGroup = new()
        {
            LeftEntity = typeof(TestUser),
            RightEntity = typeof(TestGroup),
            LeftColumn = "group_id",
            RightColumn = "group_id",
            JoinType = "LEFT"
        };
        JoinDescriptor groupToGroupType = new()
        {
            LeftEntity = typeof(TestGroup),
            RightEntity = typeof(TestGroupType),
            LeftColumn = "group_type_id",
            RightColumn = "group_type_id",
            JoinType = "LEFT"
        };

        provider.AddJoin(userToGroup);
        provider.AddJoin(groupToGroupType);

        Type[] chain = [typeof(TestUser), typeof(TestGroup), typeof(TestGroupType)];

        // act
        IReadOnlyList<JoinDescriptor> joins = provider.GetJoinsForNavigationChain(chain);

        // assert
        Assert.Collection(
            joins,
            first => Assert.Same(userToGroup, first),
            second => Assert.Same(groupToGroupType, second));
    }

    [Fact]
    public void GetJoinsForNavigationChain_PartialRegisteredHops_ReturnsOnlyRegisteredJoins()
    {
        // arrange
        EntityMetadataProvider provider = new();
        JoinDescriptor userToGroup = new()
        {
            LeftEntity = typeof(TestUser),
            RightEntity = typeof(TestGroup),
            LeftColumn = "group_id",
            RightColumn = "group_id",
            JoinType = "LEFT"
        };

        provider.AddJoin(userToGroup);

        Type[] chain = [typeof(TestUser), typeof(TestGroup), typeof(TestGroupType)];

        // act
        IReadOnlyList<JoinDescriptor> joins = provider.GetJoinsForNavigationChain(chain);

        // assert
        Assert.Single(joins);
        Assert.Same(userToGroup, joins[0]);
    }

    [Fact]
    public void GetJoinsForNavigationChain_ContainsNullType_ThrowsArgumentException()
    {
        // arrange
        EntityMetadataProvider provider = new();
        Type?[] chain = [typeof(TestUser), null, typeof(TestGroupType)];

        // act & assert
        ArgumentException exception = Assert.Throws<ArgumentException>(
            () => provider.GetJoinsForNavigationChain(chain!));

        Assert.Equal("chain", exception.ParamName);
    }

    private sealed class TestUser
    {
        public int Id { get; init; }
    }

    private sealed class TestGroup
    {
        public int Id { get; init; }
    }

    private sealed class TestGroupType
    {
        public int Id { get; init; }
    }
}
