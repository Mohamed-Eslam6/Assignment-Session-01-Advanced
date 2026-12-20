using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_01_Advanced.Q20
{
    internal class Cache<TKey, TValue> where TKey : notnull
    {
        private readonly Dictionary<TKey, (TValue Value, DateTime Expiry)> _items = new();
        private readonly TimeSpan _lifetime;

        public Cache(TimeSpan lifetime)
        {
            _lifetime = lifetime;
        }

        public void Add(TKey key, TValue value)
        {
            _items[key] = (value, DateTime.UtcNow + _lifetime);
        }

        public TValue? Get(TKey key)
        {
            if (Contains(key))
            {
                return _items[key].Value;
            }
            return default;
        }

        public bool Remove(TKey key)
        {
            return _items.Remove(key);
        }

        public bool Contains(TKey key)
        {
            if (!_items.TryGetValue(key, out var item))
            {
                return false;
            }
            if (item.Expiry > DateTime.UtcNow)
            {
                return true;
            }
            _items.Remove(key);
            return false;
        }
    }
}
