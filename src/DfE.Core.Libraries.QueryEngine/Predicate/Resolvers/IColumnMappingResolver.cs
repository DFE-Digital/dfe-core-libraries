using System.Linq.Expressions;
using System.Reflection;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;

public interface IColumnMappingResolver
{
    void Resolve(
        ParameterExpression paramExpr,
        IReadOnlyList<PropertyInfo> props,
        PredicateBuildContext context);
}
