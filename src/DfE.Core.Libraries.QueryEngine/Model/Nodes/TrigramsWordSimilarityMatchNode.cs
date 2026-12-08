namespace DfE.Core.Libraries.QueryEngine.Model.Nodes;

public sealed record TrigramsWordSimilarityMatchNode(SqlNode ColumnName, SqlNode SearchTerm) : SqlNode;
