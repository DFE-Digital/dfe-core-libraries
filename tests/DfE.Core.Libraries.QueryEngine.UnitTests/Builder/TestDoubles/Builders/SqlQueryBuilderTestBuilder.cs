using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;
using DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;
using DfE.Core.Libraries.QueryEngine.Projection;
using DfE.Core.Libraries.QueryEngine.Projection.Resolvers;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Builders;

[ExcludeFromCodeCoverage]
public sealed class SqlQueryBuilderTestBuilder
{
    private IEntityMetadataProvider _metadata = EntityMetadataProviderTestDouble.CreateDefaultProvider();
    private AliasAllocator _aliasAllocator = new();
    private ProjectionBuilder? _projectionBuilder;
    private PredicateBuilder? _predicateBuilder;
    private IMemberPathResolver? _memberPathResolver;
    private IExpressionEvaluator? _expressionEvaluator;
    private ISqlOperatorMapper? _sqlOperatorMapper;

    public SqlQueryBuilderTestBuilder WithMetadata(IEntityMetadataProvider metadata)
    {
        ArgumentNullException.ThrowIfNull(metadata);
        _metadata = metadata;
        return this;
    }

    public SqlQueryBuilderTestBuilder WithAliasAllocator(AliasAllocator aliasAllocator)
    {
        ArgumentNullException.ThrowIfNull(aliasAllocator);
        _aliasAllocator = aliasAllocator;
        return this;
    }

    public SqlQueryBuilderTestBuilder WithProjectionBuilder(ProjectionBuilder projectionBuilder)
    {
        ArgumentNullException.ThrowIfNull(projectionBuilder);
        _projectionBuilder = projectionBuilder;
        return this;
    }

    public SqlQueryBuilderTestBuilder WithPredicateBuilder(PredicateBuilder predicateBuilder)
    {
        ArgumentNullException.ThrowIfNull(predicateBuilder);
        _predicateBuilder = predicateBuilder;
        return this;
    }

    public SqlQueryBuilderTestBuilder WithMemberPathResolver(IMemberPathResolver memberPathResolver)
    {
        ArgumentNullException.ThrowIfNull(memberPathResolver);
        _memberPathResolver = memberPathResolver;
        return this;
    }

    public SqlQueryBuilderTestBuilder WithExpressionEvaluator(IExpressionEvaluator expressionEvaluator)
    {
        ArgumentNullException.ThrowIfNull(expressionEvaluator);
        _expressionEvaluator = expressionEvaluator;
        return this;
    }

    public SqlQueryBuilderTestBuilder WithSqlOperatorMapper(ISqlOperatorMapper sqlOperatorMapper)
    {
        ArgumentNullException.ThrowIfNull(sqlOperatorMapper);
        _sqlOperatorMapper = sqlOperatorMapper;
        return this;
    }

    public SqlQueryBuilder Build()
    {
        ProjectionBuilder resolvedProjectionBuilder = _projectionBuilder ?? CreateProjectionBuilder();
        PredicateBuilder resolvedPredicateBuilder = _predicateBuilder ?? CreatePredicateBuilder();

        return new SqlQueryBuilder(
            _metadata,
            resolvedProjectionBuilder,
            _aliasAllocator,
            resolvedPredicateBuilder);
    }

    private ProjectionBuilder CreateProjectionBuilder()
    {
        PropertyChainExtractor extractor = new();
        ColumnResolver columnResolver = new(_metadata, extractor);
        return new ProjectionBuilder(columnResolver, _metadata, _aliasAllocator);
    }

    private PredicateBuilder CreatePredicateBuilder()
    {
        MethodCallStrategyRegistry registry = new([]);
        IMemberPathResolver resolver = _memberPathResolver ?? MemberPathResolverTestDouble.Mock().Object;
        IExpressionEvaluator evaluator = _expressionEvaluator ?? ExpressionEvaluatorTestDouble.Mock().Object;
        ISqlOperatorMapper mapper = _sqlOperatorMapper ?? SqlOperatorMapperTestDouble.Mock().Object;

        return new PredicateBuilder(registry, resolver, evaluator, mapper);
    }
}
