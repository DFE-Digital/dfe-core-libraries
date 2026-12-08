using System.Linq.Expressions;
using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Projection.Model;

namespace DfE.Core.Libraries.QueryEngine.Projection.Resolvers;

public interface IColumnResolver
{
    TableColumn Resolve(MemberExpression node, AliasAllocator allocator);
}
