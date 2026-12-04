using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Map
{
    class Map<TKey, TValue> : IDictionary<TKey, TValue>
    {
        bool readOnly;  // Variable, telling if the map is allowed to be changed or not
        List<KeyValuePair<TKey, TValue>> dictionary;    // The dictionary

        public Map()
        {
            readOnly = false;
            dictionary = new List<KeyValuePair<TKey, TValue>>();
        }

        // TODO! Don't forget the exceptions!

        // -------------------- PROPERTIES -------------------- //

        // Gets or sets the element with the specified key:
        public TValue this[TKey key]
        {
            // Returns the value for the specified key:
            get
            {
                if (key == null)
                    throw new ArgumentNullException("Key is null.");

                for (int i = 0; i < dictionary.Count; i++)
                    if (EqualityComparer<TKey>.Default.Equals(dictionary[i].Key, key))      // Generic equality comparer to check if the key is equal to the key in the dictionary
                        return dictionary[i].Value;

                throw new KeyNotFoundException("Key not found.");
            }

            // Sets the value for the specified key:
            set
            {
                if(key == null)
                    throw new ArgumentNullException("Key is null.");   // Throws an exception if the key is null
                if (IsReadOnly)
                    throw new NotSupportedException("Dictionary is read-only.");

                // If key already exists, the value is updated
                for (int i = 0; i < dictionary.Count; i++)
                    if (EqualityComparer<TKey>.Default.Equals(dictionary[i].Key, key))
                    {
                        KeyValuePair<TKey, TValue> tmpItem = new KeyValuePair<TKey, TValue>(key, value);
                        dictionary[i] = tmpItem;
                        return;
                    }

                // Else the new KeyValuePair is added to the dictionary
                dictionary.Add(new KeyValuePair<TKey, TValue>(key, value));
            }
        }

        // List with all the keys:
        public ICollection<TKey> Keys => dictionary.Select(pair => pair.Key).ToList();

        // List with all the values:
        public ICollection<TValue> Values => dictionary.Select(pair => pair.Value).ToList();

        // Number of pairs in the dictionary:
        public int Count => dictionary.Count;

        public bool IsReadOnly => readOnly;

        // -------------------- METHODS --------------------
        public void Add(TKey key, TValue value)
        {
            if(key == null)
                throw new ArgumentNullException("Key is null.");

            if (IsReadOnly)
                throw new NotSupportedException("Dictionary is read-only.");

            for (int i = 0; i < Count; i++)
                if (EqualityComparer<TKey>.Default.Equals(dictionary[i].Key, key)) 
                    throw new ArgumentException("Key already exists.");

            dictionary.Add(new KeyValuePair<TKey, TValue>(key, value));
        }

        public void Add(KeyValuePair<TKey, TValue> item)
        {
            Add(item.Key, item.Value);  // Uses the Add method above instead of implementing the same thing
        }

        public void Clear()
        {
            if (IsReadOnly)
                throw new NotSupportedException("Dictionary is read-only.");

            dictionary.Clear();
        }

        public bool Remove(TKey key)      // Removes the item by key, regardless of the value
        {
            if (key == null)
                throw new ArgumentNullException("Key is null.");
            if (IsReadOnly)
                throw new NotSupportedException("Dictionary is read-only.");

            for (int i = 0; i < Count; i++)
                if (EqualityComparer<TKey>.Default.Equals(dictionary[i].Key, key))
                {
                    dictionary.Remove(dictionary[i]);
                    return true;
                }

            return false;
        }

        public bool Remove(KeyValuePair<TKey, TValue> item)          //  Removes the item by key and value 
        {
            if (Contains(item))     // Checks if the item is in the collection, and if it is, removes it
                return Remove(item.Key);
            else
                return false;
        }

        public bool Contains(KeyValuePair<TKey, TValue> item)
        {
            // Determines wether the collection contains the item
            if(item.Key == null)
                throw new ArgumentNullException("Key is null.");
            for(int i = 0; i < Count; i++)
                if (EqualityComparer<TKey>.Default.Equals(dictionary[i].Key, item.Key) && EqualityComparer<TValue>.Default.Equals(dictionary[i].Value, item.Value))
                    return true;
            return false;
        }

        public bool ContainsKey(TKey key)
        {
            // Checks if the dictonary contains an item with the specified key
            if(key == null)
                throw new ArgumentNullException("Key is null.");
            for (int i = 0; i < Count; i++)
                if (EqualityComparer<TKey>.Default.Equals(dictionary[i].Key, key))
                    return true;
            return false;
        }

        public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
        {
            // Copies the items of the collection into an array, starting from index, with a few exceptions
            if(array == null)
                throw new ArgumentNullException("Array is null.");
            if(arrayIndex < 0 || arrayIndex > array.Length)
                throw new ArgumentOutOfRangeException("Array index is out of range.");
            if (array.Length - arrayIndex < Count)
                throw new ArgumentException("Array is too small.");

            for(int i = 0; i < Count; i++)
                array[arrayIndex + i] = dictionary[i];
        }

        public bool TryGetValue(TKey key, [MaybeNullWhen(false)] out TValue value)
        {
            // Gets the value associated with the specified key
            if(key == null)
                throw new ArgumentNullException("Key is null.");
            
            for(int i = 0; i < Count; i++)
                if (EqualityComparer<TKey>.Default.Equals(dictionary[i].Key, key))
                {
                    value = dictionary[i].Value;
                    return true;
                }
            
            value = default;    // If the key isnt found, the value is set to default
            return false;
        }

        public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
        {
            // Returns an enumerator that iterates through a collection

            for (int i = 0; i < Count; i++)
                yield return dictionary[i];
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
