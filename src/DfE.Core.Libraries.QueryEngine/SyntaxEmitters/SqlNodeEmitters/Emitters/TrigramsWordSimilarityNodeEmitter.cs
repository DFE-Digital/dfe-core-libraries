using System.Linq.Expressions;
using System.Reflection;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using Microsoft.EntityFrameworkCore;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class TrigramsWordSimilarityNodeEmitter : SqlNodeEmitter<TrigramsWordSimilarityMatchNode>
{
    private static readonly MethodInfo SimilarityMethod =
        typeof(NpgsqlTrigramsDbFunctionsExtensions).GetMethod(
            nameof(NpgsqlTrigramsDbFunctionsExtensions.TrigramsWordSimilarity),
            [typeof(DbFunctions), typeof(string), typeof(string)])
        ?? throw new InvalidOperationException("Npgsql TrigramsWordSimilarity method not found.");

    protected override Expression EmitTyped(TrigramsWordSimilarityMatchNode node, SqlNodeEmitterContext context)
    {
        Expression left = context.EmitNode(node.ColumnName);
        Expression right = context.EmitNode(node.SearchTerm);
        return Expression.Call(SimilarityMethod, Expression.Constant(EF.Functions), left, right);
    }
}
