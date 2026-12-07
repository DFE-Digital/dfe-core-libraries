using System.Linq.Expressions;
using System.Reflection;

namespace DfE.Core.Libraries.QueryEngine.Projection;

public static class ConfiguredProjectionExpressionBuilder
{
    private const BindingFlags DtoPropertyFlags =
        BindingFlags.Public | BindingFlags.Instance;

    private const BindingFlags EntityPropertyFlags =
        BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase;

    public static Expression<Func<TEntity, TDto>> BuildDynamicProjection<TEntity, TDto>(
        IEnumerable<string> selectedColumns)
        where TDto : new()
    {
        ArgumentNullException.ThrowIfNull(selectedColumns);

        ParameterExpression parameter = Expression.Parameter(typeof(TEntity), "s");
        Type dtoType = typeof(TDto);
        Type entityType = typeof(TEntity);
        HashSet<string> columnSet = new(selectedColumns, StringComparer.OrdinalIgnoreCase);
        List<MemberBinding> bindings = [];

        foreach (PropertyInfo dtoProp in dtoType.GetProperties(DtoPropertyFlags))
        {
            bool isExcludedBySelection =
                columnSet.Count > 0 && !columnSet.Contains(dtoProp.Name);

            if (!dtoProp.CanWrite ||
                isExcludedBySelection){ continue; }

            PropertyInfo? entityProp =
                entityType.GetProperty(dtoProp.Name, EntityPropertyFlags);
            
            if (entityProp?.CanRead != true){ continue; }

            bindings.Add(CreateMemberBinding(parameter, entityProp, dtoProp));
        }

        MemberInitExpression memberInit =
            Expression.MemberInit(Expression.New(dtoType), bindings);

        return Expression.Lambda<Func<TEntity, TDto>>(memberInit, parameter);
    }

    private static MemberBinding CreateMemberBinding(
        ParameterExpression parameter,
        PropertyInfo entityProp,
        PropertyInfo dtoProp)
    {
        MemberExpression propertyAccess =
            Expression.Property(parameter, entityProp);

        Expression assignedValue =
            propertyAccess.Type != dtoProp.PropertyType
                ? Expression.Convert(propertyAccess, dtoProp.PropertyType)
                : propertyAccess;

        return Expression.Bind(dtoProp, assignedValue);
    }
}