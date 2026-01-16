using Ardalis.GuardClauses;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleKVLibrary.Store
{
    public class MemoryStore : IStore
    {
        private readonly MemoryCache _cache = new(new MemoryCacheOptions());

        public bool Set<T>(string key, T value)
        {
            Guard.Against.NullOrEmpty(key, nameof(key));
            _cache.Set(key, value);
            return true;
        }

        public T? Get<T>(string key)
        {
            Guard.Against.NullOrEmpty(key, nameof(key));
            if (_cache.TryGetValue(key, out var value))
            {
                return (T?)value;
            }
            
            if(typeof(T) == typeof(string))
            {
                return (T?)(object?)string.Empty;
            }
            return default;
        }

        public bool Remove(string key)
        {
            Guard.Against.NullOrEmpty(key, nameof(key));
            _cache.Remove(key);
            return true;
        }

        public bool Contains(string key)
        {
            Guard.Against.NullOrEmpty(key, nameof(key));
            return _cache.TryGetValue(key, out _);
        }
    }
}
