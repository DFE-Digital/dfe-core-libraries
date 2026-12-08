using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class EntityFrameworkQueryEngineTestDouble
{
    public sealed class EmptyDbContext : DbContext
    {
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
    }

    public sealed class GiasEstablishmentSpecification : ISpecification<Establishment>
    {
        private static readonly Expression<Func<Establishment, bool>> PredicateExpression =
            establishment => establishment.Urn > 0;

        private static readonly Func<Establishment, bool> CompiledPredicate =
            PredicateExpression.Compile();

        public bool IsSatisfiedBy(Establishment candidate) =>
            CompiledPredicate(candidate);

        public Expression<Func<Establishment, bool>> ToExpression() =>
            PredicateExpression;
    }

    public sealed class NonGenericQueryable : IQueryable
    {
        public Type ElementType => typeof(object);

        public Expression Expression => Expression.Constant(this);

        public IQueryProvider Provider => throw new NotImplementedException();

        public IEnumerator GetEnumerator() => Array.Empty<object>().GetEnumerator();
    }

    public static ISpecification<Establishment> CreateSpecification() =>
        new GiasEstablishmentSpecification();

    public static Mock<IQuerySourceProvider<IQueryable>> CreateSourceProviderMock() =>
        new(MockBehavior.Strict);

    public static Mock<IQuerySourceProvider<IQueryable>> CreateSourceProviderMockFor<TEntity>(
        IQueryable sourceToReturn)
        where TEntity : class
    {
        Mock<IQuerySourceProvider<IQueryable>> mock = CreateSourceProviderMock();
        mock
            .Setup(provider => provider.GetSource<TEntity>())
            .Returns(sourceToReturn)
            .Verifiable();
        return mock;
    }

    public static Mock<ILinqSyntaxEmitter> CreateSyntaxEmitterMock() =>
        new(MockBehavior.Strict);

    public static Mock<ILinqSyntaxEmitter> CreateSyntaxEmitterMockForQueryWithPredicate<TEntity, TProjection>(
        IQueryable<TEntity> expectedSource,
        SqlPredicate expectedPredicate,
        SqlProjection expectedProjection,
        IQueryable<TProjection> resultToReturn)
    {
        Mock<ILinqSyntaxEmitter> mock = CreateSyntaxEmitterMock();
        mock
            .Setup(emitter => emitter.EmitQuery<TEntity, TProjection>(
                expectedSource,
                expectedPredicate,
                expectedProjection))
            .Returns(resultToReturn)
            .Verifiable();
        return mock;
    }

    public static Mock<ILinqSyntaxEmitter> CreateSyntaxEmitterMockForProjectionOnly<TEntity, TProjection>(
        IQueryable<TEntity> expectedSource,
        SqlProjection expectedProjection,
        IQueryable<TProjection> resultToReturn)
    {
        Mock<ILinqSyntaxEmitter> mock = CreateSyntaxEmitterMock();
        mock
            .Setup(emitter => emitter.EmitQuery<TEntity, TProjection>(
                expectedSource,
                expectedProjection))
            .Returns(resultToReturn)
            .Verifiable();
        return mock;
    }
}
