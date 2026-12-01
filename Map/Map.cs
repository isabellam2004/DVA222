using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Map
{
    class Map<Key, Value> : IDictionary<string, int>
    {
        // The collection/dictionary
        bool readOnly;
        List<KeyValuePair<string, int>> map;

        public Map()
        {
            readOnly = false;
            map = new List<KeyValuePair<string, int>>();
        }

        // TODO! Don't forget the exceptions!

        public int this[string key]
        {
            get
            {
                if (key == null)
                    throw new ArgumentNullException("Key is null.");

                for (int i = 0; i < map.Count; i++)
                    if (map[i].Key == key)
                        return map[i].Value;

                throw new KeyNotFoundException("Key not found.");
            }

            set
            {
                if (IsReadOnly)
                    throw new NotSupportedException("Dictionary is read-only.");

                for (int i = 0; i < map.Count; i++)
                    if (map[i].Key == key)
                    {
                        KeyValuePair<string, int> tmpItem = new KeyValuePair<string, int>(key, value);
                        map[i] = tmpItem;
                    }
            }
        }

        public ICollection<string> Keys => map.Select(pair => pair.Key).ToList();

        public ICollection<int> Values => map.Select(pair => pair.Value).ToList();

        public int Count => map.Count;

        public bool IsReadOnly => readOnly;

        public void Add(string key, int value)
        {
            if(key == null)
                throw new ArgumentNullException("Key is null.");

            if (IsReadOnly)
                throw new NotSupportedException("Dictionary is read-only.");

            for (int i = 0; i < Count; i++)
                if (map[i].Key == key)
                    throw new ArgumentException("Key already exists.");

            map.Add(new KeyValuePair<string, int>(key, value));
        }

        public void Add(KeyValuePair<string, int> item)
        {
            if (IsReadOnly)
                throw new NotSupportedException("Dictionary is read-only.");

            map.Add(item);
        }

        public void Clear()
        {
            if (IsReadOnly)
                throw new NotSupportedException("Dictionary is read-only.");

            map.Clear();
        }

        public bool Remove(string key)
        {
            if (key == null)
                throw new ArgumentNullException("Key is null.");
            if (IsReadOnly)
                throw new NotSupportedException("Dictionary is read-only.");

            for (int i = 0; i < Count; i++)
                if (map[i].Key == key)
                {
                    map.Remove(map[i]);
                    return true;
                }

            return false;
        }

        public bool Contains(KeyValuePair<string, int> item)
        {
            // Determines wether the collection contains the item
            throw new NotImplementedException();
        }

        public bool ContainsKey(string key)
        {
            // Checks if the dictonary contains an item with the specified key
            throw new NotImplementedException();
        }

        public void CopyTo(KeyValuePair<string, int>[] array, int arrayIndex)
        {
            // Copies the items of the collection into an array, starting from index
            throw new NotImplementedException();
        }

        public bool Remove(KeyValuePair<string, int> item)
        {
            // Removes the item from the collection
            throw new NotImplementedException();
        }

        public bool TryGetValue(string key, [MaybeNullWhen(false)] out int value)
        {
            // Gets the value associated with the specified key
            throw new NotImplementedException();
        }

        public IEnumerator<KeyValuePair<string, int>> GetEnumerator()
        {
            // Returns an enumerator that iterates through a collection
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
