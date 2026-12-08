namespace DfE.Core.Libraries.QueryEngine.Metadata;

public sealed record EntityMetadata
{
    public Type ClrType { get; init; } = typeof(object);
    public string Schema { get; init; } = "core";
    public string Table { get; init; } = string.Empty;
    public IReadOnlyDictionary<string, string> PropertyToColumn { get; init; } =
        new Dictionary<string, string>();
}
