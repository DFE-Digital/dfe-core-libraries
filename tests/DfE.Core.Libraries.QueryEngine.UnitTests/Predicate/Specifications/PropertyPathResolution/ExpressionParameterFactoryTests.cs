using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.PropertyPathResolution;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.PropertyPathResolution;

public sealed class ExpressionParameterFactoryTests
{
    [Fact]
    public void CreateRootParameter_ReturnsParameterWithExpectedTypeAndName()
    {
        // act
        ParameterExpression result =
            ExpressionParameterFactory
                .CreateRootParameter<Establishment>();

        // assert
        Assert.Equal(typeof(Establishment), result.Type);
        Assert.Equal("rootParam", result.Name);
    }

    [Fact]
    public void CreateRootParameter_CalledTwice_ReturnsDistinctParameterInstances()
    {
        // act
        ParameterExpression first =
            ExpressionParameterFactory
                .CreateRootParameter<Establishment>();
        ParameterExpression second =
            ExpressionParameterFactory
                .CreateRootParameter<Establishment>();

        // assert
        Assert.NotSame(first, second);
        Assert.Equal(first.Type, second.Type);
        Assert.Equal(first.Name, second.Name);
    }

    [Fact]
    public void CreateElementParameter_WhenElementTypeIsValid_ReturnsParameterWithExpectedTypeAndName()
    {
        // arrange
        Type elementType = typeof(PupilEnrolment);

        // act
        ParameterExpression result =
            ExpressionParameterFactory
                .CreateElementParameter(elementType);

        // assert
        Assert.Equal(typeof(PupilEnrolment), result.Type);
        Assert.Equal("elementParam", result.Name);
    }

    [Fact]
    public void CreateElementParameter_WhenElementTypeIsNull_ThrowsArgumentNullException()
    {
        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                ExpressionParameterFactory.CreateElementParameter(null!));

        Assert.Equal("elementType", ex.ParamName);
    }

    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public int Urn { get; set; }
    }

    public sealed class PupilEnrolment
    {
        public string Upn { get; set; } = string.Empty;
        public int YearGroup { get; set; }
    }
}
