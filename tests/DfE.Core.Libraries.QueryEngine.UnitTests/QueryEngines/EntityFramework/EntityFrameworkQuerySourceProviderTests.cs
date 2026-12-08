using DfE.Core.Libraries.QueryEngine.QueryEngines.EntityFramework;
using DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles;
using Microsoft.EntityFrameworkCore;
using Establishment =
    DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles.EntityFrameworkQuerySourceProviderTestDouble.Establishment;
using GiasQuerySourceDbContext =
    DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles.EntityFrameworkQuerySourceProviderTestDouble.GiasQuerySourceDbContext;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework;

public sealed class EntityFrameworkQuerySourceProviderTests
{
    [Fact]
    public void Constructor_WhenDbContextIsNull_ThrowsArgumentNullException()
    {
        // arrange
        GiasQuerySourceDbContext? nullContext = null;

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                new EntityFrameworkQuerySourceProvider<GiasQuerySourceDbContext>(nullContext!));

        Assert.Equal("dbContext", ex.ParamName);
    }

    [Fact]
    public void GetSource_ReturnsGenericQueryableOfRequestedEntity()
    {
        // arrange
        using GiasQuerySourceDbContext context =
            EntityFrameworkQuerySourceProviderTestDouble.CreateInMemoryContext();
        EntityFrameworkQuerySourceProvider<GiasQuerySourceDbContext> provider = new(context);

        // act
        IQueryable result = provider.GetSource<Establishment>();

        // assert
        IQueryable<Establishment> typedResult =
            Assert.IsType<IQueryable<Establishment>>(result, exactMatch: false);
        Assert.NotNull(typedResult);
    }

    [Fact]
    public void GetSource_DoesNotTrackReturnedEntities()
    {
        // arrange
        Establishment gosforth = new()
        {
            Urn = 108456,
            EstablishmentName = "Gosforth Academy",
            PhaseOfEducation = "Secondary"
        };
        using GiasQuerySourceDbContext context =
            EntityFrameworkQuerySourceProviderTestDouble.CreateInMemoryContext(
                seedEstablishments: [gosforth]);
        EntityFrameworkQuerySourceProvider<GiasQuerySourceDbContext> provider = new(context);

        // act
        IQueryable<Establishment> query =
            Assert.IsType<IQueryable<Establishment>>(
                provider.GetSource<Establishment>(), exactMatch: false);
        List<Establishment> establishments = [.. query];

        // assert
        Assert.Single(establishments);
        Assert.Equal(108456, establishments[0].Urn);
        Assert.Equal(EntityState.Detached, context.Entry(establishments[0]).State);
    }

    [Fact]
    public void GetSource_WhenDatabaseHasMultipleEstablishments_ReturnsAllMatchingQueryable()
    {
        // arrange
        List<Establishment> seeded =
        [
            new() { Urn = 108456, EstablishmentName = "Gosforth Academy", PhaseOfEducation = "Secondary" },
            new() { Urn = 136892, EstablishmentName = "Studio West", PhaseOfEducation = "Secondary" }
        ];
        using GiasQuerySourceDbContext context =
            EntityFrameworkQuerySourceProviderTestDouble.CreateInMemoryContext(
                seedEstablishments: seeded);
        EntityFrameworkQuerySourceProvider<GiasQuerySourceDbContext> provider = new(context);

        // act
        IQueryable<Establishment> query =
            Assert.IsType<IQueryable<Establishment>>(provider.GetSource<Establishment>(), exactMatch: false);
        List<Establishment> establishments = [.. query.OrderBy(e => e.Urn)];

        // assert
        Assert.Equal(2, establishments.Count);
        Assert.Equal(108456, establishments[0].Urn);
        Assert.Equal(136892, establishments[1].Urn);
    }
}
