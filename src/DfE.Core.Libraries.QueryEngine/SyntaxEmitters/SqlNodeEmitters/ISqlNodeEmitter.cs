using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;

public interface ISqlNodeEmitter
{
    bool CanEmit(SqlNode node);
    Expression Emit(SqlNode node, SqlNodeEmitterContext context);
}
