using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Map
{
    class Map<TKey, TValue> : IDictionary<string, int>
    {
        // The collection/dictionary
        Hashtable map;

        public Map()
        {
            map = new Hashtable();
        }

        // TODO! Don't forget the exceptions!

        public int this[string key] { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public ICollection<string> Keys => throw new NotImplementedException();

        public ICollection<int> Values => throw new NotImplementedException();

        public int Count => throw new NotImplementedException();

        public bool IsReadOnly => throw new NotImplementedException();

        public void Add(string key, int value)
        {
            // Takes a key and an int and adds into the dictonary
            throw new NotImplementedException();
        }

        public void Add(KeyValuePair<string, int> item)
        {
            // Adds a key-value pair to the collection
            throw new NotImplementedException();
        }

        public void Clear()
        {
            // Removes all items from the collection
            throw new NotImplementedException();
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

        public bool Remove(string key)
        {
            // Removes the item with the specified key from the dictionary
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
