namespace DfE.Core.Libraries.QueryEngine.Projection.Model;

public sealed record TableColumn(
    Type EntityType,
    string Column,
    string Alias,
    string PropertyPath,
    string ProjectedName);
