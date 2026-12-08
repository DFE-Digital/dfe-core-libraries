using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies.TestDoubles;

[ExcludeFromCodeCoverage]
public static class TrigramsMethodStubs
{
    public static MethodInfo TrigramsWordSimilarityThreeArg { get; } =
        typeof(NpgsqlTrigramsDbFunctionsExtensions).GetMethod(
            nameof(NpgsqlTrigramsDbFunctionsExtensions.TrigramsWordSimilarity),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(object), typeof(string), typeof(string)])!;

    public static MethodInfo TrigramsWordSimilarityTwoArg { get; } =
        typeof(NpgsqlTrigramsDbFunctionsExtensions).GetMethod(
            nameof(NpgsqlTrigramsDbFunctionsExtensions.TrigramsWordSimilarity),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(object), typeof(string)])!;

    public static MethodInfo OtherTrigramsMethod { get; } =
        typeof(NpgsqlTrigramsDbFunctionsExtensions).GetMethod(
            nameof(NpgsqlTrigramsDbFunctionsExtensions.TrigramsSimilarity),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(object), typeof(string), typeof(string)])!;

    public static MethodInfo NonMatchingTypeMethod { get; } =
        typeof(OtherFunctions).GetMethod(
            nameof(OtherFunctions.TrigramsWordSimilarity),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(object), typeof(string), typeof(string)])!;

    private static class NpgsqlTrigramsDbFunctionsExtensions
    {
        public static bool TrigramsWordSimilarity(object? _, string matchExpression, string term) => true;
        public static bool TrigramsWordSimilarity(object? _, string matchExpression) => true;
        public static bool TrigramsSimilarity(object? _, string matchExpression, string term) => true;
    }

    private static class OtherFunctions
    {
        public static bool TrigramsWordSimilarity(object? _, string matchExpression, string term) => true;
    }
}
