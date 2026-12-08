using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications;
using Microsoft.EntityFrameworkCore;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications;

public sealed class TrigramFuzzySpecificationTests
{
    [Fact]
    public void ToExpression_WithDefaultThreshold_BuildsGreaterThanOrEqualTrigramSimilarityCall()
    {
        // arrange
        TrigramFuzzySpecification<Establishment> specification =
            new(nameof(Establishment.EstablishmentName), "St Marys Academy");

        // act
        Expression<Func<Establishment, bool>> expression = specification.ToExpression();

        // assert
        BinaryExpression comparison =
            Assert.IsType<BinaryExpression>(expression.Body, exactMatch: false);
        Assert.Equal(ExpressionType.GreaterThanOrEqual, comparison.NodeType);

        MethodCallExpression call =
            Assert.IsType<MethodCallExpression>(comparison.Left, exactMatch: false);
        Assert.Equal(
            nameof(NpgsqlTrigramsDbFunctionsExtensions.TrigramsWordSimilarity),
            call.Method.Name);
        Assert.Equal(
            typeof(NpgsqlTrigramsDbFunctionsExtensions),
            call.Method.DeclaringType);
        Assert.Equal(3, call.Arguments.Count);

        MemberExpression functionsAccess =
            Assert.IsType<MemberExpression>(call.Arguments[0], exactMatch: false);
        Assert.Equal(nameof(Microsoft.EntityFrameworkCore.EF.Functions), functionsAccess.Member.Name);

        MemberExpression memberAccess =
            Assert.IsType<MemberExpression>(call.Arguments[1], exactMatch: false);
        Assert.Equal(nameof(Establishment.EstablishmentName), memberAccess.Member.Name);

        ConstantExpression termConstant =
            Assert.IsType<ConstantExpression>(call.Arguments[2], exactMatch: false);
        Assert.Equal("St Marys Academy", termConstant.Value);
        Assert.Equal(typeof(string), termConstant.Type);

        ConstantExpression thresholdConstant =
            Assert.IsType<ConstantExpression>(comparison.Right, exactMatch: false);
        Assert.Equal((double)0.3f, thresholdConstant.Value);
        Assert.Equal(typeof(double), thresholdConstant.Type);
    }

    [Fact]
    public void ToExpression_WithCustomThreshold_UsesConfiguredThresholdValue()
    {
        // arrange
        float customThreshold = 0.65f;
        TrigramFuzzySpecification<Establishment> specification =
            new(nameof(Establishment.EstablishmentName), "Outwood Grange", customThreshold);

        // act
        Expression<Func<Establishment, bool>> expression = specification.ToExpression();

        // assert
        BinaryExpression comparison =
            Assert.IsType<BinaryExpression>(expression.Body, exactMatch: false);
        ConstantExpression thresholdConstant =
            Assert.IsType<ConstantExpression>(comparison.Right, exactMatch: false);
        Assert.Equal((double)customThreshold, thresholdConstant.Value);
    }

    [Fact]
    public void ToExpression_WhenMemberIsInt_ThrowsInvalidOperationExceptionOnConvert()
    {
        // arrange
        TrigramFuzzySpecification<Establishment> specification =
            new(nameof(Establishment.Ukprn), "1000");

        // act/assert
        Assert.Throws<InvalidOperationException>(() => specification.ToExpression());
    }

    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public int Ukprn { get; set; }
    }
}
