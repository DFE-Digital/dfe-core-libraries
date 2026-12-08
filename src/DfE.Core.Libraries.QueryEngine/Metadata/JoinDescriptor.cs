namespace DfE.Core.Libraries.QueryEngine.Metadata;

public sealed record JoinDescriptor
{
    public Type LeftEntity { get; init; } = typeof(object);
    public Type RightEntity { get; init; } = typeof(object);
    public string LeftColumn { get; init; } = string.Empty;
    public string RightColumn { get; init; } = string.Empty;
    public string JoinType { get; init; } = "LEFT";
}
