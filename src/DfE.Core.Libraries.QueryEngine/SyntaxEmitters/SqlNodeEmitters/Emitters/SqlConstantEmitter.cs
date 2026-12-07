using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class SqlConstantEmitter : SqlNodeEmitter<SqlConstant>
{
    protected override Expression EmitTyped(SqlConstant constant, SqlNodeEmitterContext context)
    {
        Type constType = constant.Value?.GetType() ?? typeof(object);
        return Expression.Constant(constant.Value, constType);
    }
}
