using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;

public abstract class SqlNodeEmitter<TNode> : ISqlNodeEmitter where TNode : SqlNode
{
    public bool CanEmit(SqlNode node) => node is TNode;

    public Expression Emit(SqlNode node, SqlNodeEmitterContext context)
    {
        ArgumentNullException.ThrowIfNull(node);
        ArgumentNullException.ThrowIfNull(context);

        return EmitTyped((TNode)node, context);
    }
        
    protected abstract Expression EmitTyped(TNode node, SqlNodeEmitterContext context);
}