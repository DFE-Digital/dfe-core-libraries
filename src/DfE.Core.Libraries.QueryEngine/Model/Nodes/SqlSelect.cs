using DfE.Core.Libraries.QueryEngine.Metadata;

namespace DfE.Core.Libraries.QueryEngine.Model.Nodes;

public sealed record SqlSelect(
        string FromSchema,
        string FromTable,
        string FromAlias,
        SqlProjection Projection,
        IReadOnlyList<JoinDescriptor> Joins,
        SqlPredicate? Where) : SqlNode;
