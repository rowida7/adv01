using System;
using System.Collections.Generic;
using System.Text;

namespace adv01
{
    //Q20: Complete Exercise -Create a generic Cache < TKey, TValue>with Add, Get, Remove, Contains, and expiration support.
    internal class Cache<TKey, TValue>
    {
        private Dictionary<TKey, TValue> dictionary;

        public Cache()
        {
            dictionary = new Dictionary<TKey, TValue>();
        }

        public void Add(TKey key, TValue value)
        {
            dictionary[key] = value;    
        }

        public TValue Get(TKey key) 
        {
            return dictionary[key];
        }

        public void Remove(TKey key)
        {
           dictionary.Remove(key);
        }

        public bool Contains(TKey key)
        {
            return dictionary.ContainsKey(key);
        }

    }
}
