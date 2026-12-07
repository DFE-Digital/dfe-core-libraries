namespace DfE.Core.Libraries.QueryEngine.Model.Nodes;

public sealed record SqlBinary(SqlNode Left, string Operator, SqlNode Right) : SqlNode;
