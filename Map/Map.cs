using System.Collections;
using System.Security.Cryptography;

namespace Map
{
    class Map : IDictionary<string, object>
    {
        // The collection/dictionary

        public Map()
        {
            // Initiate the dictionary
        }

        public object this[string key] { get; set; } 
        public ICollection<string> Keys { get; }
        public ICollection<object> Values { get; }
        public int Count { get; }
        public bool IsReadOnly { get; }

        // TODO! Implement the required exceptions for each method
        public void Add(string key, object value)
        {
            // Takes a key and an object and adds into the dictonary/map
        }

        public void Add(KeyValuePair<string, object> item)
        {
            // Adds a key-value pair to the map
        }

        public bool ContainsKey(string key)
        {
            // Checks if the dictonary contains an item with the specified key
        }

        public bool Contains(KeyValuePair<string, object> item)
        {
            // Determines wether the key-value pair exists
        }

        public bool Remove(string key)
        {
            // Removes the item with the specified key
            // Returns true if it was successfully removed, otherwise false
        }

        public bool Remove(KeyValuePair<string, object> item)
        {
            // Removes the key-value item
            // Returns true if it was successfully removed, otherwise false
        }

        public bool TryGetValue(string key, out object value)
        {
            // Gets the value associated with the specified key
            // True if the item exists, otherwise false
        }

        public void Clear()
        {
            // Removes all items (key-value pairs)
        }

        public void CopyTo(KeyValuePair<string, object>[], int index)
        {
            // Copies the key-value pair collection into an array, starting from index
        }

        public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
        {
            // Returns an enumerator that iterates through a collection
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
