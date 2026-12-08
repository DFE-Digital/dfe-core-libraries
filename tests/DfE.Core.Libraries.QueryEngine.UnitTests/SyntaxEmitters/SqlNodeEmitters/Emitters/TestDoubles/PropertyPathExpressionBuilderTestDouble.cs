using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.SyntaxEmitters.SqlNodeEmitters.Emitters.TestDoubles;

[ExcludeFromCodeCoverage]
internal static class PropertyPathExpressionBuilderTestDouble
{
    public sealed class GiasEstablishment
    {
        public int Urn { get; set; }
        public int? Ukprn { get; set; }
        public string EstablishmentName { get; set; } = string.Empty;
        public GiasLocalAuthority? LocalAuthority { get; set; }
    }

    public sealed class GiasLocalAuthority
    {
        public int Code { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public static ParameterExpression CreateEstablishmentParameter(string name = "establishment") =>
        Expression.Parameter(typeof(GiasEstablishment), name);
}
