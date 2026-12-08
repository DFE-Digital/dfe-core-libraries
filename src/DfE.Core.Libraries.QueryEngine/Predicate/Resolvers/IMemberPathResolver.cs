using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;

public interface IMemberPathResolver
{
    void Resolve(
        MemberExpression node,
        PredicateBuildContext context);
}
