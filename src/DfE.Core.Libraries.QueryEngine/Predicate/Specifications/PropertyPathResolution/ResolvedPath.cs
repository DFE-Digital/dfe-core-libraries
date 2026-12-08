using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications.PropertyPathResolution;

public sealed record ResolvedPath(
    ParameterExpression RootParameter,
    Expression AccessExpression,
    bool IsCollection,
    ParameterExpression? CollectionElementParameter,
    string? CollectionNavigationName
);
