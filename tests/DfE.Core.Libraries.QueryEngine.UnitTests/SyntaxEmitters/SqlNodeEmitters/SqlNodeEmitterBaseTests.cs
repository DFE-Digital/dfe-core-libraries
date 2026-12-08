using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;
using DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.TestDoubles;
using GiasEstablishmentNode =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.TestDoubles.SqlNodeEmitterBaseTestDouble.GiasEstablishmentNode;
using OtherSqlNode =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.TestDoubles.SqlNodeEmitterBaseTestDouble.OtherSqlNode;
using TestSqlNodeEmitter =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.TestDoubles.SqlNodeEmitterBaseTestDouble.TestSqlNodeEmitter;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters;

public sealed class SqlNodeEmitterBaseTests
{
    [Fact]
    public void CanEmit_WhenNodeMatchesTypeArgument_ReturnsTrue()
    {
        // arrange
        TestSqlNodeEmitter emitter = SqlNodeEmitterBaseTestDouble.CreateEmitter();
        GiasEstablishmentNode node = SqlNodeEmitterBaseTestDouble.CreateEstablishmentNode();

        // act
        bool result = emitter.CanEmit(node);

        // assert
        Assert.True(result);
    }

    [Fact]
    public void CanEmit_WhenNodeDoesNotMatchTypeArgument_ReturnsFalse()
    {
        // arrange
        TestSqlNodeEmitter emitter = SqlNodeEmitterBaseTestDouble.CreateEmitter();
        OtherSqlNode otherNode = SqlNodeEmitterBaseTestDouble.CreateOtherNode();

        // act
        bool result = emitter.CanEmit(otherNode);

        // assert
        Assert.False(result);
    }

    [Fact]
    public void CanEmit_WhenNodeIsNull_ReturnsFalse()
    {
        // arrange
        TestSqlNodeEmitter emitter = SqlNodeEmitterBaseTestDouble.CreateEmitter();
        SqlNode? nullNode = null;

        // act
        bool result = emitter.CanEmit(nullNode!);

        // assert
        Assert.False(result);
    }

    [Fact]
    public void Emit_WhenNodeIsNull_ThrowsArgumentNullExceptionWithoutCallingEmitTyped()
    {
        // arrange
        TestSqlNodeEmitter emitter = SqlNodeEmitterBaseTestDouble.CreateEmitter();
        SqlNodeEmitterContext context = SqlNodeEmitterBaseTestDouble.CreateContext();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                emitter.Emit(null!, context));

        Assert.Equal("node", ex.ParamName);
        Assert.Equal(0, emitter.EmitTypedCallCount);
    }

    [Fact]
    public void Emit_WhenContextIsNull_ThrowsArgumentNullExceptionWithoutCallingEmitTyped()
    {
        // arrange
        TestSqlNodeEmitter emitter = SqlNodeEmitterBaseTestDouble.CreateEmitter();
        GiasEstablishmentNode node = SqlNodeEmitterBaseTestDouble.CreateEstablishmentNode();

        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                emitter.Emit(node, null!));

        Assert.Equal("context", ex.ParamName);
        Assert.Equal(0, emitter.EmitTypedCallCount);
    }

    [Fact]
    public void Emit_WhenNodeIsIncompatibleSubtype_ThrowsInvalidCastException()
    {
        // arrange
        TestSqlNodeEmitter emitter = SqlNodeEmitterBaseTestDouble.CreateEmitter();
        OtherSqlNode otherNode = SqlNodeEmitterBaseTestDouble.CreateOtherNode();
        SqlNodeEmitterContext context = SqlNodeEmitterBaseTestDouble.CreateContext();

        // act/assert
        Assert.Throws<InvalidCastException>(() =>
            emitter.Emit(otherNode, context));

        Assert.Equal(0, emitter.EmitTypedCallCount);
    }

    [Fact]
    public void Emit_ValidNodeAndContext_DelegatesToEmitTypedAndReturnsResult()
    {
        // arrange
        GiasEstablishmentNode node = SqlNodeEmitterBaseTestDouble.CreateEstablishmentNode(
            urn: 136892,
            establishmentName: "Studio West");
        SqlNodeEmitterContext context = SqlNodeEmitterBaseTestDouble.CreateContext();
        ConstantExpression expectedExpression = Expression.Constant(136892, typeof(int));

        TestSqlNodeEmitter emitter =
            SqlNodeEmitterBaseTestDouble
                .CreateEmitter((_, _) => expectedExpression);

        // act
        Expression result = emitter.Emit(node, context);

        // assert
        Assert.Same(expectedExpression, result);
        Assert.Equal(1, emitter.EmitTypedCallCount);
        Assert.Same(node, emitter.LastNode);
        Assert.Same(context, emitter.LastContext);
    }
}
