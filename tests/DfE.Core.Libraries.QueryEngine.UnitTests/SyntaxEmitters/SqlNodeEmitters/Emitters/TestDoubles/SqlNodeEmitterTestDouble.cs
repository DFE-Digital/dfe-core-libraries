using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class SqlNodeEmitterTestDouble
{
    public sealed class GiasEstablishment
    {
        public int Urn { get; set; }
        public string EstablishmentName { get; set; } = string.Empty;
        public string? PhaseOfEducation { get; set; }
    }

    public sealed record GiasNodeStub : SqlNode
    {
        public string Label { get; init; } = string.Empty;
    }

    public static ILikeMatchNode CreateILikeMatchNode(
        SqlNode? columnName = null,
        SqlNode? searchTerm = null)
    {
        ILikeMatchNode node =
            (ILikeMatchNode)RuntimeHelpers.GetUninitializedObject(typeof(ILikeMatchNode));

        SqlNode resolvedColumn =
            columnName ?? new GiasNodeStub { Label = nameof(GiasEstablishment.EstablishmentName) };
        SqlNode resolvedTerm =
            searchTerm ?? new GiasNodeStub { Label = "%Academy%" };

        SetMemberOrBackingField(node, nameof(ILikeMatchNode.ColumnName), resolvedColumn);
        SetMemberOrBackingField(node, nameof(ILikeMatchNode.SearchTerm), resolvedTerm);

        return node;
    }

    public static SqlBinary CreateBinaryNode(
        string op,
        SqlNode? left = null,
        SqlNode? right = null)
    {
        SqlBinary node =
            (SqlBinary)RuntimeHelpers.GetUninitializedObject(typeof(SqlBinary));

        SqlNode resolvedLeft =
            left ?? new GiasNodeStub { Label = nameof(GiasEstablishment.EstablishmentName) };
        SqlNode resolvedRight =
            right ?? new GiasNodeStub { Label = "%Gosforth%" };

        SetMemberOrBackingField(node, nameof(SqlBinary.Operator), op);
        SetMemberOrBackingField(node, nameof(SqlBinary.Left), resolvedLeft);
        SetMemberOrBackingField(node, nameof(SqlBinary.Right), resolvedRight);

        return node;
    }

    public static SqlColumn CreateColumnNode(string? propertyPath = null)
    {
        SqlColumn node =
            (SqlColumn)RuntimeHelpers
                .GetUninitializedObject(typeof(SqlColumn));

        string resolvedPath =
            propertyPath ?? nameof(GiasEstablishment.EstablishmentName);

        SetMemberOrBackingField(node, nameof(SqlColumn.PropertyPath), resolvedPath);

        return node;
    }

    public static SqlConstant CreateConstantNode(object? value = null)
    {
        SqlConstant node =
            (SqlConstant)RuntimeHelpers
                .GetUninitializedObject(typeof(SqlConstant));

        SetMemberOrBackingField(node, nameof(SqlConstant.Value), value);

        return node;
    }

    public static SqlNodeEmitterContext CreateContext(
        Func<SqlNode, Expression>? emitNodeHandler = null,
        ParameterExpression? parameter = null)
    {
        SqlNodeEmitterContext context =
            (SqlNodeEmitterContext)RuntimeHelpers
                .GetUninitializedObject(typeof(SqlNodeEmitterContext));

        ParameterExpression resolvedParameter =
            parameter ?? Expression.Parameter(typeof(GiasEstablishment), "e");

        SetMemberOrBackingField(context, nameof(SqlNodeEmitterContext.Parameter), resolvedParameter);

        if (emitNodeHandler is not null)
        {
            ConfigureEmitNodeDelegate(context, emitNodeHandler);
        }

        return context;
    }

    public static TrigramsWordSimilarityMatchNode CreateTrigramsWordSimilarityMatchNode(
        SqlNode? columnName = null,
        SqlNode? searchTerm = null)
    {
        TrigramsWordSimilarityMatchNode node =
            (TrigramsWordSimilarityMatchNode)RuntimeHelpers.GetUninitializedObject(
                typeof(TrigramsWordSimilarityMatchNode));

        SqlNode resolvedColumn =
            columnName ?? new GiasNodeStub { Label = nameof(GiasEstablishment.EstablishmentName) };
        SqlNode resolvedTerm =
            searchTerm ?? new GiasNodeStub { Label = "Gosforth Academy" };

        SetMemberOrBackingField(node, nameof(TrigramsWordSimilarityMatchNode.ColumnName), resolvedColumn);
        SetMemberOrBackingField(node, nameof(TrigramsWordSimilarityMatchNode.SearchTerm), resolvedTerm);

        return node;
    }

    private static void ConfigureEmitNodeDelegate(
        SqlNodeEmitterContext context,
        Func<SqlNode, Expression> handler)
    {
        foreach (FieldInfo field in typeof(SqlNodeEmitterContext).GetFields(
                     BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
        {
            if (field.FieldType == typeof(Func<SqlNode, Expression>))
            {
                field.SetValue(context, handler);
                return;
            }
        }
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
