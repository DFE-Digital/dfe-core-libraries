using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;

public sealed record SqlNodeEmitterContext(
    ParameterExpression Parameter,
    Func<SqlNode, Expression> EmitNode);