using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;
using DfE.Core.Libraries.QueryEngine.Projection;
using DfE.Core.Libraries.QueryEngine.Projection.Resolvers;
using System.Diagnostics.CodeAnalysis;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Builders;

[ExcludeFromCodeCoverage]
public sealed class ProjectionBuilderTestBuilder
{
    private IEntityMetadataProvider _metadata = EntityMetadataProviderTestDouble.CreateDefaultProvider();
    private AliasAllocator _aliasAllocator = new();
    private PropertyChainExtractor _propertyChainExtractor = new();
    private ColumnResolver? _columnResolver;

    public ProjectionBuilderTestBuilder WithMetadata(IEntityMetadataProvider metadata)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        _metadata = metadata;
        return this;
    }

    public ProjectionBuilderTestBuilder WithAliasAllocator(AliasAllocator aliasAllocator)
    {
        ArgumentNullException.ThrowIfNull(aliasAllocator);
        _aliasAllocator = aliasAllocator;
        return this;
    }

    public ProjectionBuilderTestBuilder WithPropertyChainExtractor(PropertyChainExtractor extractor)
    {
        ArgumentNullException.ThrowIfNull(extractor);
        _propertyChainExtractor = extractor;
        return this;
    }

    public ProjectionBuilderTestBuilder WithColumnResolver(ColumnResolver columnResolver)
    {
        ArgumentNullException.ThrowIfNull(columnResolver);
        _columnResolver = columnResolver;
        return this;
    }

    public ProjectionBuilder Build()
    {
        ColumnResolver resolvedColumnResolver = _columnResolver ?? new ColumnResolver(_metadata, _propertyChainExtractor);
        return new ProjectionBuilder(resolvedColumnResolver, _metadata, _aliasAllocator);
    }
}

