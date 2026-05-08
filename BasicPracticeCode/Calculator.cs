using System;
using System.Collections.Generic;
namespace BasicPracticeCode
{
    public class Calculator
    {
        public static void Operations()
        {
            Console.WriteLine("Choose Operation: ");
            Console.WriteLine("1. Add");
            Console.WriteLine("2. Subtract");
            Console.WriteLine("3. Mutiply");
            Console.WriteLine("4. Divide");

            Console.Write("Enter your Choice:  ");
            int choice = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enetr first number: ");
            int num1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number: ");
            int num2 = Convert.ToInt32(Console.ReadLine());

            if (choice == 1)
            {
                 Console.WriteLine("Addition of two number Result is: " + (num1 , num2));
            }
            else if (choice == 2) { }
            else if (choice == 3) { }
            else if(choice == 4) { }
            else { }
        }
    }
}
