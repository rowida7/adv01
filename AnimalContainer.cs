using System;
using System.Collections.Generic;
using System.Text;

namespace adv01
{
    //Q11:base class constraint
    internal class AnimalContainer<T> where T :Animal
    {
        public void MakeEat(T animal)
        {
            animal.Eat();
        }

    }
}
