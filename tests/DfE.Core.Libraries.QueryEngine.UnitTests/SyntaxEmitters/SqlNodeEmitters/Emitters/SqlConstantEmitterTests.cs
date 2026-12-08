using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;
using DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class SqlConstantEmitterTests
{
    [Fact]
    public void Emit_WhenNodeIsNull_ThrowsArgumentNullException()
    {
        // arrange
        SqlConstantEmitter emitter = new();
        SqlNodeEmitterContext context = SqlNodeEmitterTestDouble.CreateContext();

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            emitter.Emit(null!, context));
    }

    [Fact]
    public void Emit_WhenContextIsNull_ThrowsArgumentNullException()
    {
        // arrange
        SqlConstantEmitter emitter = new();
        SqlConstant node = SqlNodeEmitterTestDouble.CreateConstantNode(108456);

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            emitter.Emit(node, null!));

        Assert.Equal("context", ex.ParamName);
    }

    [Fact]
    public void Emit_WithNonNullValue_EmitsTypedConstantExpression()
    {
        // arrange
        SqlConstant node = SqlNodeEmitterTestDouble.CreateConstantNode("Gosforth Academy");
        SqlNodeEmitterContext context = SqlNodeEmitterTestDouble.CreateContext();
        SqlConstantEmitter emitter = new();

        // act
        Expression result = emitter.Emit(node, context);

        // assert
        ConstantExpression constantExpr = Assert.IsType<ConstantExpression>(result);
        Assert.Equal("Gosforth Academy", constantExpr.Value);
        Assert.Equal(typeof(string), constantExpr.Type);
    }

    [Fact]
    public void Emit_WithNullValue_EmitsObjectTypedConstantExpressionWithNullValue()
    {
        // arrange
        SqlConstant node = SqlNodeEmitterTestDouble.CreateConstantNode(value: null);
        SqlNodeEmitterContext context = SqlNodeEmitterTestDouble.CreateContext();
        SqlConstantEmitter emitter = new();

        // act
        Expression result = emitter.Emit(node, context);

        // assert
        ConstantExpression constantExpr = Assert.IsType<ConstantExpression>(result);
        Assert.Null(constantExpr.Value);
        Assert.Equal(typeof(object), constantExpr.Type);
    }
}
