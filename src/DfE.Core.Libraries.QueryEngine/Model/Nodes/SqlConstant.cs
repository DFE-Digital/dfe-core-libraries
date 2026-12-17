namespace DfE.Core.Libraries.QueryEngine.Model.Nodes;

public sealed record SqlConstant(object? Value, int ParameterIndex) : SqlNode;
