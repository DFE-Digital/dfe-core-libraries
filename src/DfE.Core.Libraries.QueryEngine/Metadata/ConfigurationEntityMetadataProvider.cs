using DfE.Core.Libraries.QueryEngine.Metadata.Options;
using DfE.Core.Libraries.QueryEngine.Metadata.Resolvers;
using Microsoft.Extensions.Options;

namespace DfE.Core.Libraries.QueryEngine.Metadata;

public sealed class ConfigurationEntityMetadataProvider : IEntityMetadataProvider
{
    private readonly EntityMetadataProvider _innerProvider;
    private readonly IClrTypeResolver _clrTypeResolver;

    public ConfigurationEntityMetadataProvider(
        EntityMetadataProvider innerProvider,
        IOptions<Options.EntityMetadata> optionsAccessor,
        IClrTypeResolver clrTypeResolver)
    {
        _innerProvider = innerProvider ??
            throw new ArgumentNullException(nameof(innerProvider));

        ArgumentNullException.ThrowIfNull(optionsAccessor);
        _clrTypeResolver = clrTypeResolver ??
            throw new ArgumentNullException(nameof(clrTypeResolver));

        Options.EntityMetadata options = optionsAccessor.Value ??
            throw new InvalidOperationException(
                "Entity metadata configuration cannot be null.");

        if (options.Entities is not null)
        {
            foreach (KeyValuePair<string, Entity> entry in options.Entities)
            {
                string typeName = entry.Key;
                Entity config = entry.Value ??
                    throw new InvalidOperationException(
                        $"Entity configuration '{typeName}' cannot be null.");

                ArgumentNullException.ThrowIfNull(config);
                ArgumentNullException.ThrowIfNullOrWhiteSpace(config.Schema);
                ArgumentNullException.ThrowIfNullOrWhiteSpace(config.Table);

                Type clrType = _clrTypeResolver.Resolve(typeName) ??
                    throw new InvalidOperationException(
                        $"Could not resolve CLR type for entity name '{typeName}' specified in metadata configuration.");

                EntityMetadata metadata = new()
                {
                    ClrType = clrType,
                    Schema = config.Schema,
                    Table = config.Table,
                    PropertyToColumn = config.Properties is null
                        ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                        : new Dictionary<string, string>(config.Properties, StringComparer.OrdinalIgnoreCase)
                };

                _innerProvider.AddEntity(metadata);
            }
        }

        if (options.Joins is not null)
        {
            foreach (Join joinConfig in options.Joins)
            {
                ArgumentNullException.ThrowIfNull(joinConfig);
                ArgumentNullException.ThrowIfNullOrWhiteSpace(joinConfig.LeftColumn);
                ArgumentNullException.ThrowIfNullOrWhiteSpace(joinConfig.RightColumn);
                ArgumentNullException.ThrowIfNullOrWhiteSpace(joinConfig.JoinType);

                Type leftType = _clrTypeResolver.Resolve(joinConfig.LeftEntity) ??
                    throw new InvalidOperationException(
                        $"Could not resolve LeftEntity CLR type '{joinConfig.LeftEntity}' in join configuration.");

                Type rightType = _clrTypeResolver.Resolve(joinConfig.RightEntity) ??
                    throw new InvalidOperationException(
                        $"Could not resolve RightEntity CLR type '{joinConfig.RightEntity}' in join configuration.");

                _innerProvider.AddJoin(new JoinDescriptor
                {
                    LeftEntity = leftType,
                    RightEntity = rightType,
                    LeftColumn = joinConfig.LeftColumn,
                    RightColumn = joinConfig.RightColumn,
                    JoinType = joinConfig.JoinType
                });
            }
        }
    }

    public EntityMetadata Get(Type clrType) => _innerProvider.Get(clrType);

    public IReadOnlyList<JoinDescriptor> GetJoinsForNavigationChain(IReadOnlyList<Type> chain) =>
        _innerProvider.GetJoinsForNavigationChain(chain);
}
