namespace DfE.Core.Libraries.QueryEngine.Metadata;

public sealed class EntityMetadataProvider : IEntityMetadataProvider
{
    private readonly Dictionary<Type, EntityMetadata> _entities = [];
    private readonly Dictionary<(Type Left, Type Right), JoinDescriptor> _joins = [];

    public void AddEntity(EntityMetadata meta)
    {
        ArgumentNullException.ThrowIfNull(meta);
        ArgumentNullException.ThrowIfNull(meta.ClrType);

        _entities[meta.ClrType] = meta;
    }

    public void AddJoin(JoinDescriptor join)
    {
        ArgumentNullException.ThrowIfNull(join);
        ArgumentNullException.ThrowIfNull(join.LeftEntity);
        ArgumentNullException.ThrowIfNull(join.RightEntity);

        _joins[(join.LeftEntity, join.RightEntity)] = join;
    }

    public EntityMetadata Get(Type clrType)
    {
        ArgumentNullException.ThrowIfNull(clrType);

        if (_entities.TryGetValue(clrType, out EntityMetadata? metadata))
        {
            return metadata;
        }

        throw new KeyNotFoundException(
            $"Entity metadata has not been registered for CLR type '{clrType.FullName}'.");
    }

    public IReadOnlyList<JoinDescriptor> GetJoinsForNavigationChain(IReadOnlyList<Type> chain)
    {
        ArgumentNullException.ThrowIfNull(chain);

        List<JoinDescriptor> result = [];

        for (int i = 0; i < chain.Count - 1; i++)
        {
            Type left = chain[i];
            Type right = chain[i + 1];

            if (left is null || right is null)
            {
                throw new ArgumentException(
                    "Navigation chain cannot contain null CLR types.",
                    nameof(chain));
            }

            if (_joins.TryGetValue((left, right), out JoinDescriptor? join))
            {
                result.Add(join);
            }
        }

        return result;
    }
}
