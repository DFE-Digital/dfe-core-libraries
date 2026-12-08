using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.TestDoubles;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications;

public sealed class PropertyPathSpecificationTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WhenPropertyPathIsNullOrWhiteSpace_ThrowsArgumentException(string? propertyPath)
    {
        // act/assert
        Assert.ThrowsAny<ArgumentException>(() =>
            new TestPropertyPathSpecification<Establishment>(
                propertyPath!,
                access => Expression.Constant(true)));
    }

    [Fact]
    public void IsSatisfiedBy_WhenCandidateIsNull_ThrowsArgumentNullException()
    {
        // arrange
        TestPropertyPathSpecification<Establishment> specification =
            new(
                nameof(Establishment.Urn),
                access =>
                    Expression.Equal(access, Expression.Constant("100000")));

        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            specification.IsSatisfiedBy(null!));

        Assert.Equal("candidate", ex.ParamName);
    }

    [Fact]
    public void ToExpression_SingleProperty_PassesMemberAccessToBuildExpressionAndCreatesLambda()
    {
        // arrange
        TestPropertyPathSpecification<Establishment> specification =
            new(
                nameof(Establishment.EstablishmentName),
                access =>
                    Expression.Equal(access, Expression.Constant("Gosforth Academy")));

        // act
        Expression<Func<Establishment, bool>> expression = specification.ToExpression();

        // assert
        Assert.Single(expression.Parameters);
        MemberExpression receivedMember =
            Assert.IsType<MemberExpression>(specification.LastAccessReceived, exactMatch: false);
        Assert.Equal(nameof(Establishment.EstablishmentName), receivedMember.Member.Name);
        Assert.Same(receivedMember, Assert.IsType<BinaryExpression>(expression.Body, exactMatch: false).Left);
    }

    [Fact]
    public void ToExpression_NestedPathWithTrimmedSegments_NavigatesAndEvaluatesCandidate()
    {
        // arrange
        TestPropertyPathSpecification<Establishment> specification =
            new(
                " LocalAuthority . Name ",
                access =>
                    Expression.Equal(access, Expression.Constant("Newcastle upon Tyne")));

        Establishment matching = new()
        {
            EstablishmentName = "Jesmond Park Academy",
            LocalAuthority = new LocalAuthority { Name = "Newcastle upon Tyne" }
        };

        Establishment nonMatching = new()
        {
            EstablishmentName = "Jesmond Park Academy",
            LocalAuthority = new LocalAuthority { Name = "Gateshead" }
        };

        // act
        bool matchResult = specification.IsSatisfiedBy(matching);
        bool nonMatchResult = specification.IsSatisfiedBy(nonMatching);

        // assert
        MemberExpression receivedMember =
            Assert.IsType<MemberExpression>(specification.LastAccessReceived, exactMatch: false);
        Assert.Equal(nameof(LocalAuthority.Name), receivedMember.Member.Name);
        Assert.True(matchResult);
        Assert.False(nonMatchResult);
    }

    [Fact]
    public void ToExpression_FieldSegment_ResolvesFieldAccessAndEvaluatesCandidate()
    {
        // arrange
        TestPropertyPathSpecification<Establishment> specification =
            new(
                "LocalAuthority.Code",
                access =>
                    Expression.Equal(access, Expression.Constant("391")));

        Establishment candidate = new()
        {
            LocalAuthority = new LocalAuthority { Code = "391" }
        };

        // act
        bool result = specification.IsSatisfiedBy(candidate);

        // assert
        Assert.True(result);
    }

    [Fact]
    public void ToExpression_WhenPropertyDoesNotExist_ThrowsArgumentException()
    {
        // arrange
        TestPropertyPathSpecification<Establishment> specification =
            new(
                "NonExistentProperty",
                access =>
                    Expression.Constant(true));

        // act/assert
        Assert.Throws<ArgumentException>(() => specification.ToExpression());
    }

    public sealed class LocalAuthority
    {
        public string Name { get; set; } = string.Empty;
        public string Code = string.Empty;
    }

    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public string Urn { get; set; } = string.Empty;
        public LocalAuthority? LocalAuthority { get; set; }
    }
}
