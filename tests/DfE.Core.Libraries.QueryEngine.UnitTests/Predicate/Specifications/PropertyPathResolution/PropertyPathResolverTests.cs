using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate.Specifications.PropertyPathResolution;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Specifications.PropertyPathResolution;

public sealed class PropertyPathResolverTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Resolve_WhenPathIsNullOrWhiteSpace_ThrowsArgumentException(string? path)
    {
        // act/assert
        Assert.ThrowsAny<ArgumentException>(() =>
            PropertyPathResolver.Resolve<Establishment>(path!));
    }

    [Fact]
    public void Resolve_SingleScalarProperty_ResolvesRootParameterAndMemberAccess()
    {
        // arrange
        Establishment establishment = new() { EstablishmentName = "Gosforth Academy" };

        // act
        ResolvedPath result =
            PropertyPathResolver.Resolve<Establishment>(nameof(Establishment.EstablishmentName));
        Func<Establishment, string> getter =
            Expression.Lambda<Func<Establishment, string>>(
                result.AccessExpression, result.RootParameter).Compile();

        // assert
        Assert.Equal(typeof(Establishment), result.RootParameter.Type);
        Assert.False(result.IsCollection);
        Assert.Null(result.CollectionElementParameter);
        Assert.Null(result.CollectionNavigationName);
        Assert.Equal("Gosforth Academy", getter(establishment));
    }

    [Fact]
    public void Resolve_NestedScalarProperty_ResolvesChainedMemberAccess()
    {
        // arrange
        Establishment establishment = new()
        {
            Address = new Address { Postcode = "NE3 1RG" }
        };

        // act
        ResolvedPath result =
            PropertyPathResolver.Resolve<Establishment>("Address.Postcode");
        Func<Establishment, string> getter =
            Expression.Lambda<Func<Establishment, string>>(
                result.AccessExpression, result.RootParameter).Compile();

        // assert
        Assert.Equal(typeof(Establishment), result.RootParameter.Type);
        Assert.False(result.IsCollection);
        Assert.Null(result.CollectionElementParameter);
        Assert.Null(result.CollectionNavigationName);
        Assert.Equal("NE3 1RG", getter(establishment));
    }

    [Fact]
    public void Resolve_CollectionPath_ResolvesElementParameterAndRemainderAccess()
    {
        // arrange
        PupilEnrolment enrolment = new()
        {
            ClassGroup = new ClassGroup { Code = "Y7A" }
        };

        // act
        ResolvedPath result =
            PropertyPathResolver.Resolve<Establishment>("PupilEnrolments[].ClassGroup.Code");
        ParameterExpression elementParam =
            Assert.IsType<ParameterExpression>(result.CollectionElementParameter, exactMatch: false);
        Func<PupilEnrolment, string> elementGetter =
            Expression.Lambda<Func<PupilEnrolment, string>>(result.AccessExpression, elementParam)
            .Compile();

        // assert
        Assert.Equal(typeof(Establishment), result.RootParameter.Type);
        Assert.True(result.IsCollection);
        Assert.Equal(typeof(PupilEnrolment), elementParam.Type);
        Assert.Equal(nameof(Establishment.PupilEnrolments), result.CollectionNavigationName);
        Assert.Equal("Y7A", elementGetter(enrolment));
    }

    [Fact]
    public void Resolve_WhenCollectionNavigationDoesNotExist_ThrowsInvalidOperationException()
    {
        // act/assert
        InvalidOperationException ex =
            Assert.Throws<InvalidOperationException>(() =>
                PropertyPathResolver.Resolve<Establishment>("UnknownEnrolments[].Upn"));

        Assert.Contains("UnknownEnrolments", ex.Message);
        Assert.Contains(nameof(Establishment), ex.Message);
    }

    [Fact]
    public void Resolve_WhenCollectionNavigationHasNoGenericArguments_ThrowsIndexOutOfRangeException()
    {
        // act/assert
        Assert.Throws<IndexOutOfRangeException>(() =>
            PropertyPathResolver.Resolve<Establishment>(
                "NonCollectionProp[].Length"));
    }

    public sealed class Address
    {
        public string Postcode { get; set; } = string.Empty;
    }

    public sealed class ClassGroup
    {
        public string Code { get; set; } = string.Empty;
    }

    public sealed class PupilEnrolment
    {
        public ClassGroup ClassGroup { get; set; } = new();
    }

    public sealed class Establishment
    {
        public string EstablishmentName { get; set; } = string.Empty;
        public Address Address { get; set; } = new();
        public List<PupilEnrolment> PupilEnrolments { get; set; } = [];
        public string NonCollectionProp { get; set; } = string.Empty;
    }
}
