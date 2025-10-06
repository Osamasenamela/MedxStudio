using System.Linq.Expressions;

namespace MedxStudio.Extension
{
    public static class QueryExtensions
    {
        //public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, bool>> predicate)
        //{
        //    return condition ? query.Where(predicate) : query;

        //}
        // Remove or comment out this method since EF Core can't translate it:
        
        public static bool In(this string value, params string[] values)
        {
            return values.Contains(value);
        }
        

        // Keep other extension methods that work with EF Core
        public static IQueryable<T> WhereIf<T>(this IQueryable<T> query, bool condition, Expression<Func<T, bool>> predicate)
        {
            return condition ? query.Where(predicate) : query;
        }
    }



    public static class StringExtensions
    {
        public static bool In(this string value, params string[] values)
        {
            return values.Contains(value);
        }
    }
}

