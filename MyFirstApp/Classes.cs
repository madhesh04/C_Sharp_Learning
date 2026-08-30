using System;
using System.Collections.Generic;
using System.Text;

namespace MyFirstApp
{

    public class Person
    {
        public string Name;
        public string Description;
        public int Age;

        public void Details()
        {
            Console.WriteLine($"My Name is {Name} and then my age is {Age}");
        }

        public static void StaticMethod()
        {
            Console.WriteLine("This is static method");
        }
    }
}
