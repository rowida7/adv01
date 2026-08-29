using System;
using System.Collections.Generic;
using System.Text;

namespace adv01
{
    //Q2: Write a generic class Container<T> with Add and Get methods.
    
    internal class Container<T> where T : class //struct //Q7:struct constrain // Q8:class constrain
    {
        private T Vlaue;
        public void Add(T value)
        {
            Vlaue = value;
        }

        public T Get() 
        {
            return Vlaue;   
        }
    }
}
