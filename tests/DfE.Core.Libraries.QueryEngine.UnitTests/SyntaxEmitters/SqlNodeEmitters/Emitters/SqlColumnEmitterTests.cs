using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;
using DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles;
using GiasEstablishment =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles.SqlNodeEmitterTestDouble.GiasEstablishment;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class SqlColumnEmitterTests
{
    [Fact]
    public void Emit_WhenNodeIsNull_ThrowsArgumentNullException()
    {
        // arrange
        SqlColumnEmitter emitter = new();
        SqlNodeEmitterContext context = SqlNodeEmitterTestDouble.CreateContext();

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            emitter.Emit(null!, context));
    }

    [Fact]
    public void Emit_WhenContextIsNull_ThrowsArgumentNullException()
    {
        // arrange
        SqlColumnEmitter emitter = new();
        SqlColumn node = SqlNodeEmitterTestDouble.CreateColumnNode(nameof(GiasEstablishment.Urn));

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            emitter.Emit(node, null!));

        Assert.Equal("context", ex.ParamName);
    }

    [Fact]
    public void Emit_ValidPropertyPath_EmitsMemberExpressionOnContextParameter()
    {
        // arrange
        ParameterExpression establishmentParam =
            Expression.Parameter(typeof(GiasEstablishment), "establishment");
        SqlNodeEmitterContext context =
            SqlNodeEmitterTestDouble.CreateContext(parameter: establishmentParam);
        SqlColumn columnNode =
            SqlNodeEmitterTestDouble.CreateColumnNode(nameof(GiasEstablishment.Urn));

        SqlColumnEmitter emitter = new();

        // act
        Expression result = emitter.Emit(columnNode, context);

        // assert
        MemberExpression memberExpr = Assert.IsAssignableFrom<MemberExpression>(result);
        Assert.Equal(nameof(GiasEstablishment.Urn), memberExpr.Member.Name);
        Assert.Equal(typeof(int), memberExpr.Type);
        Assert.Same(establishmentParam, memberExpr.Expression);
    }
}
