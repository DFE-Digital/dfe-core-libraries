using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;

namespace DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

public sealed class ILikeMethodCallStrategy : IMethodCallStrategy
{
    private readonly IMemberPathResolver _memberResolver;

    public ILikeMethodCallStrategy(IMemberPathResolver memberResolver)
    {
        ArgumentNullException.ThrowIfNull(memberResolver);
        _memberResolver = memberResolver;
    }

    public bool CanHandle(MethodCallExpression node) =>
        node.Method.Name == "ILike" &&
        (node.Method.DeclaringType?.Name == "NpgsqlDbFunctionsExtensions" ||
         node.Method.DeclaringType?.FullName == "Microsoft.EntityFrameworkCore.NpgsqlDbFunctionsExtensions");

    public void Execute(
        MethodCallExpression node,
        PredicateBuildContext context,
        Func<Expression, SqlNode?> visitAndGetNode,
        Func<Expression, object?> evaluator)
    {
        if (node.Arguments.Count < 3)
        {
            return;
        }

        Expression columnExpression = node.Arguments[1];
        if (columnExpression is MemberExpression memberExpr)
        {
            _memberResolver.Resolve(memberExpr, context);
        }
        else
        {
            visitAndGetNode(columnExpression);
        }

        SqlNode leftNode = context.CurrentNode!;

        Expression patternExpression = node.Arguments[2];
        object? patternValue = evaluator(patternExpression);

        int paramIndex = context.AddParameter(patternValue);
        SqlNode rightNode = new SqlConstant(patternValue, paramIndex);

        context.CurrentNode = new ILikeMatchNode(leftNode, rightNode);
    }
}
