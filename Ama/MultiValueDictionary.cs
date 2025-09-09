using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ama.MultiValueDic
{
    public class MultiValueDictionary<K, V> : IMultiValueDictionary<K, V>
    {
        private Dictionary<K, HashSet<V>> dictionary = new Dictionary<K, HashSet<V>>();

        public IEnumerable<K> Keys => dictionary.Keys;

        public IEnumerable<V> Values => dictionary.Values.SelectMany(x => x);

        public bool IsEmpty => dictionary.Count == 0;

        public int Count => dictionary.Count;

        public void Add(K key, V value)
        {
            if (!dictionary.ContainsKey(key))
            {
                dictionary[key] = new HashSet<V> { value };
            }
            else
            {
                dictionary[key].Add(value);
            }
        }

        public bool Contains(K key)
        {
            return dictionary.ContainsKey(key);
        }

        public bool Contains(K key, V value)
        {
            if (dictionary.TryGetValue(key, out var values))
            {
                return values.Contains(value);
            }
            return false;
        }

        public bool Contains(K key, IEnumerable<V> values)
        {
            if (dictionary.TryGetValue(key, out var existingValues))
            {
                return values.All(v => existingValues.Contains(v));
            }
            return false;
        }

        public IEnumerable<KeyValuePair<K, V>> Flatten()
        {
            return dictionary.SelectMany(kvp => kvp.Value.Select(v => new KeyValuePair<K, V>(kvp.Key, v)));
        }

        public IEnumerable<V> Get(K key)
        {
            return dictionary.ContainsKey(key) ? dictionary[key] : Enumerable.Empty<V>();
        }

        public IEnumerator<KeyValuePair<K, IEnumerable<V>>> GetEnumerator()
        {
            foreach (var kvp in dictionary)
            {
                yield return new KeyValuePair<K, IEnumerable<V>>(kvp.Key, kvp.Value);
            }
        }

        public void Remove(K key, V value)
        {
            if (dictionary.TryGetValue(key, out var values))
            {
                values.Remove(value);
                if (values.Count == 0)
                {
                    dictionary.Remove(key);
                }
            }
        }

        public void RemoveAll(K key)
        {
            dictionary.Remove(key);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
