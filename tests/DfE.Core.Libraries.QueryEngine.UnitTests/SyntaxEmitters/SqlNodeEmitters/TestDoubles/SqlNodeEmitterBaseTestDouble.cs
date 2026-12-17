using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class SqlNodeEmitterBaseTestDouble
{
    public sealed record GiasEstablishmentNode : SqlNode
    {
        public int Urn { get; init; }
        public string EstablishmentName { get; init; } = string.Empty;
    }

    public sealed record OtherSqlNode : SqlNode
    {
        public string Marker { get; init; } = string.Empty;
    }

    public sealed class TestSqlNodeEmitter : SqlNodeEmitter<GiasEstablishmentNode>
    {
        private readonly Func<GiasEstablishmentNode, SqlNodeEmitterContext, Expression>? _handler;

        public TestSqlNodeEmitter(
            Func<GiasEstablishmentNode, SqlNodeEmitterContext, Expression>? handler = null)
        {
            _handler = handler;
        }

        public int EmitTypedCallCount { get; private set; }

        public GiasEstablishmentNode? LastNode { get; private set; }

        public SqlNodeEmitterContext? LastContext { get; private set; }

        protected override Expression EmitTyped(GiasEstablishmentNode node, SqlNodeEmitterContext context)
        {
            EmitTypedCallCount++;
            LastNode = node;
            LastContext = context;

            return _handler is not null
                ? _handler(node, context)
                : Expression.Constant(node.Urn, typeof(int));
        }
    }

    public static GiasEstablishmentNode CreateEstablishmentNode(
        int urn = 108456,
        string establishmentName = "Gosforth Academy") =>
        new()
        {
            Urn = urn,
            EstablishmentName = establishmentName
        };

    public static OtherSqlNode CreateOtherNode(string marker = "Other") =>
        new() { Marker = marker };

    public static SqlNodeEmitterContext CreateContext(
        ParameterExpression? parameter = null)
    {
        SqlNodeEmitterContext context =
            (SqlNodeEmitterContext)RuntimeHelpers
                .GetUninitializedObject(typeof(SqlNodeEmitterContext));

        ParameterExpression resolvedParameter =
            parameter ?? Expression.Parameter(typeof(GiasEstablishmentNode), "e");

        SetMemberOrBackingField(context, nameof(SqlNodeEmitterContext.Parameter), resolvedParameter);
        return context;
    }

    public static TestSqlNodeEmitter CreateEmitter(
        Func<GiasEstablishmentNode, SqlNodeEmitterContext, Expression>? handler = null) =>
        new(handler);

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
