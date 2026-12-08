using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;

public sealed class ColumnMappingResolver : IColumnMappingResolver
{
    public void Resolve(
        ParameterExpression paramExpr,
        IReadOnlyList<PropertyInfo> props,
        PredicateBuildContext context)
    {
        ArgumentNullException.ThrowIfNull(paramExpr);
        ArgumentNullException.ThrowIfNull(props);
        ArgumentNullException.ThrowIfNull(context);

        List<Type> fullChain = [paramExpr.Type];
        Type currentType = paramExpr.Type;

        foreach (PropertyInfo p in props)
        {
            PropertyInfo resolved = currentType.GetProperty(p.Name)
                ?? throw new InvalidOperationException(
                    $"Property {p.Name} not found on {currentType.Name}");

            currentType = resolved.PropertyType;
            fullChain.Add(currentType);
        }

        List<Type> navChain = [.. fullChain.Where(t => !t.IsValueType && t != typeof(string))];

        if (navChain.Count > 1)
        {
            foreach (JoinDescriptor jd in
                context.Metadata.GetJoinsForNavigationChain(navChain))
            {
                context.AddJoin(jd);
            }
        }

        Type finalDeclaringType = navChain[^1];
        string finalPropertyName = props[^1].Name;

        EntityMetadata meta = context.Metadata.Get(finalDeclaringType);

        if (!meta.PropertyToColumn.TryGetValue(finalPropertyName, out string? column))
        {
            throw new InvalidOperationException(
                $"Column not mapped: {finalDeclaringType.Name}.{finalPropertyName}");
        }

        string alias = context.Allocator.GetOrCreate(finalDeclaringType);
        string propertyPath = string.Join(".", props.Select(p => p.Name));

        context.CurrentNode = new SqlColumn(alias, meta.Schema, meta.Table, column, propertyPath, null);
    }
}
