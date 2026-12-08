using System.Diagnostics.CodeAnalysis;
using Microsoft.EntityFrameworkCore;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class EntityFrameworkQuerySourceProviderTestDouble
{
    public sealed class Establishment
    {
        public int Urn { get; set; }
        public string EstablishmentName { get; set; } = string.Empty;
        public string? PhaseOfEducation { get; set; }
    }

    public sealed class GiasQuerySourceDbContext : DbContext
    {
        public GiasQuerySourceDbContext(DbContextOptions<GiasQuerySourceDbContext> options)
            : base(options)
        {
        }

        public DbSet<Establishment> Establishments => Set<Establishment>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Establishment>().HasKey(e => e.Urn);
        }
    }

    public static GiasQuerySourceDbContext CreateInMemoryContext(
        string? databaseName = null,
        IEnumerable<Establishment>? seedEstablishments = null)
    {
        string resolvedName = databaseName ?? Guid.NewGuid().ToString("N");
        DbContextOptions<GiasQuerySourceDbContext> options =
            new DbContextOptionsBuilder<GiasQuerySourceDbContext>()
                .UseInMemoryDatabase(resolvedName)
                .Options;

        GiasQuerySourceDbContext context = new(options);

        if (seedEstablishments is not null)
        {
            context.Establishments.AddRange(seedEstablishments);
            context.SaveChanges();
            context.ChangeTracker.Clear();
        }

        return context;
    }
}
