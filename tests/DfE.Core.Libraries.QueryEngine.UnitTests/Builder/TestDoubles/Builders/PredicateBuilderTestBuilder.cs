using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;
using DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using System.Diagnostics.CodeAnalysis;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Builder.TestDoubles.Builders;

[ExcludeFromCodeCoverage]
public sealed class PredicateBuilderTestBuilder
{
    private MethodCallStrategyRegistry _strategyRegistry = new([]);
    private IMemberPathResolver _memberPathResolver = MemberPathResolverTestDouble.Mock().Object;
    private IExpressionEvaluator _expressionEvaluator = ExpressionEvaluatorTestDouble.Mock().Object;
    private ISqlOperatorMapper _sqlOperatorMapper = SqlOperatorMapperTestDouble.Mock().Object;

    public PredicateBuilderTestBuilder WithStrategyRegistry(MethodCallStrategyRegistry registry)
    {
        ArgumentNullException.ThrowIfNull(registry);
        _strategyRegistry = registry;
        return this;
    }

    public PredicateBuilderTestBuilder WithMemberPathResolver(IMemberPathResolver resolver)
    {
        ArgumentNullException.ThrowIfNull(resolver);
        _memberPathResolver = resolver;
        return this;
    }

    public PredicateBuilderTestBuilder WithExpressionEvaluator(IExpressionEvaluator evaluator)
    {
        ArgumentNullException.ThrowIfNull(evaluator);
        _expressionEvaluator = evaluator;
        return this;
    }

    public PredicateBuilderTestBuilder WithSqlOperatorMapper(ISqlOperatorMapper mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        _sqlOperatorMapper = mapper;
        return this;
    }

    public PredicateBuilder Build() =>
        new(
            _strategyRegistry,
            _memberPathResolver,
            _expressionEvaluator,
            _sqlOperatorMapper);
}
