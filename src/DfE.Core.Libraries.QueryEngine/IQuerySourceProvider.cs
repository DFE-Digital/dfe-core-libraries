namespace DfE.Core.Libraries.QueryEngine;

public interface IQuerySourceProvider<out TSource>
{
    TSource GetSource<TEntity>()
        where TEntity : class;
}
