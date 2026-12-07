using System.Diagnostics.CodeAnalysis;
using System.Reflection;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies.TestDoubles;

[ExcludeFromCodeCoverage]
public static class ILikeMethodStubs
{
    public static MethodInfo ILikeThreeArg { get; } =
        typeof(NpgsqlDbFunctionsExtensions).GetMethod(
            nameof(NpgsqlDbFunctionsExtensions.ILike),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(object), typeof(string), typeof(string)])!;

    public static MethodInfo ILikeTwoArg { get; } =
        typeof(NpgsqlDbFunctionsExtensions).GetMethod(
            nameof(NpgsqlDbFunctionsExtensions.ILike),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(object), typeof(string)])!;

    public static MethodInfo OtherMethod { get; } =
        typeof(NpgsqlDbFunctionsExtensions).GetMethod(
            nameof(NpgsqlDbFunctionsExtensions.Like),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(object), typeof(string), typeof(string)])!;

    public static MethodInfo NonMatchingTypeMethod { get; } =
        typeof(OtherFunctions).GetMethod(
            nameof(OtherFunctions.ILike),
            BindingFlags.Public | BindingFlags.Static,
            [typeof(object), typeof(string), typeof(string)])!;

    private static class NpgsqlDbFunctionsExtensions
    {
        public static bool ILike(object? _, string matchExpression, string pattern) => true;
        public static bool ILike(object? _, string matchExpression) => true;
        public static bool Like(object? _, string matchExpression, string pattern) => true;
    }

    private static class OtherFunctions
    {
        public static bool ILike(object? _, string matchExpression, string pattern) => true;
    }
}
