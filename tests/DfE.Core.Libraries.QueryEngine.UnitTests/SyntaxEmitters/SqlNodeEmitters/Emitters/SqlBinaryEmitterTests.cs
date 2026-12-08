using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters;
using DfE.Core.Libraries.QueryEngine.SyntaxEmitters.SqlNodeEmitters.Emitters;
using DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles;
using GiasNodeStub =
    DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles.SqlNodeEmitterTestDouble.GiasNodeStub;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters;

public sealed class SqlBinaryEmitterTests
{
    [Fact]
    public void Emit_WhenNodeIsNull_ThrowsArgumentNullException()
    {
        // arrange
        SqlBinaryEmitter emitter = new();
        SqlNodeEmitterContext context = SqlNodeEmitterTestDouble.CreateContext();

        // act/assert
        Assert.Throws<ArgumentNullException>(() =>
            emitter.Emit(null!, context));
    }

    [Fact]
    public void Emit_WhenContextIsNull_ThrowsArgumentNullException()
    {
        // arrange
        SqlBinaryEmitter emitter = new();
        SqlBinary node = SqlNodeEmitterTestDouble.CreateBinaryNode("=");

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            emitter.Emit(node, null!));

        Assert.Equal("context", ex.ParamName);
    }

    [Fact]
    public void Emit_LogicalAndOperator_EmitsAndAlsoExpression()
    {
        // arrange
        ParameterExpression leftExpr = Expression.Parameter(typeof(bool), "isOpen");
        ParameterExpression rightExpr = Expression.Parameter(typeof(bool), "isSecondary");

        GiasNodeStub leftNode = new() { Label = "IsOpen" };
        GiasNodeStub rightNode = new() { Label = "IsSecondary" };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble.CreateBinaryNode("AND", leftNode, rightNode);

        SqlNodeEmitterContext context =
            SqlNodeEmitterTestDouble.CreateContext(node =>
                ReferenceEquals(node, leftNode) ? leftExpr : rightExpr);

        SqlBinaryEmitter emitter = new();

        // act
        Expression result = emitter.Emit(binaryNode, context);

        // assert
        BinaryExpression binaryResult =
            Assert.IsType<BinaryExpression>(result, exactMatch: false);
        Assert.Equal(ExpressionType.AndAlso, binaryResult.NodeType);
        Assert.Same(leftExpr, binaryResult.Left);
        Assert.Same(rightExpr, binaryResult.Right);
    }

    [Fact]
    public void Emit_LogicalOrOperator_EmitsOrElseExpression()
    {
        // arrange
        ParameterExpression leftExpr = Expression.Parameter(typeof(bool), "isAcademy");
        ParameterExpression rightExpr = Expression.Parameter(typeof(bool), "isFreeSchool");

        GiasNodeStub leftNode = new() { Label = "IsAcademy" };
        GiasNodeStub rightNode = new() { Label = "IsFreeSchool" };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble
                .CreateBinaryNode("OR", leftNode, rightNode);

        SqlNodeEmitterContext context =
            SqlNodeEmitterTestDouble.CreateContext(node =>
                ReferenceEquals(node, leftNode) ? leftExpr : rightExpr);

        SqlBinaryEmitter emitter = new();

        // act
        Expression result = emitter.Emit(binaryNode, context);

        // assert
        BinaryExpression binaryResult =
            Assert.IsType<BinaryExpression>(result, exactMatch: false);
        Assert.Equal(ExpressionType.OrElse, binaryResult.NodeType);
        Assert.Same(leftExpr, binaryResult.Left);
        Assert.Same(rightExpr, binaryResult.Right);
    }

    [Theory]
    [InlineData("=", ExpressionType.Equal)]
    [InlineData("<>", ExpressionType.NotEqual)]
    [InlineData(">", ExpressionType.GreaterThan)]
    [InlineData(">=", ExpressionType.GreaterThanOrEqual)]
    [InlineData("<", ExpressionType.LessThan)]
    [InlineData("<=", ExpressionType.LessThanOrEqual)]
    public void Emit_ComparisonOperators_EmitsExpectedBinaryExpressionType(
        string op,
        ExpressionType expectedNodeType)
    {
        // arrange
        ParameterExpression urnExpr = Expression.Parameter(typeof(int), "urn");
        ConstantExpression targetUrnExpr = Expression.Constant(108456, typeof(int));

        GiasNodeStub leftNode = new() { Label = "Urn" };
        GiasNodeStub rightNode = new() { Label = "108456" };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble
                .CreateBinaryNode(op, leftNode, rightNode);

        SqlNodeEmitterContext context =
            SqlNodeEmitterTestDouble.CreateContext(node =>
                ReferenceEquals(node, leftNode) ? urnExpr : targetUrnExpr);

        SqlBinaryEmitter emitter = new();

        // act
        Expression result = emitter.Emit(binaryNode, context);

        // assert
        BinaryExpression binaryResult =
            Assert.IsType<BinaryExpression>(result, exactMatch: false);
        Assert.Equal(expectedNodeType, binaryResult.NodeType);
        Assert.Same(urnExpr, binaryResult.Left);
        Assert.Same(targetUrnExpr, binaryResult.Right);
    }

    [Fact]
    public void Emit_UnsupportedOperator_ThrowsNotSupportedException()
    {
        // arrange
        ParameterExpression leftExpr = Expression.Parameter(typeof(int), "urn");
        ConstantExpression rightExpr = Expression.Constant(108456, typeof(int));

        SqlBinary binaryNode = SqlNodeEmitterTestDouble.CreateBinaryNode("XOR");
        bool firstCall = true;
        SqlNodeEmitterContext context =
            SqlNodeEmitterTestDouble.CreateContext(_ =>
            {
                if (firstCall)
                {
                    firstCall = false;
                    return leftExpr;
                }

                return rightExpr;
            });

        SqlBinaryEmitter emitter = new();

        // act/assert
        NotSupportedException ex =
            Assert.Throws<NotSupportedException>(() =>
                emitter.Emit(binaryNode, context));

        Assert.Contains("XOR", ex.Message);
    }

    [Theory]
    [InlineData("%Gosforth%", nameof(string.Contains), "Gosforth")]
    [InlineData("Gosforth%", nameof(string.StartsWith), "Gosforth")]
    [InlineData("%Academy", nameof(string.EndsWith), "Academy")]
    public void Emit_LikeOperatorWithValidPattern_EmitsExpectedStringMethodCall(
        string pattern,
        string expectedMethodName,
        string expectedTrimmedValue)
    {
        // arrange
        ParameterExpression nameExpr = Expression.Parameter(typeof(string), "establishmentName");
        ConstantExpression patternExpr = Expression.Constant(pattern, typeof(string));

        GiasNodeStub leftNode = new() { Label = "EstablishmentName" };
        GiasNodeStub rightNode = new() { Label = pattern };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble
                .CreateBinaryNode("LIKE", leftNode, rightNode);

        SqlNodeEmitterContext context =
            SqlNodeEmitterTestDouble
                .CreateContext(node =>
                    ReferenceEquals(node, leftNode) ? nameExpr : patternExpr);

        SqlBinaryEmitter emitter = new();

        // act
        Expression result = emitter.Emit(binaryNode, context);

        // assert
        MethodCallExpression callExpression =
            Assert.IsType<MethodCallExpression>(result, exactMatch: false);
        Assert.Equal(expectedMethodName, callExpression.Method.Name);
        Assert.Same(nameExpr, callExpression.Object);

        ConstantExpression argExpr =
            Assert.IsType<ConstantExpression>(Assert.Single(callExpression.Arguments), exactMatch: false);
        Assert.Equal(expectedTrimmedValue, argExpr.Value);
    }

    [Fact]
    public void Emit_LikeOperatorWhenRightIsNotConstantString_ThrowsNotSupportedException()
    {
        // arrange
        ParameterExpression nameExpr = Expression.Parameter(typeof(string), "establishmentName");
        ParameterExpression nonConstantRight = Expression.Parameter(typeof(string), "searchPattern");

        GiasNodeStub leftNode = new() { Label = "EstablishmentName" };
        GiasNodeStub rightNode = new() { Label = "PatternParam" };
        SqlBinary binaryNode = SqlNodeEmitterTestDouble.CreateBinaryNode("LIKE", leftNode, rightNode);

        SqlNodeEmitterContext context =
            SqlNodeEmitterTestDouble.CreateContext(node =>
                ReferenceEquals(node, leftNode) ? nameExpr : nonConstantRight);

        SqlBinaryEmitter emitter = new();

        // act/assert
        NotSupportedException ex =
            Assert.Throws<NotSupportedException>(() =>
                emitter.Emit(binaryNode, context));

        Assert.Contains("LIKE requires a constant string", ex.Message);
    }

    [Theory]
    [InlineData("%")]
    [InlineData("%%")]
    [InlineData("Studio West")]
    public void Emit_LikeOperatorWithUnsupportedPattern_ThrowsNotSupportedException(string pattern)
    {
        // arrange
        ParameterExpression nameExpr = Expression.Parameter(typeof(string), "establishmentName");
        ConstantExpression patternExpr = Expression.Constant(pattern, typeof(string));

        GiasNodeStub leftNode = new() { Label = "EstablishmentName" };
        GiasNodeStub rightNode = new() { Label = pattern };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble
                .CreateBinaryNode("LIKE", leftNode, rightNode);

        SqlNodeEmitterContext context =
            SqlNodeEmitterTestDouble
                .CreateContext(node =>
                    ReferenceEquals(node, leftNode) ? nameExpr : patternExpr);

        SqlBinaryEmitter emitter = new();

        // act/assert
        NotSupportedException ex =
            Assert.Throws<NotSupportedException>(() =>
                emitter.Emit(binaryNode, context));

        Assert.Contains(pattern, ex.Message);
    }
}
