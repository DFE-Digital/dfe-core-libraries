namespace DfE.Core.Libraries.QueryEngine.Metadata.Options;

public sealed class Entity
{
    public string Schema { get; set; } = "core";
    public string Table { get; set; } = string.Empty;
    public Dictionary<string, string> Properties { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
