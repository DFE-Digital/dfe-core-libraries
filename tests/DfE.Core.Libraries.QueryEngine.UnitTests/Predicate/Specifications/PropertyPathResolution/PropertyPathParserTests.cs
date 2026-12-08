using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.PropertyPathResolution;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.PropertyPathResolution;

public sealed class PropertyPathParserTests
{
    [Fact]
    public void Parse_WhenFieldPathIsNull_ThrowsArgumentNullException()
    {
        // act/assert
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() =>
            PropertyPathParser.Parse(null!));

        Assert.Equal("fieldPath", ex.ParamName);
    }

    [Theory]
    [InlineData("EstablishmentName")]
    [InlineData("Address.Postcode")]
    [InlineData("")]
    public void Parse_WhenPathDoesNotContainCollectionMarker_ReturnsNonCollectionParsedPath(string fieldPath)
    {
        // act
        ParsedPropertyPath result = PropertyPathParser.Parse(fieldPath);

        // assert
        Assert.False(result.IsCollection);
        Assert.Equal(fieldPath, result.NavigationName);
        Assert.Equal(string.Empty, result.RemainderPath);
    }

    [Fact]
    public void Parse_WhenPathContainsCollectionMarkerAndDot_SplitsNavigationAndRemainderPath()
    {
        // arrange
        string fieldPath = "PupilEnrolments[].ClassGroup.Code";

        // act
        ParsedPropertyPath result = PropertyPathParser.Parse(fieldPath);

        // assert
        Assert.True(result.IsCollection);
        Assert.Equal("PupilEnrolments", result.NavigationName);
        Assert.Equal("ClassGroup.Code", result.RemainderPath);
    }

    [Fact]
    public void Parse_WhenCollectionMarkerIsAtStart_ReturnsEmptyNavigationNameAndSlicedRemainderPath()
    {
        // arrange
        string fieldPath = "[].EstablishmentName";

        // act
        ParsedPropertyPath result = PropertyPathParser.Parse(fieldPath);

        // assert
        Assert.True(result.IsCollection);
        Assert.Equal(string.Empty, result.NavigationName);
        Assert.Equal("EstablishmentName", result.RemainderPath);
    }

    [Fact]
    public void Parse_WhenCollectionMarkerHasNoFollowingCharacter_ThrowsArgumentOutOfRangeException()
    {
        // arrange
        string fieldPath = "PupilEnrolments[]";

        // act/assert
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            PropertyPathParser.Parse(fieldPath));
    }

    [Fact]
    public void Parse_WhenMultipleCollectionMarkersExist_SplitsOnFirstMarker()
    {
        // arrange
        string fieldPath = "LocalAuthorities[].Establishments[].Urn";

        // act
        ParsedPropertyPath result = PropertyPathParser.Parse(fieldPath);

        // assert
        Assert.True(result.IsCollection);
        Assert.Equal("LocalAuthorities", result.NavigationName);
        Assert.Equal("Establishments[].Urn", result.RemainderPath);
    }
}
