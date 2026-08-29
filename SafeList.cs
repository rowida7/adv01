using System;
using System.Collections.Generic;
using System.Text;

namespace adv01
{
    //Q14: Write a SafeList<T> that returns default when the index is invalid.
    internal class SafeList<T> 
    {
        private List<T> _list = new List<T>();

        public void Add(T item)
        {
            _list.Add(item);
        }


        public T GetById(int index)
        {
            if (_list.Count == 0 || _list is null || index < 0)
                return default;

            return _list[index];
        }
    }
}
