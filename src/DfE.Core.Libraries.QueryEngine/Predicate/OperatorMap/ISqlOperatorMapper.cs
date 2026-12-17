using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Predicate.OperatorMap;

public interface ISqlOperatorMapper
{
    string GetSqlOperator(ExpressionType type);
}
