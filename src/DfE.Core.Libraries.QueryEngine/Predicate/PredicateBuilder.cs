using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;
using DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;

namespace DfE.Core.Libraries.QueryEngine.Predicate;

public sealed class PredicateBuilder : ExpressionVisitor
{
    private readonly MethodCallStrategyRegistry _methodRegistry;
    private readonly IMemberPathResolver _memberResolver;
    private readonly IExpressionEvaluator _evaluator;
    private readonly ISqlOperatorMapper _operatorMapper;
    private PredicateBuildContext? _context;

    public PredicateBuilder(
        MethodCallStrategyRegistry methodRegistry,
        IMemberPathResolver memberResolver,
        IExpressionEvaluator evaluator,
        ISqlOperatorMapper operatorMapper)
    {
        _methodRegistry = methodRegistry ??
            throw new ArgumentNullException(nameof(methodRegistry));
        _memberResolver = memberResolver ??
            throw new ArgumentNullException(nameof(memberResolver));
        _evaluator = evaluator ??
            throw new ArgumentNullException(nameof(evaluator));
        _operatorMapper = operatorMapper ??
            throw new ArgumentNullException(nameof(operatorMapper));
    }

    public PredicateBuildResult Build(
        Expression body,
        AliasAllocator allocator,
        IEntityMetadataProvider metadata)
    {
        ArgumentNullException.ThrowIfNull(body);
        ArgumentNullException.ThrowIfNull(allocator);
        ArgumentNullException.ThrowIfNull(metadata);

        _context = new PredicateBuildContext(metadata, allocator);

        this.Visit(body);

        if (_context.CurrentNode is null)
        {
            throw new InvalidOperationException("Predicate not built.");
        }

        return new PredicateBuildResult(
            Predicate: new SqlPredicate(_context.CurrentNode),
            Joins: _context.GetUniqueJoins(),
            Aliases: allocator.Snapshot(),
            Parameters: _context.GetParameters());
    }

    protected override Expression VisitBinary(BinaryExpression node)
    {
        Visit(node.Left);
        SqlNode leftNode = _context!.CurrentNode!;

        Visit(node.Right);
        SqlNode rightNode = _context.CurrentNode!;

        string op = _operatorMapper.GetSqlOperator(node.NodeType);
        _context.CurrentNode = new SqlBinary(leftNode, op, rightNode);
        return node;
    }

    protected override Expression VisitMember(MemberExpression node)
    {
        _memberResolver.Resolve(node, _context!);
        return node;
    }

    protected override Expression VisitConstant(ConstantExpression node)
    {
        int index = _context!.AddParameter(node.Value);
        _context.CurrentNode = new SqlConstant(node.Value, index);
        return node;
    }

    protected override Expression VisitMethodCall(MethodCallExpression node)
    {
        _methodRegistry.Execute(
            node,
            _context!,
            expr => { Visit(expr); return _context!.CurrentNode; },
            _evaluator.Evaluate
        );
        return node;
    }
}
