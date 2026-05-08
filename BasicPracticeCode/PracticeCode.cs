using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicPracticeCode
{
    public  class PracticeCode
    {
        public static void showMsg()
        {
            //Console.WriteLine("Hello Snehal Tirpude");
            // 👉 Write full program:
            //Ask name
            //Ask age
            //Print:
            //Hello Snehal, you are 21 years old

            Console.WriteLine("Enter your Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter your Age");
            int age = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Hello {name} , you are {age} years old.");
            

            
        }

    }

}
