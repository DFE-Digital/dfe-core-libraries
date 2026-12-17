using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.Builder;

public sealed record SqlQueryPlan(
    SqlSelect Select,
    SqlPredicate? Predicate,
    IReadOnlyList<object?> Parameters,
    IReadOnlyDictionary<Type, string> Aliases);
