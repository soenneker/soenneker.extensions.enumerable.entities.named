using Soenneker.Dtos.IdNamePair;
using Soenneker.Entities.Named.Abstract;
using System.Collections.Generic;
using System.Diagnostics.Contracts;

namespace Soenneker.Extensions.Enumerable.Entities.Named;

/// <summary>
/// A collection of helpful Enumerable NamedEntity extension methods
/// </summary>
public static class EnumerableNamedEntitiesExtension
{
    /// <summary>
    /// Projects named entities into materialized identifier/name pairs.
    /// </summary>
    /// <typeparam name="T">The sequence element or result type.</typeparam>
    /// <param name="source">The source sequence or query.</param>
    /// <returns>A list of identifier/name pairs.</returns>
    [Pure]
    public static List<IdNamePair> ToIdNamePairs<T>(this IEnumerable<T>? source)
        where T : INamedEntity
    {
        if (source is null)
            return [];

        // Fast-path: T[] (no interface dispatch per element, tight loop)
        if (source is T[] arr)
        {
            var result = new List<IdNamePair>(arr.Length);
            for (int i = 0; i < arr.Length; i++)
            {
                T e = arr[i];
                result.Add(new IdNamePair { Id = e.Id, Name = e.Name });
            }
            return result;
        }

        if (source is List<T> list)
        {
            var result = new List<IdNamePair>(list.Count);
            foreach (T item in list)
                result.Add(new IdNamePair { Id = item.Id, Name = item.Name });

            return result;
        }

        if (source is IReadOnlyList<T> rol)
        {
            var result = new List<IdNamePair>(rol.Count);
            for (int i = 0; i < rol.Count; i++)
            {
                T e = rol[i];
                result.Add(new IdNamePair { Id = e.Id, Name = e.Name });
            }
            return result;
        }

        // Next best: IList<T>
        if (source is IList<T> il)
        {
            var result = new List<IdNamePair>(il.Count);
            for (int i = 0; i < il.Count; i++)
            {
                T e = il[i];
                result.Add(new IdNamePair { Id = e.Id, Name = e.Name });
            }
            return result;
        }

        if (source is HashSet<T> set)
        {
            var result = new List<IdNamePair>(set.Count);
            foreach (T item in set)
                result.Add(new IdNamePair { Id = item.Id, Name = item.Name });
            return result;
        }

        return ProjectRemaining(source);
    }

    private static List<IdNamePair> ProjectRemaining<T>(IEnumerable<T> source) where T : INamedEntity
    {
        if (source is Queue<T> queue && queue.GetType() == typeof(Queue<T>))
        {
            var result = new List<IdNamePair>(queue.Count);
            foreach (T item in queue)
                result.Add(new IdNamePair { Id = item.Id, Name = item.Name });
            return result;
        }

        if (source is Stack<T> stack && stack.GetType() == typeof(Stack<T>))
        {
            var result = new List<IdNamePair>(stack.Count);
            foreach (T item in stack)
                result.Add(new IdNamePair { Id = item.Id, Name = item.Name });
            return result;
        }

        int capacity = source is IReadOnlyCollection<T> readOnly
            ? readOnly.Count
            : System.Linq.Enumerable.TryGetNonEnumeratedCount(source, out int count) ? count : 0;
        var fallback = new List<IdNamePair>(capacity);
        foreach (T item in source)
            fallback.Add(new IdNamePair { Id = item.Id, Name = item.Name });
        return fallback;
    }
}