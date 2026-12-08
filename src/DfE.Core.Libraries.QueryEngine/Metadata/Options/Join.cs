namespace DfE.Core.Libraries.QueryEngine.Metadata.Options;

public sealed class Join
{
    public string LeftEntity { get; set; } = string.Empty;
    public string RightEntity { get; set; } = string.Empty;
    public string LeftColumn { get; set; } = string.Empty;
    public string RightColumn { get; set; } = string.Empty;
    public string JoinType { get; set; } = "LEFT";
}
