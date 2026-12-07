using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers.Evaluators;
using System.Linq.Expressions;
using System.Reflection;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Resolvers.Evaluators;

public sealed class ExpressionEvaluatorTests
{
    private readonly ExpressionEvaluator _sut = new();

    [Fact]
    public void Evaluate_NullExpression_ThrowsArgumentNullException()
    {
        // act & assert
        Assert.Throws<ArgumentNullException>(() => _sut.Evaluate(null!));
    }

    [Fact]
    public void Evaluate_ConstantExpressionWithValue_ReturnsValueDirectly()
    {
        // arrange
        ConstantExpression expr = Expression.Constant("Academy");

        // act
        object? result = _sut.Evaluate(expr);

        // assert
        Assert.Equal("Academy", result);
    }

    [Fact]
    public void Evaluate_ConstantExpressionWithNullValue_ReturnsNull()
    {
        // arrange
        ConstantExpression expr = Expression.Constant(null, typeof(string));

        // act
        object? result = _sut.Evaluate(expr);

        // assert
        Assert.Null(result);
    }

    [Fact]
    public void Evaluate_BinaryExpression_CompilesAndEvaluatesResult()
    {
        // arrange
        BinaryExpression expr = Expression.Add(
            Expression.Constant(12),
            Expression.Constant(30));

        // act
        object? result = _sut.Evaluate(expr);

        // assert
        Assert.Equal(42, result);
    }

    [Fact]
    public void Evaluate_UnaryConvertExpression_CompilesAndConvertsValue()
    {
        // arrange
        UnaryExpression expr = Expression.Convert(
            Expression.Constant(123),
            typeof(long));

        // act
        object? result = _sut.Evaluate(expr);

        // assert
        Assert.Equal(123L, result);
    }

    [Fact]
    public void Evaluate_MemberAccessOnCapturedObject_CompilesAndReadsProperty()
    {
        // arrange
        TestPayload payload = new() { Code = "UKPRN-100" };
        MemberExpression expr = Expression.Property(
            Expression.Constant(payload),
            nameof(TestPayload.Code));

        // act
        object? result = _sut.Evaluate(expr);

        // assert
        Assert.Equal("UKPRN-100", result);
    }

    [Fact]
    public void Evaluate_MethodCallExpression_CompilesAndInvokesMethod()
    {
        // arrange
        MethodCallExpression expr = Expression.Call(
            Expression.Constant("  schools digital  "),
            typeof(string).GetMethod(nameof(string.Trim), Type.EmptyTypes)!);

        // act
        object? result = _sut.Evaluate(expr);

        // assert
        Assert.Equal("schools digital", result);
    }

    [Fact]
    public void Evaluate_UnboundParameterExpression_ThrowsInvalidOperationException()
    {
        // arrange
        ParameterExpression param = Expression.Parameter(typeof(string), "x");

        // act & assert
        Assert.Throws<InvalidOperationException>(() => _sut.Evaluate(param));
    }

    [Fact]
    public void Evaluate_ThrowingExpression_UnwrapsExceptionViaTargetInvocationException()
    {
        // arrange
        MethodCallExpression throwingExpr = Expression.Call(
            typeof(ExpressionEvaluatorTests).GetMethod(
                nameof(ThrowException),
                BindingFlags.NonPublic | BindingFlags.Static)!);

        // act & assert
        TargetInvocationException exception =
            Assert.Throws<TargetInvocationException>(
                () => _sut.Evaluate(throwingExpr));

        InvalidOperationException inner =
            Assert.IsType<InvalidOperationException>(exception.InnerException);
        
        Assert.Equal("boom", inner.Message);
    }

    private static string ThrowException() =>
        throw new InvalidOperationException("boom");

    private sealed class TestPayload
    {
        public string Code { get; init; } = string.Empty;
    }
}