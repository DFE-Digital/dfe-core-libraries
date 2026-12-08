namespace DfE.Core.Libraries.QueryEngine.Model.Nodes;

public sealed record ILikeMatchNode(SqlNode ColumnName, SqlNode SearchTerm) : SqlNode;
