using Hospital.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Application
{
    public static class QueryableExtensions
    {
        public static IQueryable<T> ApplyAgGridSorting<T>(this IQueryable<T> query, List<AgGridSortModel> sortModel)
        {
            if (sortModel == null || sortModel.Count == 0)
                return query;

            bool firstSort = true;

            foreach (var sort in sortModel)
            {
                var parameter = Expression.Parameter(typeof(T), "x");
                var property = Expression.PropertyOrField(parameter, sort.ColId);
                var lambda = Expression.Lambda(property, parameter);

                string methodName = firstSort
                    ? (sort.Sort == "desc" ? "OrderByDescending" : "OrderBy")
                    : (sort.Sort == "desc" ? "ThenByDescending" : "ThenBy");

                firstSort = false;

                query = (IQueryable<T>)typeof(Queryable).GetMethods()
                    .Where(m => m.Name == methodName && m.GetParameters().Length == 2)
                    .Single()
                    .MakeGenericMethod(typeof(T), property.Type)
                    .Invoke(null, new object[] { query, lambda })!;
            }

            return query;
        }


        public static IQueryable<T> ApplyAgGridFiltering<T>(this IQueryable<T> query, Dictionary<string, AgGridFilterModel> filters)
        {
            if (filters == null || filters.Count == 0)
                return query;

            foreach (var filter in filters)
            {
                if (string.IsNullOrWhiteSpace(filter.Value.Filter))
                    continue;

                var parameter = Expression.Parameter(typeof(T), "x");
                var property = Expression.PropertyOrField(parameter, filter.Key);
                var filterValue = Expression.Constant(filter.Value.Filter);

                Expression? predicate = null;

                switch (filter.Value.Type)
                {
                    case "contains":
                        predicate = Expression.Call(property, "Contains", null, filterValue);
                        break;

                    case "equals":
                        predicate = Expression.Equal(property, filterValue);
                        break;

                    case "startsWith":
                        predicate = Expression.Call(property, "StartsWith", null, filterValue);
                        break;

                    case "endsWith":
                        predicate = Expression.Call(property, "EndsWith", null, filterValue);
                        break;
                }

                if (predicate != null)
                {
                    var lambda = Expression.Lambda<Func<T, bool>>(predicate, parameter);
                    query = query.Where(lambda);
                }
            }

            return query;
        }
    }
}
