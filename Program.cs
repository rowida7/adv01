using System.Data;
using System.Numerics;

namespace adv01
{ 
    internal class Program
    {
        #region Q4: Write Swap<T> method.
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        #endregion

        #region Q5: Write a generic method FindMax<T> that finds maximum value
        public static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            if (items is not null && items.Length > 0)
            {
                T max = items[0];
                foreach (T item in items)
                {
                    if (item.CompareTo(max)>0)
                    {
                        max = item;
                    }
                }
                return max;
            }

            return default;
        }
        #endregion
        static void Main(string[] args)
        {
            #region Questions
            //Q1: What is a generic class? Why use generics ?
            // a class that accept any type of data that is being detected in compilation
            // Code Reusablility, type saftey, Better Performance, Cleaner Code

            //Q3:What are multiple type parameters? Write Pair<TKey, TValue>.
            //when class or method can accept more than one generic type to specify later

            //Q4: What is a generic method? 
            // a method that accept any type that is specified on call
            int x = 8, y = 9;
            Swap<int>(ref x, ref y);

            //Q5:
            int[] list = [2, 5, 7, 32, 1, 22, 4];
            Console.WriteLine(FindMax<int>(list));

            string[] names = ["Basel", "Ahmed", "Khaled", "Zena", "Ola"];
            Console.WriteLine(FindMax<string>(names));

            //Q6: What is a generic interface? Write IRepository<T>. 
            // it's an interface that declare generic CRUD

            //Q7: What is the 'struct' constraint? Write an example.
            // a constrain that determine that the type of genertic should be only struct 

            //Q8: What is the 'class' constraint? Write an example.
            // a constrain that determine that the type of genertic should be only class 

            //Q9: What is the 'new()' constraint? Write an example.
            // parameterless constructor constrain
            Container<Pair<int, string>> container = new Container<Pair<int, string>>();


            //Q10: What is the interface constraint? Write an example.
            // a constrain that allow only types that implement specific interface


            //Q11: What is the base class constraint? Write an example.
            //T must inherit from a specific class.

            //Q12: How do you apply multiple constraints? Write an example.
            // add the primary => secondary => constructor constrains in order

            //Q13: What does the 'default' keyword do in generics?
            // it return a default value base on the type
            // null => referenc type
            // 0 => numerical
            // false => boolean


            // Q14
            SafeList<int> numbers = new SafeList<int>();

            numbers.Add(10);
            numbers.Add(20);

            Console.WriteLine(numbers.GetById(0)); 
            //Console.WriteLine(numbers.GetById(10));


            //Q15: What is covariance? Explain the 'out' keyword.
            //Q16: What is contravariance? Explain the 'in' keyword.
            //Q17: What is the difference between covariance and contravariance?

            //allowing T type to be accepted or not based on In/Out Keyword




            //Q18: How do static members work in generic types?
            // it's independent for each type
            Container<int>.Counter++;
            Container<int>.Counter++;
            Container<int>.Counter++;
            Console.WriteLine(Container<int>.Counter);
            Container<string>.Counter++;
            Console.WriteLine(Container<string>.Counter);

            //Q19: How can you inherit from a generic class?
            //it inherite the class and determine the type or inherite it as generic


            //Q20
            Cache<string, string> cache = new();

            cache.Add("name", "John");

            Console.WriteLine(cache.Get("name"));     
            Console.WriteLine(cache.Contains("name"));
            cache.Remove("name");

            Console.WriteLine(cache.Contains("name"));
            #endregion

        }
    }
}
