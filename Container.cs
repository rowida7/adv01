using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace adv01
{
    //Q2: Write a generic class Container<T> with Add and Get methods.

    //Q7:struct constrain // Q8:class constrain //Q9:'new()' constraint //Q10: Interface constrain
    //Q12:multiple constraints example
    internal class Container<T> //where T : class ,INumber<T>, new()//struct 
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

        public static int Counter = 0;
        public Container() { Counter++; }
    }
}
