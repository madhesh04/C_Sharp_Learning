
using System;
using MyFirstApp;
using MyFirstApp.Math;

public class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("c# Programming Language Learning");


        //OverFlowExample   
        checked
        {
            try
            {
                byte number = 255;  
                number += 1;
                Console.WriteLine(number);
            }
            catch (Exception)
            {
                Console.WriteLine("OverFlow Error");
            }

        }

        // Variables Example 

        int number1 = 1;
        float radius = 2.0f;
        char character = 'a';
        string Name = "Madhesh";
        bool isworking = true;


        var number2 = 1;
        var radius1 = 2.0f;
        var character1 = 'a';
        var Name1 = "Madhesh";
        var isworking1 = true;


        // Single Line Comments

        /*
         This is multi line commen ts
         */

        Console.WriteLine(number1);
        Console.WriteLine(radius);
        Console.WriteLine(character);
        Console.WriteLine(Name);
        Console.WriteLine(isworking);

        // Format String -> Templates

        Console.WriteLine("{0}, {1}, {2}, {3}, {4}", number2, radius1, character1, Name1, isworking1);
        Console.WriteLine("{0} {1}", byte.MinValue, byte.MaxValue);


        // Conversion Example

        // Implicit Conversion
        int number3 = 1;
        float radius2 = number3;  // Here the bits are prefixed with 0s to make it a float
        Console.WriteLine(radius2);


        // Explicit Conversion
        float radius3 = 2.0f;
        int number4 = (int)radius3;
        Console.WriteLine(number4);

        float @int = 1000;
        int number5 = (byte)@int; // Data Loss Happened
        Console.WriteLine(number5);


        // Non - compatible Conversion

        string number6 = "1000";
        int number7 = Convert.ToInt32(number6);
        Console.WriteLine(number7);


        try
        {
            string number8 = "1000";
            int number9 = Convert.ToByte(number8);
            // System.OverflowException: Value was either too large or too small for an unsigned byte.
            Console.WriteLine(number9);
        }
        catch (Exception)
        {
            Console.WriteLine("Cannot convert to byte");
        }
        finally
        {
            Console.WriteLine("Finally Block");
        }

        // Operators Example

        var a = 10;
        var b = 20;
        var c = 30;

        Console.WriteLine(a + b * c);

        // Operator Precedence Example
        Console.WriteLine((a + b) * c);

        //Comparison Operators Example op === Always return boolean value (true or false)
        Console.WriteLine(a > b);
        Console.WriteLine(a == b);
        Console.WriteLine(a < b);
        Console.WriteLine(a != b);

        Console.WriteLine("Not Operator Changed the Value");
        Console.WriteLine(!(a != b));

        // Logical Operators Example
        Console.WriteLine("This is logical operator example");
        Console.WriteLine(c > b && c > a);
        Console.WriteLine(c > b || c > a);
        Console.WriteLine(!(c > b || c > a));



        //Classes 

        var person = new Person
        {
            Name = "Madhesh",
            Description = "This is description",
            Age = 30
        };
        person.Details();


        var person1 = new Person
        {
            Name = "Jagath",
            Description = "This is description",
            Age = 20
        };
        person1.Details();

        // Accessing a static method

        Person.StaticMethod();


        var calc = new Calculator();
        Console.WriteLine($"The sum of a + b is : {calc.Add(10, 20)}");



        // Array Declaration and Initialization Example

        int[] numbers = new int[4]; // The new keyword is used to create an instance of the array.
                                    // The size of the array is specified in the square brackets.
                                    // In this case, the array can hold 3 integers.

        // Shorthand Array Declaration and Initialization Example with obj initializing syntax
        var cars = new string[] { "BMW", "Toyota", "Honda" };

        Console.WriteLine(cars[0]);
        Console.WriteLine(cars[1]);
        Console.WriteLine(cars[2]);


        numbers[0] = 1;
        numbers[1] = 2;
        numbers[2] = 3;

        Console.WriteLine(numbers[0]);
        Console.WriteLine(numbers[1]);
        Console.WriteLine(numbers[2]);
        Console.WriteLine(numbers[3]); // Print Zero since the default value is 0 for int type

        var flag = new bool[3]; // Default value is false for bool type
        flag[2] = true;
        Console.WriteLine(flag[0]);
        Console.WriteLine(flag[1]);
        Console.WriteLine(flag[2]);


        // Strings

        string firstName = "Madhesh";
        string lastName = "Prasath";
        Console.WriteLine($"This is my name: {firstName}");

        // String Concatenation Example
        var fullName = firstName + " " + lastName;

        // string Formatting Example
        string formattedString = string.Format("My name is {0} {1}", firstName, lastName);
        Console.WriteLine(formattedString);

        // Joining Strings Example

        string joinedString = string.Join(",", firstName, lastName);
        Console.WriteLine(joinedString);

        // string access example
        Console.WriteLine(firstName[0]);

        Console.WriteLine(firstName[1]);

        // Strings are Immutable Example - once you create a string, you cannot change it.
        // You can only create a new string with the desired changes.

        var @char = firstName[0];
        Console.WriteLine($"The first character of the first name is: {@char}");

        //Verbatim Strings - They are used to represent file paths and multi-line strings.
        //They are prefixed with the @ symbol.
        string path = @"c:\projects\project1\folder1
c:\projects\project1\folder3
c:\projects\project1\folder2";

        Console.WriteLine(path);


        Console.WriteLine("\n");


        string path1 = "c:\\projects\\project1\\folder1\nc:\\projects\\project1\\folder3\nc:\\projects\\project1\\folder2";

        Console.WriteLine(path1);


        // Enums Example

        Console.WriteLine("This is enum example");
        Console.WriteLine((int)ShippingMethod.Express);

        // If we are getting only the numbers insted of the enum name,
        // we can cast the enum to int type.

        var methodid = 3;

        Console.WriteLine((ShippingMethod)(methodid));


        var methodName = "Express"; // Converting it to enum type

        var shippingMethod = (ShippingMethod)Enum.Parse(typeof(ShippingMethod), methodName);
        Console.WriteLine(shippingMethod);
        Console.WriteLine(shippingMethod.GetType());

    }
}