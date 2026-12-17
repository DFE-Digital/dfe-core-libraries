using System.Linq.Expressions;
using System.Reflection;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;

public sealed class PropertyChainExtractor : IPropertyChainExtractor
{
    public PropertyChainResult Extract(MemberExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        List<PropertyInfo> props = [];
        Expression? currentExpr = node;

        while (currentExpr is MemberExpression memberExpr)
        {
            if (memberExpr.Member is not PropertyInfo pi)
            {
                return new PropertyChainResult(null, [], false);
            }
            props.Add(pi);
            currentExpr = memberExpr.Expression;
        }

        if (currentExpr is not ParameterExpression paramExpr)
        {
            return new PropertyChainResult(null, [], false);
        }

        props.Reverse();
        return new PropertyChainResult(paramExpr, props, true);
    }
}
