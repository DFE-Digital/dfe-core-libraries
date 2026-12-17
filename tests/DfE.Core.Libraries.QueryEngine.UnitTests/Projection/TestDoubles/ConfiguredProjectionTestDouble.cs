using System.Diagnostics.CodeAnalysis;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Projection.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class ConfiguredProjectionTestDouble
{
    public static Establishment CreateEstablishment(
        int urn = 108456,
        string establishmentName = "Gosforth Academy",
        string postcode = "NE3 1RG",
        int phaseCode = 4) =>
        new()
        {
            Urn = urn,
            EstablishmentName = establishmentName,
            Postcode = postcode,
            PhaseCode = phaseCode,
            WriteOnlyPhaseNote = "Internal note"
        };

    public static IReadOnlyList<string> SelectedColumns(params string[] columns) =>
        columns;
}

[ExcludeFromCodeCoverage]
public sealed class Establishment
{
    private string _writeOnlyPhaseNote = string.Empty;

    public int Urn { get; set; }
    public string EstablishmentName { get; set; } = string.Empty;
    public string Postcode { get; set; } = string.Empty;
    public int PhaseCode { get; set; }

    public string WriteOnlyPhaseNote
    {
        set => _writeOnlyPhaseNote = value;
    }

    public string GetWriteOnlyPhaseNoteForTest() => _writeOnlyPhaseNote;
}

[ExcludeFromCodeCoverage]
public sealed class EstablishmentSummaryDto
{
    public int Urn { get; set; }
    public string EstablishmentName { get; set; } = string.Empty;
    public long PhaseCode { get; set; }
    public string ReadOnlyLabel => "Fixed";
    public string UnmappedField { get; set; } = "DefaultUnmapped";
    public string WriteOnlyPhaseNote { get; set; } = "DefaultWriteOnly";
}
