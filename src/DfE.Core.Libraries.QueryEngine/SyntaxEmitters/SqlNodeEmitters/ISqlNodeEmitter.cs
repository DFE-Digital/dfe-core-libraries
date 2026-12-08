using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;

public interface ISqlNodeEmitter
{
    bool CanEmit(SqlNode node);
    Expression Emit(SqlNode node, SqlNodeEmitterContext context);
}
