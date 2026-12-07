namespace DfE.Core.Libraries.QueryEngine.Model.Nodes;

public sealed record SqlColumn(
        string Alias,
        string Schema,
        string Table,
        string Column,
        string PropertyPath,
        string? ProjectedName) : SqlNode;
