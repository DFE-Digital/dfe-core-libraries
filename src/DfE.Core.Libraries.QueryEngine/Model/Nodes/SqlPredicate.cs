namespace DfE.Core.Libraries.QueryEngine.Model.Nodes;

public sealed record SqlPredicate(SqlNode Root) : SqlNode;
