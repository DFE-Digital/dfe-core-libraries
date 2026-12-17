namespace DfE.Core.Libraries.QueryEngine.Metadata;

public interface IEntityMetadataProvider
{
    EntityMetadata Get(Type clrType);
    IReadOnlyList<JoinDescriptor> GetJoinsForNavigationChain(IReadOnlyList<Type> chain);
}
