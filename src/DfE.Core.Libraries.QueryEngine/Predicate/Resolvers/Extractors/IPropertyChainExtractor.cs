using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;

public interface IPropertyChainExtractor
{
    PropertyChainResult Extract(MemberExpression node);
}
