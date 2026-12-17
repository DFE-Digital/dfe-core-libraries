using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Projection;
using DfE.Core.Libraries.QueryEngine.UnitTests.Projection.TestDoubles;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Projection;

public sealed class ConfiguredProjectionExpressionBuilderTests
{
    [Fact]
    public void BuildDynamicProjection_WhenSelectedColumnsIsNull_ThrowsArgumentNullException()
    {
        // act/assert
        ArgumentNullException ex =
            Assert.Throws<ArgumentNullException>(() =>
                ConfiguredProjectionExpressionBuilder
                    .BuildDynamicProjection<Establishment, EstablishmentSummaryDto>(null!));

        Assert.Equal("selectedColumns", ex.ParamName);
    }

    [Fact]
    public void BuildDynamicProjection_WhenSelectedColumnsIsEmpty_MapsAllWritableMatchingProperties()
    {
        // arrange
        Establishment source =
            ConfiguredProjectionTestDouble.CreateEstablishment(
                urn: 108456,
                establishmentName: "Gosforth Academy",
                postcode: "NE3 1RG",
                phaseCode: 4);

        IReadOnlyList<string> selectedColumns =
            ConfiguredProjectionTestDouble.SelectedColumns();

        // act
        Expression<Func<Establishment, EstablishmentSummaryDto>> expression =
            ConfiguredProjectionExpressionBuilder
                .BuildDynamicProjection<Establishment, EstablishmentSummaryDto>(selectedColumns);
        Func<Establishment, EstablishmentSummaryDto> projector = expression.Compile();
        EstablishmentSummaryDto dto = projector(source);

        // assert
        Assert.Equal(108456, dto.Urn);
        Assert.Equal("Gosforth Academy", dto.EstablishmentName);
        Assert.Equal(4L, dto.PhaseCode);
        Assert.Equal("Fixed", dto.ReadOnlyLabel);
        Assert.Equal("DefaultUnmapped", dto.UnmappedField);
        Assert.Equal("DefaultWriteOnly", dto.WriteOnlyPhaseNote);
    }

    [Fact]
    public void BuildDynamicProjection_WhenSelectedColumnsSpecified_FiltersCaseInsensitively()
    {
        // arrange
        Establishment source =
            ConfiguredProjectionTestDouble
                .CreateEstablishment(
                    urn: 136892,
                    establishmentName: "Studio West",
                    postcode: "NE5 2SZ",
                    phaseCode: 4);

        IReadOnlyList<string> selectedColumns =
            ConfiguredProjectionTestDouble
                .SelectedColumns("establishmentname");

        // act
        Expression<Func<Establishment, EstablishmentSummaryDto>> expression =
            ConfiguredProjectionExpressionBuilder
                .BuildDynamicProjection<Establishment, EstablishmentSummaryDto>(selectedColumns);
        Func<Establishment, EstablishmentSummaryDto> projector = expression.Compile();
        EstablishmentSummaryDto dto = projector(source);

        // assert
        Assert.Equal("Studio West", dto.EstablishmentName);
        Assert.Equal(0, dto.Urn);
        Assert.Equal(0L, dto.PhaseCode);
        Assert.Equal("DefaultUnmapped", dto.UnmappedField);
    }
}
