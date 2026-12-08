using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Extractors;
using DfE.Core.Libraries.QueryEngine.Projection.Model;

namespace DfE.Core.Libraries.QueryEngine.Projection.Resolvers;

public sealed class ColumnResolver : IColumnResolver
{
    private readonly IEntityMetadataProvider _metadata;
    private readonly IPropertyChainExtractor _propertyChainExtractor;

    public ColumnResolver(
        IEntityMetadataProvider metadata,
        IPropertyChainExtractor propertyChainExtractor)
    {
        _metadata = metadata ?? throw new ArgumentNullException(nameof(metadata));
        _propertyChainExtractor = propertyChainExtractor
            ?? throw new ArgumentNullException(nameof(propertyChainExtractor));
    }

    public TableColumn Resolve(MemberExpression node, AliasAllocator allocator)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(allocator);

        PropertyChainResult chainResult = _propertyChainExtractor.Extract(node);

        if (!chainResult.IsSuccess || chainResult.Parameter is null)
        {
            throw new InvalidOperationException(
                "Projection expression must start at a lambda parameter.");
        }

        IReadOnlyList<PropertyInfo> props = chainResult.Properties;

        if (props.Count == 0)
        {
            throw new InvalidOperationException(
                "Projection expression must access at least one property.");
        }

        Type rootType = chainResult.Parameter.Type;
        List<Type> chain = new(props.Count + 1) { rootType };
        Type currentType = rootType;

        foreach (PropertyInfo prop in props)
        {
            PropertyInfo resolved = currentType.GetProperty(prop.Name)
                ?? throw new InvalidOperationException(
                    $"Property '{prop.Name}' not found on type '{currentType.Name}'.");

            currentType = resolved.PropertyType;
            chain.Add(currentType);
        }

        Type finalDeclaringType = chain[^2];
        string finalPropertyName = props[^1].Name;

        EntityMetadata meta = _metadata.Get(finalDeclaringType);

        if (!meta.PropertyToColumn.TryGetValue(finalPropertyName, out string? column) ||
            string.IsNullOrWhiteSpace(column))
        {
            throw new InvalidOperationException(
                $"Column not mapped for property '{finalDeclaringType.Name}.{finalPropertyName}'.");
        }

        string alias = allocator.GetOrCreate(finalDeclaringType);
        string propertyPath = string.Join(".", props.Select(p => p.Name));

        return new TableColumn(
            EntityType: finalDeclaringType,
            Column: column,
            Alias: alias,
            PropertyPath: propertyPath,
            ProjectedName: finalPropertyName);
    }
}
