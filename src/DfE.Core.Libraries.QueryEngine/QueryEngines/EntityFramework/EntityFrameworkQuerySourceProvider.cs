using Microsoft.EntityFrameworkCore;

namespace DfE.Core.Libraries.QueryEngine.QueryEngines.EntityFramework;

public sealed class EntityFrameworkQuerySourceProvider<TDbContext> :
    IQuerySourceProvider<IQueryable>
    where TDbContext : DbContext
{
    private readonly TDbContext _dbContext;

    public EntityFrameworkQuerySourceProvider(TDbContext dbContext)
    {
        _dbContext = dbContext ??
            throw new ArgumentNullException(nameof(dbContext));
    }

    public IQueryable GetSource<TEntity>()
        where TEntity : class =>
            _dbContext.Set<TEntity>().AsNoTracking();
}
