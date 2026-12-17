using System.Linq.Expressions;
using DfE.Core.Libraries.DesignPatterns.Specification;

namespace DfE.Core.Libraries.QueryEngine.Predicate.Specifications.Chaining;

public sealed class ChainingPredicateRegistry<TEntity> : IChainingPredicateRegistry<TEntity>
    where TEntity : class
{
    public ISpecification<TEntity> Chain(
        ISpecification<TEntity>? left,
        ISpecification<TEntity> right,
        string? predicateOperator)
    {
        ArgumentNullException.ThrowIfNull(right);

        if (left is null)
        {
            return right;
        }

        bool useOr = string.Equals(predicateOperator, "OR", StringComparison.OrdinalIgnoreCase);
        return new CombinedSpecification<TEntity>(left, right, useOr, ReplaceParameter);
    }

    private static Expression ReplaceParameter(
        Expression expression,
        ParameterExpression source,
        ParameterExpression target) =>
        new ParameterReplacerVisitor(source, target).Visit(expression)!;

    private sealed class ParameterReplacerVisitor(
        ParameterExpression source,
        ParameterExpression target) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) =>
            node == source ? target : base.VisitParameter(node);
    }

    private sealed class CombinedSpecification<T>(
        ISpecification<T> left,
        ISpecification<T> right,
        bool useOr,
        Func<Expression, ParameterExpression, ParameterExpression, Expression> replaceParameter)
        : ISpecification<T>
        where T : class
    {
        public Expression<Func<T, bool>> ToExpression()
        {
            Expression<Func<T, bool>> leftExpr = left.ToExpression();
            Expression<Func<T, bool>> rightExpr = right.ToExpression();

            ParameterExpression targetParameter = Expression.Parameter(typeof(T), "p");

            Expression leftBody = replaceParameter(leftExpr.Body, leftExpr.Parameters[0], targetParameter);
            Expression rightBody = replaceParameter(rightExpr.Body, rightExpr.Parameters[0], targetParameter);

            BinaryExpression combinedBody = useOr
                ? Expression.OrElse(leftBody, rightBody)
                : Expression.AndAlso(leftBody, rightBody);

            return Expression.Lambda<Func<T, bool>>(combinedBody, targetParameter);
        }

        public bool IsSatisfiedBy(T candidate) =>
            ToExpression().Compile()(candidate);
    }
}
