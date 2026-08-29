using System.Numerics;

namespace adv01
{ 
    internal class Program
    {
        //Q4: Write Swap<T> method.
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        static void Main(string[] args)
        {
            #region Theorical
            //Q1: What is a generic class? Why use generics ?
            // a class that accept any type of data that is being detected in compilation
            // Code Reusablility, type saftey, Better Performance, Cleaner Code

            //Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
            //when class or method can accept more than one generic type to specify later

            //Q4: What is a generic method? 
            // a method that accept any type that is specified on call
            int x = 8, y = 9;
            Swap<int>(ref x, ref y);
            #endregion

        }
    }
}
