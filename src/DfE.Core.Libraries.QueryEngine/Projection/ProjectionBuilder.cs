using DfE.Core.Libraries.QueryEngine.Builder;
using DfE.Core.Libraries.QueryEngine.Metadata;
using DfE.Core.Libraries.QueryEngine.Model.Nodes;
using DfE.Core.Libraries.QueryEngine.Projection.Model;
using DfE.Core.Libraries.QueryEngine.Projection.Resolvers;
using System.Linq.Expressions;

namespace DfE.Core.Libraries.QueryEngine.Projection;

public sealed class ProjectionBuilder : ExpressionVisitor
{
    private readonly IColumnResolver _columnResolver;
    private readonly IEntityMetadataProvider _metadata;
    private readonly AliasAllocator _allocator;
    private readonly List<SqlColumn> _columns = [];

    public ProjectionBuilder(
        IColumnResolver columnResolver,
        IEntityMetadataProvider metadata,
        AliasAllocator allocator)
    {
        ArgumentNullException.ThrowIfNull(columnResolver);
        ArgumentNullException.ThrowIfNull(metadata);
        ArgumentNullException.ThrowIfNull(allocator);

        _columnResolver = columnResolver;
        _metadata = metadata;
        _allocator = allocator;
    }

    public SqlProjection Build(LambdaExpression projection)
    {
        ArgumentNullException.ThrowIfNull(projection);

        _columns.Clear();
        Visit(projection.Body);
        return new SqlProjection([.. _columns]);
    }

    protected override Expression VisitMember(MemberExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        TableColumn resolved = _columnResolver.Resolve(node, _allocator);
        AddColumn(resolved, node.Member.Name);
        return node;
    }

    protected override Expression VisitMemberInit(MemberInitExpression node)
    {
        ArgumentNullException.ThrowIfNull(node);

        foreach (MemberBinding binding in node.Bindings)
        {
            if (binding is not MemberAssignment assign)
            {
                throw new NotSupportedException(
                    "Only MemberAssignment is supported in projections.");
            }

            if (assign.Expression is not MemberExpression memberExpr)
            {
                throw new NotSupportedException(
                    "Projection assignments must be member expressions.");
            }

            TableColumn resolved =
                _columnResolver.Resolve(memberExpr, _allocator);
            
            AddColumn(resolved, assign.Member.Name);
        }

        return node;
    }

    private void AddColumn(TableColumn resolved, string projectedName)
    {
        EntityMetadata meta = _metadata.Get(resolved.EntityType);

        _columns.Add(new SqlColumn(
            resolved.Alias,
            meta.Schema,
            meta.Table,
            resolved.Column,
            resolved.PropertyPath,
            projectedName));
    }
}