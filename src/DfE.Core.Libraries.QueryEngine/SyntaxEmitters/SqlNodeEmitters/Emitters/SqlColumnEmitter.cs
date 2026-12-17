using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class SqlColumnEmitter : SqlNodeEmitter<SqlColumn>
{
    protected override Expression EmitTyped(SqlColumn column, SqlNodeEmitterContext context)
    {
        ArgumentNullException.ThrowIfNull(column);
        ArgumentNullException.ThrowIfNull(context);

        return PropertyPathExpressionBuilder.BuildPropertyAccess(context.Parameter, column.PropertyPath);
    }
}
