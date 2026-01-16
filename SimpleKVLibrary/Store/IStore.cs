using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleKVLibrary.Store
{
    public interface IStore
    {
        /// <summary>
        /// Associates the specified value with the given key in the underlying storage, replacing any existing value
        /// for that key.
        /// </summary>
        /// <typeparam name="T">The type of the value to store.</typeparam>
        /// <param name="key">The key with which the value will be associated. Cannot be null or empty.</param>
        /// <param name="value">The value to store for the specified key.</param>
        bool Set<T>(string key, T value);

        /// <summary>
        /// Attempts to retrieve the value associated with the specified key from the underlying storage.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="key"></param>
        /// <returns></returns>
        T? Get<T>(string key);

        /// <summary>
        /// Removes the element with the specified key from the collection.
        /// </summary>
        /// <param name="key">The key of the element to remove. Cannot be null.</param>
        /// <returns>true if the element is successfully removed; otherwise, false. This method also returns false if the key was
        /// not found in the collection.</returns>
        bool Remove(string key);

        /// <summary>
        /// Determines whether the collection contains an element with the specified key.
        /// </summary>
        /// <param name="key">The key to locate in the collection. Cannot be null.</param>
        /// <returns>true if the collection contains an element with the specified key; otherwise, false.</returns>
        bool Contains(string key);
    }
}
