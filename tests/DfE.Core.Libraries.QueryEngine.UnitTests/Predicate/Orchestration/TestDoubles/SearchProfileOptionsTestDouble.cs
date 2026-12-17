using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Search.Options;
using Microsoft.Extensions.Options;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.TestDoubles;

[ExcludeFromCodeCoverage]
internal sealed class SearchProfileOptionsTestDouble
{
    private readonly Mock<IOptions<SearchSpecificationProfile>> _mock = new();

    public IOptions<SearchSpecificationProfile> Object => _mock.Object;

    public SearchProfileOptionsTestDouble ReturnsProfile(SearchSpecificationProfile? profile)
    {
        _mock
            .Setup(o => o.Value)
            .Returns(profile!);

        return this;
    }

    public void VerifyValueAccessedOnce() =>
        _mock.Verify(o =>
            o.Value, Times.Once());
}
