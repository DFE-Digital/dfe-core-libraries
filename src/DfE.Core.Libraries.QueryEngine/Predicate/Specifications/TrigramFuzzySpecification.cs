using System.Globalization;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications;

public sealed class TrigramFuzzySpecification<TEntity>(
    string propertyPath,
    string searchTerm,
    float threshold = 0.3f)
    : PropertyPathSpecification<TEntity>(propertyPath)
        where TEntity : class
{
    private readonly string _searchTerm = searchTerm;
    private readonly float _threshold = threshold;

    protected override Expression BuildExpression(Expression access)
    {
        MethodInfo? similarityMethod =
            typeof(NpgsqlTrigramsDbFunctionsExtensions)
                .GetMethod(
                    nameof(NpgsqlTrigramsDbFunctionsExtensions.TrigramsWordSimilarity),
                    [typeof(DbFunctions), typeof(string), typeof(string)]) ??
                    throw new InvalidOperationException(
                        $"Could not locate {nameof(NpgsqlTrigramsDbFunctionsExtensions.TrigramsWordSimilarity)}.");

        Expression functionsProperty =
            Expression.Property(null, typeof(EF), nameof(EF.Functions));
        Expression termConstant =
            Expression.Constant(_searchTerm, typeof(string));

        Expression targetAccess = access.Type == typeof(string)
            ? access
            : Expression.Convert(access, typeof(string));

        MethodCallExpression similarityCall =
            Expression.Call(
                null,
                similarityMethod,
                functionsProperty,
                targetAccess,
                termConstant);

        object typedThreshold =
            similarityCall.Type == typeof(double)
                ? (double)_threshold
                : Convert.ChangeType(
                    _threshold,
                    similarityCall.Type,
                    CultureInfo.InvariantCulture)!;

        ConstantExpression thresholdConstant =
            Expression.Constant(typedThreshold, similarityCall.Type);

        return Expression.GreaterThanOrEqual(similarityCall, thresholdConstant);
    }
}
