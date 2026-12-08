using System.Diagnostics.CodeAnalysis;
using DfE.Core.Libraries.QueryEngine.Predicate.Orchestration.Configured.Options;
using Microsoft.Extensions.Options;
using Moq;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.Orchestration.TestDoubles;

[ExcludeFromCodeCoverage]
internal sealed class ProfileOptionsMonitorTestDouble
{
    private readonly Mock<IOptionsMonitor<ConfiguredSpecificationProfile>> _mock = new();

    public IOptionsMonitor<ConfiguredSpecificationProfile> Object => _mock.Object;

    public ProfileOptionsMonitorTestDouble ReturnsProfile(
        string profileName,
        ConfiguredSpecificationProfile? profile)
    {
        _mock
            .Setup(o => o.Get(profileName))
            .Returns(profile!);

        return this;
    }

    public void VerifyProfileRequestedOnce(string profileName) =>
        _mock.Verify(o =>
            o.Get(profileName), Times.Once());

    public void VerifyNeverRequestedAnyProfile() =>
        _mock.Verify(o =>
            o.Get(It.IsAny<string>()), Times.Never());
}
