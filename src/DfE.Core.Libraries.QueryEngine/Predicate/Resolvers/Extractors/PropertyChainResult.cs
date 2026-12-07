using System.Linq.Expressions;
using System.Reflection;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;

public record PropertyChainResult(
    ParameterExpression? Parameter,
    IReadOnlyList<PropertyInfo> Properties,
    bool IsSuccess);
