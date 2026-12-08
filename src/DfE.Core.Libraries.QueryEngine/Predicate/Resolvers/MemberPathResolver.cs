using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;

public sealed class MemberPathResolver : IMemberPathResolver
{
    private readonly IPropertyChainExtractor _extractor;
    private readonly IColumnMappingResolver _columnResolver;
    private readonly IExpressionEvaluator _evaluator;

    public MemberPathResolver(
        IPropertyChainExtractor extractor,
        IColumnMappingResolver columnResolver,
        IExpressionEvaluator evaluator)
    {
        _extractor = extractor ??
            throw new ArgumentNullException(nameof(extractor));
        _columnResolver = columnResolver ??
            throw new ArgumentNullException(nameof(columnResolver));
        _evaluator = evaluator ??
            throw new ArgumentNullException(nameof(evaluator));
    }

    public void Resolve(MemberExpression node, PredicateBuildContext context)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(context);

        PropertyChainResult result = _extractor.Extract(node);

        if (!result.IsSuccess || result.Parameter == null)
        {
            object? value = _evaluator.Evaluate(node);
            int index = context.AddParameter(value);
            context.CurrentNode = new SqlConstant(value, index);
            return;
        }

        _columnResolver.Resolve(result.Parameter, result.Properties, context);
    }
}
