namespace DfE.Core.Libraries.QueryEngine.Model.Nodes;

public sealed record SqlProjection(IReadOnlyList<SqlColumn> Columns) : SqlNode;
