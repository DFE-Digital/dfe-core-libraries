using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using Microsoft.EntityFrameworkCore;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class ILikeMatchNodeEmitter : SqlNodeEmitter<ILikeMatchNode>
{
    private static readonly MethodInfo ILikeMethod =
        typeof(NpgsqlDbFunctionsExtensions).GetMethod(
            nameof(NpgsqlDbFunctionsExtensions.ILike),
            [typeof(DbFunctions), typeof(string), typeof(string)])
        ?? throw new InvalidOperationException("Npgsql ILike method not found.");

    protected override Expression EmitTyped(ILikeMatchNode ilike, SqlNodeEmitterContext context)
    {
        Expression left = context.EmitNode(ilike.ColumnName);
        Expression right = context.EmitNode(ilike.SearchTerm);
        return Expression.Call(ILikeMethod, Expression.Constant(EF.Functions), left, right);
    }
}
