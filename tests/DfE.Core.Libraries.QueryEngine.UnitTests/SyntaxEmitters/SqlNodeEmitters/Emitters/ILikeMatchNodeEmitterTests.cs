using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;
using DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles;
using Microsoft.EntityFrameworkCore;
using GiasNodeStub =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles.SqlNodeEmitterTestDouble.GiasNodeStub;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class ILikeMatchNodeEmitterTests
{
    [Fact]
    public void Emit_WhenNodeIsNull_ThrowsArgumentNullException()
    {
        // arrange
        ILikeMatchNodeEmitter emitter = new();
        SqlNodeEmitterContext context = SqlNodeEmitterTestDouble.CreateContext();

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            emitter.Emit(null!, context));
    }

    [Fact]
    public void Emit_WhenContextIsNull_ThrowsArgumentNullException()
    {
        // arrange
        ILikeMatchNodeEmitter emitter = new();
        ILikeMatchNode node = SqlNodeEmitterTestDouble.CreateILikeMatchNode();

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            emitter.Emit(node, null!));
    }

    [Fact]
    public void Emit_ValidNodeAndContext_EmitsNpgsqlILikeCallWithEfFunctionsAndEmittedArguments()
    {
        // arrange
        ParameterExpression nameExpr = Expression.Parameter(typeof(string), "establishmentName");
        ConstantExpression patternExpr = Expression.Constant("%Academy%", typeof(string));

        GiasNodeStub columnNode = new() { Label = "EstablishmentName" };
        GiasNodeStub termNode = new() { Label = "%Academy%" };
        ILikeMatchNode ilikeNode = SqlNodeEmitterTestDouble.CreateILikeMatchNode(
            columnName: columnNode,
            searchTerm: termNode);

        List<SqlNode> visitedNodes = [];
        SqlNodeEmitterContext context = SqlNodeEmitterTestDouble.CreateContext(node =>
        {
            visitedNodes.Add(node);
            return ReferenceEquals(node, columnNode) ? nameExpr : patternExpr;
        });

        ILikeMatchNodeEmitter emitter = new();

        // act
        Expression result = emitter.Emit(ilikeNode, context);

        // assert
        MethodCallExpression callExpression = Assert.IsAssignableFrom<MethodCallExpression>(result);
        Assert.Equal(nameof(NpgsqlDbFunctionsExtensions.ILike), callExpression.Method.Name);
        Assert.Equal(typeof(NpgsqlDbFunctionsExtensions), callExpression.Method.DeclaringType);
        Assert.Equal(3, callExpression.Arguments.Count);

        ConstantExpression functionsArg = Assert.IsAssignableFrom<ConstantExpression>(callExpression.Arguments[0]);
        Assert.Same(EF.Functions, functionsArg.Value);
        Assert.Same(nameExpr, callExpression.Arguments[1]);
        Assert.Same(patternExpr, callExpression.Arguments[2]);

        Assert.Equal([columnNode, termNode], visitedNodes);
    }
}
