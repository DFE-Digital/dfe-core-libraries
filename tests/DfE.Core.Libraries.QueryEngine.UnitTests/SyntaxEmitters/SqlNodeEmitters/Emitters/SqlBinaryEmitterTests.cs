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
    private readonly SqlBinaryEmitter _emitter = new();

    [Fact]
    public void Emit_WhenNodeIsNull_ThrowsArgumentNullException()
    {
        // arrange
        SqlNodeEmitterContext context = SqlNodeEmitterTestDouble.CreateContext();

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            _emitter.Emit(null!, context));

        Assert.Equal("node", ex.ParamName);
    }

    [Fact]
    public void Emit_WhenContextIsNull_ThrowsArgumentNullException()
    {
        // arrange
        SqlBinary node = SqlNodeEmitterTestDouble.CreateBinaryNode("=");

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            _emitter.Emit(node, null!));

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
            CreatePairContext(leftNode, leftExpr, rightNode, rightExpr);

        // act
        Expression result = _emitter.Emit(binaryNode, context);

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
            SqlNodeEmitterTestDouble.CreateBinaryNode("OR", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, leftExpr, rightNode, rightExpr);

        // act
        Expression result = _emitter.Emit(binaryNode, context);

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
            SqlNodeEmitterTestDouble.CreateBinaryNode(op, leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, urnExpr, rightNode, targetUrnExpr);

        // act
        Expression result = _emitter.Emit(binaryNode, context);

        // assert
        BinaryExpression binaryResult =
            Assert.IsType<BinaryExpression>(result, exactMatch: false);
        Assert.Equal(expectedNodeType, binaryResult.NodeType);
        Assert.Same(urnExpr, binaryResult.Left);
        Assert.Same(targetUrnExpr, binaryResult.Right);
    }

    [Fact]
    public void Emit_ComparisonWhenLeftIsNullableAndRightIsNonNullableConstant_LiftsConstantToNullable()
    {
        // arrange
        ParameterExpression leftExpr = Expression.Parameter(typeof(int?), "ageLow");
        ConstantExpression rightExpr = Expression.Constant(11, typeof(int));

        GiasNodeStub leftNode = new() { Label = "AgeLow" };
        GiasNodeStub rightNode = new() { Label = "11" };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble.CreateBinaryNode(">=", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, leftExpr, rightNode, rightExpr);

        // act
        Expression result = _emitter.Emit(binaryNode, context);

        // assert
        BinaryExpression binaryResult =
            Assert.IsType<BinaryExpression>(result, exactMatch: false);
        Assert.Equal(ExpressionType.GreaterThanOrEqual, binaryResult.NodeType);
        Assert.Same(leftExpr, binaryResult.Left);

        ConstantExpression liftedRight =
            Assert.IsType<ConstantExpression>(binaryResult.Right, exactMatch: false);
        Assert.Equal(typeof(int?), liftedRight.Type);
        Assert.Equal(11, liftedRight.Value);
    }

    [Fact]
    public void Emit_ComparisonWhenRightIsNullableAndLeftIsNonNullableConstant_LiftsConstantToNullable()
    {
        // arrange
        ConstantExpression leftExpr = Expression.Constant(5, typeof(int));
        ParameterExpression rightExpr = Expression.Parameter(typeof(int?), "ageHigh");

        GiasNodeStub leftNode = new() { Label = "5" };
        GiasNodeStub rightNode = new() { Label = "AgeHigh" };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble.CreateBinaryNode("<=", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, leftExpr, rightNode, rightExpr);

        // act
        Expression result = _emitter.Emit(binaryNode, context);

        // assert
        BinaryExpression binaryResult =
            Assert.IsType<BinaryExpression>(result, exactMatch: false);
        Assert.Equal(ExpressionType.LessThanOrEqual, binaryResult.NodeType);

        ConstantExpression liftedLeft =
            Assert.IsType<ConstantExpression>(binaryResult.Left, exactMatch: false);
        Assert.Equal(typeof(int?), liftedLeft.Type);
        Assert.Equal(5, liftedLeft.Value);
        Assert.Same(rightExpr, binaryResult.Right);
    }

    [Fact]
    public void Emit_ComparisonWhenLeftIsNullableAndRightIsNonNullableParameter_EmitsConvertExpression()
    {
        // arrange
        ParameterExpression leftExpr = Expression.Parameter(typeof(int?), "ageLow");
        ParameterExpression rightExpr = Expression.Parameter(typeof(int), "minAge");

        GiasNodeStub leftNode = new() { Label = "AgeLow" };
        GiasNodeStub rightNode = new() { Label = "MinAge" };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble.CreateBinaryNode(">", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, leftExpr, rightNode, rightExpr);

        // act
        Expression result = _emitter.Emit(binaryNode, context);

        // assert
        BinaryExpression binaryResult =
            Assert.IsType<BinaryExpression>(result, exactMatch: false);
        Assert.Equal(ExpressionType.GreaterThan, binaryResult.NodeType);
        Assert.Same(leftExpr, binaryResult.Left);

        UnaryExpression convertRight =
            Assert.IsType<UnaryExpression>(binaryResult.Right, exactMatch: false);
        Assert.Equal(ExpressionType.Convert, convertRight.NodeType);
        Assert.Equal(typeof(int?), convertRight.Type);
        Assert.Same(rightExpr, convertRight.Operand);
    }

    [Fact]
    public void Emit_ComparisonWhenRightIsNullableAndLeftIsNonNullableParameter_EmitsConvertExpression()
    {
        // arrange
        ParameterExpression leftExpr = Expression.Parameter(typeof(int), "maxAge");
        ParameterExpression rightExpr = Expression.Parameter(typeof(int?), "ageHigh");

        GiasNodeStub leftNode = new() { Label = "MaxAge" };
        GiasNodeStub rightNode = new() { Label = "AgeHigh" };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble.CreateBinaryNode("<", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, leftExpr, rightNode, rightExpr);

        // act
        Expression result = _emitter.Emit(binaryNode, context);

        // assert
        BinaryExpression binaryResult =
            Assert.IsType<BinaryExpression>(result, exactMatch: false);
        Assert.Equal(ExpressionType.LessThan, binaryResult.NodeType);

        UnaryExpression convertLeft =
            Assert.IsType<UnaryExpression>(binaryResult.Left, exactMatch: false);
        Assert.Equal(ExpressionType.Convert, convertLeft.NodeType);
        Assert.Equal(typeof(int?), convertLeft.Type);
        Assert.Same(leftExpr, convertLeft.Operand);
        Assert.Same(rightExpr, binaryResult.Right);
    }

    [Fact]
    public void Emit_UnsupportedOperator_ThrowsNotSupportedException()
    {
        // arrange
        ParameterExpression leftExpr = Expression.Parameter(typeof(int), "urn");
        ConstantExpression rightExpr = Expression.Constant(108456, typeof(int));

        GiasNodeStub leftNode = new() { Label = "Urn" };
        GiasNodeStub rightNode = new() { Label = "108456" };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble.CreateBinaryNode("XOR", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, leftExpr, rightNode, rightExpr);

        // act/assert
        NotSupportedException ex =
            Assert.Throws<NotSupportedException>(() =>
                _emitter.Emit(binaryNode, context));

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
            SqlNodeEmitterTestDouble.CreateBinaryNode("LIKE", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, nameExpr, rightNode, patternExpr);

        // act
        Expression result = _emitter.Emit(binaryNode, context);

        // assert
        MethodCallExpression callExpression =
            Assert.IsType<MethodCallExpression>(result, exactMatch: false);
        Assert.Equal(expectedMethodName, callExpression.Method.Name);
        Assert.Same(nameExpr, callExpression.Object);

        ConstantExpression argExpr =
            Assert.IsType<ConstantExpression>(
                Assert.Single(callExpression.Arguments),
                exactMatch: false);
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
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble.CreateBinaryNode("LIKE", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, nameExpr, rightNode, nonConstantRight);

        // act/assert
        NotSupportedException ex =
            Assert.Throws<NotSupportedException>(() =>
                _emitter.Emit(binaryNode, context));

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
            SqlNodeEmitterTestDouble.CreateBinaryNode("LIKE", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, nameExpr, rightNode, patternExpr);

        // act/assert
        NotSupportedException ex =
            Assert.Throws<NotSupportedException>(() =>
                _emitter.Emit(binaryNode, context));

        Assert.Contains(pattern, ex.Message);
    }

    [Fact]
    public void Emit_LikeOperatorWithNullConstantString_ThrowsNotSupportedException()
    {
        // arrange
        ParameterExpression nameExpr = Expression.Parameter(typeof(string), "establishmentName");
        ConstantExpression nullPatternExpr = Expression.Constant(null, typeof(string));

        GiasNodeStub leftNode = new() { Label = "EstablishmentName" };
        GiasNodeStub rightNode = new() { Label = "NullPattern" };
        SqlBinary binaryNode =
            SqlNodeEmitterTestDouble.CreateBinaryNode("LIKE", leftNode, rightNode);

        SqlNodeEmitterContext context =
            CreatePairContext(leftNode, nameExpr, rightNode, nullPatternExpr);

        // act/assert
        Assert.Throws<NotSupportedException>(() =>
            _emitter.Emit(binaryNode, context));
    }

    private static SqlNodeEmitterContext CreatePairContext(
        GiasNodeStub leftNode,
        Expression leftExpression,
        GiasNodeStub rightNode,
        Expression rightExpression)
    {
        return SqlNodeEmitterTestDouble.CreateContext(node =>
            ReferenceEquals(node, leftNode) ? leftExpression : rightExpression);
    }
}
