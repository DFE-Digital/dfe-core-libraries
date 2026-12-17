using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.Predicate;

public sealed class PredicateBuildContext
{
    private readonly List<object?> _parameters = [];
    private readonly List<JoinDescriptor> _joins = [];

    public IEntityMetadataProvider Metadata { get; }
    public AliasAllocator Allocator { get; }
    public SqlNode? CurrentNode { get; set; }

    public PredicateBuildContext(
        IEntityMetadataProvider metadata,
        AliasAllocator allocator)
    {
        Metadata = metadata;
        Allocator = allocator;
    }

    public int AddParameter(object? value)
    {
        int index = _parameters.Count;
        _parameters.Add(value);
        return index;
    }

    public void AddJoin(JoinDescriptor joinDescriptor)
    {
        if (!_joins.Any(joinDesc =>
            joinDesc.LeftEntity == joinDescriptor.LeftEntity &&
            joinDesc.RightEntity == joinDescriptor.RightEntity))
        {
            _joins.Add(joinDescriptor);
        }
    }

    public IReadOnlyList<object?> GetParameters() => _parameters;
    public IReadOnlyList<JoinDescriptor> GetUniqueJoins() => [.. _joins.Distinct()];
}
