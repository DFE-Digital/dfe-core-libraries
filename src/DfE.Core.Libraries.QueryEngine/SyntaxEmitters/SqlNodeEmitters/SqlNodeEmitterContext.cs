using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;

public sealed record SqlNodeEmitterContext(
    ParameterExpression Parameter,
    Func<SqlNode, Expression> EmitNode);
