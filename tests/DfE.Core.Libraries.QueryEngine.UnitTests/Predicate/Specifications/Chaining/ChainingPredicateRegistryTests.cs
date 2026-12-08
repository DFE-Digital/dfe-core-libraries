using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Chaining;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.Chaining.TestDoubles;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.Chaining;

public sealed class ChainingPredicateRegistryTests
{
    [Fact]
    public void Chain_WhenRightIsNull_ThrowsArgumentNullException()
    {
        // arrange
        ChainingPredicateRegistry<Establishment> registry = new();
        ISpecification<Establishment> left =
            SpecificationTestDouble<Establishment>.For(e => e.IsOpen);

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            registry.Chain(left, null!, "AND"));

        Assert.Equal("right", ex.ParamName);
    }

    [Fact]
    public void Chain_WhenLeftIsNull_ReturnsRightWithoutEvaluatingExpression()
    {
        // arrange
        ChainingPredicateRegistry<Establishment> registry = new();
        SpecificationTestDouble<Establishment> right =
            SpecificationTestDouble<Establishment>.For(e => e.IsOpen);

        // act
        ISpecification<Establishment> result = registry.Chain(null, right, "OR");

        // assert
        Assert.Same(right, result);
        Assert.Equal(0, right.ToExpressionCallCount);
    }

    [Theory]
    [InlineData("AND")]
    [InlineData("and")]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("XOR")]
    public void Chain_WithAndOrDefaultOperator_CombinesPredicatesWithAndAlso(string? predicateOperator)
    {
        // arrange
        ChainingPredicateRegistry<Establishment> registry = new();

        ParameterExpression leftParam = Expression.Parameter(typeof(Establishment), "leftEst");
        Expression<Func<Establishment, bool>> leftExpr = Expression.Lambda<Func<Establishment, bool>>(
            Expression.GreaterThanOrEqual(
                Expression.Property(leftParam, nameof(Establishment.Urn)),
                Expression.Constant(100000)),
            leftParam);

        ParameterExpression rightParam = Expression.Parameter(typeof(Establishment), "rightEst");
        Expression<Func<Establishment, bool>> rightExpr = Expression.Lambda<Func<Establishment, bool>>(
            Expression.Property(rightParam, nameof(Establishment.IsOpen)),
            rightParam);

        ISpecification<Establishment> left = SpecificationTestDouble<Establishment>.For(leftExpr);
        ISpecification<Establishment> right = SpecificationTestDouble<Establishment>.For(rightExpr);

        Establishment openValidEstablishment = new() { Urn = 108456, IsOpen = true };
        Establishment belowThresholdEstablishment = new() { Urn = 99999, IsOpen = true };
        Establishment closedValidEstablishment = new() { Urn = 112233, IsOpen = false };

        // act
        ISpecification<Establishment> combined = registry.Chain(left, right, predicateOperator);
        Expression<Func<Establishment, bool>> combinedExpr = combined.ToExpression();
        Func<Establishment, bool> compiled = combinedExpr.Compile();

        // assert
        Assert.Single(combinedExpr.Parameters);
        Assert.Equal(ExpressionType.AndAlso, combinedExpr.Body.NodeType);
        Assert.True(compiled(openValidEstablishment));
        Assert.False(compiled(belowThresholdEstablishment));
        Assert.False(compiled(closedValidEstablishment));
        Assert.True(combined.IsSatisfiedBy(openValidEstablishment));
        Assert.False(combined.IsSatisfiedBy(belowThresholdEstablishment));
    }

    [Theory]
    [InlineData("OR")]
    [InlineData("or")]
    [InlineData("Or")]
    public void Chain_WithOrOperatorCaseInsensitive_CombinesPredicatesWithOrElse(string predicateOperator)
    {
        // arrange
        ChainingPredicateRegistry<Establishment> registry = new();

        ParameterExpression leftParam =
            Expression.Parameter(typeof(Establishment), "a");
        Expression<Func<Establishment, bool>> leftExpr =
            Expression.Lambda<Func<Establishment, bool>>(
            Expression.LessThan(
                Expression.Property(leftParam, nameof(Establishment.Urn)),
                Expression.Constant(100000)),
            leftParam);

        ParameterExpression rightParam =
            Expression.Parameter(typeof(Establishment), "b");
        Expression<Func<Establishment, bool>> rightExpr =
            Expression.Lambda<Func<Establishment, bool>>(
            Expression.Property(rightParam, nameof(Establishment.IsOpen)),
            rightParam);

        ISpecification<Establishment> left =
            SpecificationTestDouble<Establishment>.For(leftExpr);
        ISpecification<Establishment> right =
            SpecificationTestDouble<Establishment>.For(rightExpr);

        Establishment legacyClosed = new() { Urn = 90010, IsOpen = false };
        Establishment modernOpen = new() { Urn = 140500, IsOpen = true };
        Establishment modernClosed = new() { Urn = 140501, IsOpen = false };

        // act
        ISpecification<Establishment> combined =
            registry.Chain(left, right, predicateOperator);
        Expression<Func<Establishment, bool>> combinedExpr = combined.ToExpression();

        // assert
        Assert.Single(combinedExpr.Parameters);
        Assert.Equal(ExpressionType.OrElse, combinedExpr.Body.NodeType);
        Assert.True(combined.IsSatisfiedBy(legacyClosed));
        Assert.True(combined.IsSatisfiedBy(modernOpen));
        Assert.False(combined.IsSatisfiedBy(modernClosed));
    }

    [Fact]
    public void Chain_NestedCombinedSpecifications_FlattensParameterAndEvaluatesChain()
    {
        // arrange
        ChainingPredicateRegistry<Establishment> registry = new();

        ISpecification<Establishment> hasStandardUrn =
            SpecificationTestDouble<Establishment>.For(e => e.Urn >= 100000);
        ISpecification<Establishment> isOpen =
            SpecificationTestDouble<Establishment>.For(e => e.IsOpen);
        ISpecification<Establishment> isSpecialBatch =
            SpecificationTestDouble<Establishment>.For(e => e.Urn >= 900000);

        ISpecification<Establishment> openStandardEstablishment = registry.Chain(hasStandardUrn, isOpen, "AND");
        Establishment closedSpecialBatch = new() { Urn = 950001, IsOpen = false };
        Establishment closedStandardEstablishment = new() { Urn = 125000, IsOpen = false };

        // act
        ISpecification<Establishment> finalSpec =
            registry.Chain(openStandardEstablishment, isSpecialBatch, "OR");
        Expression<Func<Establishment, bool>> finalExpr = finalSpec.ToExpression();

        // assert
        Assert.Single(finalExpr.Parameters);
        Assert.Equal(ExpressionType.OrElse, finalExpr.Body.NodeType);
        Assert.True(finalSpec.IsSatisfiedBy(closedSpecialBatch));
        Assert.False(finalSpec.IsSatisfiedBy(closedStandardEstablishment));
    }

    public sealed class Establishment
    {
        public int Urn { get; set; }
        public int LocalAuthorityCode { get; set; }
        public bool IsOpen { get; set; }
    }
}
