namespace DfE.Core.Libraries.QueryEngine.Model.Nodes;

public sealed record SqlFunction(string Name, IReadOnlyList<SqlNode> Arguments) : SqlNode;
