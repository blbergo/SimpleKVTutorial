using System;
using System.Collections.Generic;
using System.Text;
using Ardalis.GuardClauses;

namespace SimpleKVLibrary.Store
{
    public class DictionaryStore : IStore
    {
        public readonly Dictionary<string, object> _store = [];

        public bool Set<T>(string key, T value)
        {
            Guard.Against.NullOrEmpty(key, nameof(key));
            _store[key] = value!;
            return true;
        }

        public T? Get<T>(string key)
        {
            Guard.Against.NullOrEmpty(key, nameof(key));
            if (_store.TryGetValue(key, out var value))
            {
                return (T?)value;
            }
            return default;
        }

        public bool Remove(string key)
        {
            Guard.Against.NullOrEmpty(key, nameof(key));
            return _store.Remove(key);
        }

        public bool Contains(string key)
        {
            Guard.Against.NullOrEmpty(key, nameof(key));
            return _store.ContainsKey(key);
        }
    }
    }
