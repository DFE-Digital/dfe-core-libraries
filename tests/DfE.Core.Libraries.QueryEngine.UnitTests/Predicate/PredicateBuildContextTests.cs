using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.TestDouble;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate;

public sealed class PredicateBuildContextTests
{
    [Fact]
    public void Constructor_SetsMetadataAllocatorAndNullCurrentNode()
    {
        // arrange
        PredicateBuildContext context =
            PredicateBuildContextTestDouble.Create(
                out Mock<IEntityMetadataProvider> metadataMock,
                out AliasAllocator allocator);

        // act/assert
        Assert.Same(metadataMock.Object, context.Metadata);
        Assert.Same(allocator, context.Allocator);
        Assert.Null(context.CurrentNode);
        metadataMock.VerifyAll();
    }

    [Fact]
    public void CurrentNode_CanBeSetAndRetrieved()
    {
        // arrange
        PredicateBuildContext context =
            PredicateBuildContextTestDouble.CreateDefault();

        SqlConstant constantNode = new("Academy", 0);

        // act
        context.CurrentNode = constantNode;

        // assert
        Assert.Same(constantNode, context.CurrentNode);
    }

    [Fact]
    public void AddParameter_AppendsValuesAndReturnsSequentialIndices()
    {
        // arrange
        PredicateBuildContext context =
            PredicateBuildContextTestDouble.CreateDefault();

        // act
        int firstIndex = context.AddParameter("100000");
        int secondIndex = context.AddParameter(null);
        int thirdIndex = context.AddParameter(391);
        IReadOnlyList<object?> parameters = context.GetParameters();

        // assert
        Assert.Equal(0, firstIndex);
        Assert.Equal(1, secondIndex);
        Assert.Equal(2, thirdIndex);
        Assert.Equal(3, parameters.Count);
        Assert.Equal("100000", parameters[0]);
        Assert.Null(parameters[1]);
        Assert.Equal(391, parameters[2]);
    }

    [Fact]
    public void AddJoin_WhenLeftAndRightEntitiesMatchExistingJoin_IgnoresDuplicate()
    {
        // arrange
        PredicateBuildContext context =
            PredicateBuildContextTestDouble.CreateDefault();

        JoinDescriptor firstJoin = new()
        {
            LeftEntity = typeof(Establishment),
            RightEntity = typeof(LocalAuthority),
            LeftColumn = "LaId",
            RightColumn = "Id",
            JoinType = "LEFT"
        };
        JoinDescriptor duplicateEntityPairJoin = new()
        {
            LeftEntity = typeof(Establishment),
            RightEntity = typeof(LocalAuthority),
            LeftColumn = "OtherLaId",
            RightColumn = "OtherId",
            JoinType = "INNER"
        };

        // act
        context.AddJoin(firstJoin);
        context.AddJoin(duplicateEntityPairJoin);
        IReadOnlyList<JoinDescriptor> joins = context.GetUniqueJoins();

        // assert
        Assert.Single(joins);
        Assert.Same(firstJoin, joins[0]);
    }

    [Fact]
    public void AddJoin_WhenEntityPairsDiffer_RetainsAllDistinctJoins()
    {
        // arrange
        PredicateBuildContext context =
            PredicateBuildContextTestDouble.CreateDefault();

        JoinDescriptor laJoin = new()
        {
            LeftEntity = typeof(Establishment),
            RightEntity = typeof(LocalAuthority),
            LeftColumn = "LaId",
            RightColumn = "Id"
        };
        JoinDescriptor typeJoin = new()
        {
            LeftEntity = typeof(Establishment),
            RightEntity = typeof(EstablishmentType),
            LeftColumn = "TypeId",
            RightColumn = "Id"
        };

        // act
        context.AddJoin(laJoin);
        context.AddJoin(typeJoin);
        IReadOnlyList<JoinDescriptor> joins = context.GetUniqueJoins();

        // assert
        Assert.Equal(2, joins.Count);
        Assert.Same(laJoin, joins[0]);
        Assert.Same(typeJoin, joins[1]);
    }

    public sealed class Establishment
    {
        public int Id { get; set; }
        public string EstablishmentName { get; set; } = string.Empty;
    }

    public sealed class LocalAuthority
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public sealed class EstablishmentType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}
