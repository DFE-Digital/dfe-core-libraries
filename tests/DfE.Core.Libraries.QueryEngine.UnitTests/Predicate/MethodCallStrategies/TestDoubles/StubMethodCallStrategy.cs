using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies.TestDoubles;

[ExcludeFromCodeCoverage]
internal sealed class StubMethodCallStrategy : IMethodCallStrategy
{
    private readonly Func<MethodCallExpression, bool> _canHandlePredicate;
    private readonly Action<
        MethodCallExpression,
        PredicateBuildContext,
        Func<Expression, SqlNode?>,
        Func<Expression, object?>>? _executeHandler;

    public StubMethodCallStrategy(
        bool canHandle,
        Action<
            MethodCallExpression,
            PredicateBuildContext,
            Func<Expression, SqlNode?>,
            Func<Expression, object?>>? executeHandler = null)
        : this(_ => canHandle, executeHandler)
    {
    }

    public StubMethodCallStrategy(
        Func<MethodCallExpression, bool> canHandlePredicate,
        Action<
            MethodCallExpression,
            PredicateBuildContext,
            Func<Expression, SqlNode?>,
            Func<Expression, object?>>? executeHandler = null)
    {
        ArgumentNullException.ThrowIfNull(canHandlePredicate);
        _canHandlePredicate = canHandlePredicate;
        _executeHandler = executeHandler;
    }

    public int CanHandleCallCount { get; private set; }

    public MethodCallExpression? LastCanHandleNode { get; private set; }

    public int ExecuteCallCount { get; private set; }

    public MethodCallExpression? LastExecutedNode { get; private set; }

    public PredicateBuildContext? LastContext { get; private set; }

    public Func<Expression, SqlNode?>? LastVisitAndGetNode { get; private set; }

    public Func<Expression, object?>? LastEvaluator { get; private set; }

    public bool CanHandle(MethodCallExpression node)
    {
        CanHandleCallCount++;
        LastCanHandleNode = node;
        return _canHandlePredicate(node);
    }

    public void Execute(
        MethodCallExpression node,
        PredicateBuildContext context,
        Func<Expression, SqlNode?> visitAndGetNode,
        Func<Expression, object?> evaluator)
    {
        ExecuteCallCount++;
        LastExecutedNode = node;
        LastContext = context;
        LastVisitAndGetNode = visitAndGetNode;
        LastEvaluator = evaluator;

        _executeHandler?.Invoke(node, context, visitAndGetNode, evaluator);
    }
}
