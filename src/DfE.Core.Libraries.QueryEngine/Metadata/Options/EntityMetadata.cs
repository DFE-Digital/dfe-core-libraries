namespace DfE.Core.Libraries.QueryEngine.Metadata.Options;

public sealed class EntityMetadata
{
    public Dictionary<string, Entity> Entities { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public List<Join> Joins { get; set; } = [];
}
