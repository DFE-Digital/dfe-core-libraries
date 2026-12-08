using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Predicate;
using DfE.Core.Libraries.QueryEngine.Predicate.Resolvers;

namespace DfE.Core.Libraries.QueryEngine.UnitTests.Predicate.MethodCallStrategies.TestDoubles;

[ExcludeFromCodeCoverage]
public sealed class StubMemberPathResolver : IMemberPathResolver
{
    public MemberExpression? LastMemberExpression { get; private set; }
    public PredicateBuildContext? LastContext { get; private set; }
    public Action<MemberExpression, PredicateBuildContext>? OnResolve { get; set; }

    public void Resolve(MemberExpression memberExpression, PredicateBuildContext context)
    {
        LastMemberExpression = memberExpression;
        LastContext = context;
        OnResolve?.Invoke(memberExpression, context);
    }
}
