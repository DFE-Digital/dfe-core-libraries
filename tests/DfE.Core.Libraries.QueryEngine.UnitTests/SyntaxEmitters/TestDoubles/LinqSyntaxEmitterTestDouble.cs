using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class LinqSyntaxEmitterTestDouble
{
    public sealed class GiasEstablishment
    {
        public int Urn { get; set; }
        public int? Ukprn { get; set; }
        public string EstablishmentName { get; set; } = string.Empty;
        public GiasLocalAuthority? LocalAuthority { get; set; }
    }

    public sealed class GiasLocalAuthority
    {
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public sealed class GiasEstablishmentSummaryDto
    {
        public int SchoolUrn { get; set; }
        public string SchoolName { get; set; } = string.Empty;
        public string? AuthorityName { get; set; }
    }

    public sealed record GiasNodeStub : SqlNode
    {
        public string Label { get; init; } = string.Empty;
    }

    public sealed record UnsupportedSqlNode : SqlNode
    {
        public string Info { get; init; } = string.Empty;
    }

    public static SqlPredicate CreatePredicate(SqlNode? root = null)
    {
        SqlPredicate predicate =
            (SqlPredicate)RuntimeHelpers.GetUninitializedObject(typeof(SqlPredicate));
        SqlNode resolvedRoot = root ?? new GiasNodeStub { Label = "Urn > 0" };

        SetMemberOrBackingField(predicate, nameof(SqlPredicate.Root), resolvedRoot);
        return predicate;
    }

    public static SqlProjection CreateProjection(params SqlColumn[] columns)
    {
        SqlProjection projection =
            (SqlProjection)RuntimeHelpers.GetUninitializedObject(typeof(SqlProjection));
        IReadOnlyList<SqlColumn> resolvedColumns = columns;

        SetMemberOrBackingField(projection, nameof(SqlProjection.Columns), resolvedColumns);
        return projection;
    }

    public static SqlColumn CreateColumn(
        string propertyPath,
        string? projectedName = null)
    {
        SqlColumn column =
            (SqlColumn)RuntimeHelpers.GetUninitializedObject(typeof(SqlColumn));

        SetMemberOrBackingField(column, nameof(SqlColumn.PropertyPath), propertyPath);
        SetMemberOrBackingField(column, nameof(SqlColumn.ProjectedName), projectedName!);

        return column;
    }

    public static Mock<ISqlNodeEmitter> CreateNodeEmitterMock(
        Func<SqlNode, bool> canEmitPredicate,
        Func<SqlNode, SqlNodeEmitterContext, Expression>? emitHandler = null)
    {
        Mock<ISqlNodeEmitter> mock = new(MockBehavior.Strict);

        mock
            .Setup(emitter => emitter.CanEmit(It.IsAny<SqlNode>()))
            .Returns((SqlNode node) => canEmitPredicate(node));

        if (emitHandler is not null)
        {
            mock
                .Setup(emitter => emitter.Emit(
                    It.IsAny<SqlNode>(),
                    It.IsAny<SqlNodeEmitterContext>()))
                .Returns((SqlNode node, SqlNodeEmitterContext context) => emitHandler(node, context));
        }

        return mock;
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
