using System.Linq.Expressions;

namespace Domain.Extensions;

public static class QueryableExtensions
{
    public static IOrderedQueryable<TSource> OrderByDirection<TSource, TKey>(this IQueryable<TSource> source, Expression<Func<TSource, TKey>> keySelector, bool descending = false)
    {
        if(descending)
            return source.OrderByDescending(keySelector);
        
        return source.OrderBy(keySelector);
    }
}