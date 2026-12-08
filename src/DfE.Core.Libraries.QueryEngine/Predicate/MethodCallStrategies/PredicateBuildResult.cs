using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.Predicate.MethodCallStrategies;

public sealed record PredicateBuildResult(
    SqlPredicate Predicate,
    IReadOnlyList<JoinDescriptor> Joins,
    IReadOnlyDictionary<Type, string> Aliases,
    IReadOnlyList<object?> Parameters);
