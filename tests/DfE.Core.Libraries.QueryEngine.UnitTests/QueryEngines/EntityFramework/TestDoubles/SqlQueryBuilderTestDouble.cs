using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using Moq;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.QueryEngines.EntityFramework.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class SqlQueryBuilderTestDouble
{
    public static Mock<ISqlQueryBuilder> Mock() =>
        new(MockBehavior.Strict);

    public static SqlSelect CreateSelect(SqlProjection? projection = null)
    {
        SqlSelect select =
            (SqlSelect)RuntimeHelpers.GetUninitializedObject(typeof(SqlSelect));

        SqlProjection resolvedProjection =
            projection ?? new SqlProjection([]);

        SetMemberOrBackingField(select, nameof(SqlSelect.Projection), resolvedProjection);
        return select;
    }

    public static SqlPredicate CreatePredicate(SqlNode? node = null)
    {
        SqlPredicate predicate =
            (SqlPredicate)RuntimeHelpers.GetUninitializedObject(typeof(SqlPredicate));
        
        SqlNode resolvedNode =
            node ?? CreateConcreteSqlNode();

        foreach (PropertyInfo prop in typeof(SqlPredicate).GetProperties(
                     BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
        {
            if (typeof(SqlNode).IsAssignableFrom(prop.PropertyType))
            {
                SetMemberOrBackingField(predicate, prop.Name, resolvedNode);
            }
        }

        return predicate;
    }

    public static SqlQueryPlan CreatePlan(
        SqlSelect? select = null,
        SqlPredicate? predicate = null,
        IReadOnlyList<object?>? parameters = null,
        IReadOnlyDictionary<Type, string>? aliases = null) =>
        new(
            Select: select ?? CreateSelect(),
            Predicate: predicate,
            Parameters: parameters ?? [],
            Aliases: aliases ?? new Dictionary<Type, string>());

    public static Mock<ISqlQueryBuilder> MockForBuildWithSpec<TEntity, TProjection>(
        ISpecification<TEntity> spec,
        Expression<Func<TEntity, TProjection>> projection,
        SqlQueryPlan planToReturn)
        where TEntity : class
    {
        Mock<ISqlQueryBuilder> mock = Mock();
        
        mock
            .Setup(b => b.Build(spec, projection))
            .Returns(planToReturn)
            .Verifiable();
        
        return mock;
    }

    public static Mock<ISqlQueryBuilder> MockForBuildProjectionOnly<TEntity, TProjection>(
        Expression<Func<TEntity, TProjection>> projection,
        SqlQueryPlan planToReturn)
        where TEntity : class
    {
        Mock<ISqlQueryBuilder> mock = Mock();
        
        mock
            .Setup(b => b.Build(projection))
            .Returns(planToReturn)
            .Verifiable();
        
        return mock;
    }

    private static SqlNode CreateConcreteSqlNode()
    {
        Type? concreteNodeType = typeof(SqlNode).Assembly
            .GetTypes()
            .FirstOrDefault(t =>
                !t.IsAbstract &&
                !t.IsInterface
                && typeof(SqlNode).IsAssignableFrom(t));

        return concreteNodeType is null
            ? throw new InvalidOperationException(
                $"No concrete {nameof(SqlNode)} subtype found in {typeof(SqlNode).Assembly.GetName().Name}.")
            : (SqlNode)RuntimeHelpers.GetUninitializedObject(concreteNodeType);
    }

    private static void SetMemberOrBackingField<TTarget, TValue>(
        TTarget target,
        string memberName,
        TValue value)
        where TTarget : notnull
    {
        PropertyInfo? prop = typeof(TTarget).GetProperty(
            memberName,
            BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

        if (prop?.CanWrite == true)
        {
            prop.SetValue(target, value);
            return;
        }

        FieldInfo? backingField = typeof(TTarget).GetField(
            $"<{memberName}>k__BackingField",
            BindingFlags.Instance | BindingFlags.NonPublic);

        backingField?.SetValue(target, value);
    }
}