using System;
using System.Collections.Generic;
using System.Linq;

namespace Common.Generics
{
    public static class QueryUtils
    {
        public static IEnumerable<T> Filtro<T>(IEnumerable<T> source, Func<T, bool> predicate)
            => source.Where(predicate);

        public static T? Buscar<T, TKey>(IEnumerable<T> source, Func<T, TKey> keySelector, TKey key)
        {
            foreach (var item in source)
            {
                if (EqualityComparer<TKey>.Default.Equals(keySelector(item), key))
                    return item;
            }
            return default;
        }

        public static void ProcesarHeterogeneo<T>(IEnumerable<T> items, Action<T> action)
        {
            foreach (var item in items) action(item);
        }
    }
}
