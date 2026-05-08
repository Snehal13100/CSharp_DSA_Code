using System;
namespace BasicPracticeCode
{
    public class StudentResult
    {
        public void CheckResult()
        {
            //            Take name
            //Take marks
            //Print:
            //            Distinction(>= 75)
            //First Class(>= 50)
            //Pass(>= 35)
            //Fail(< 35)

            Console.WriteLine("Enter Student Name:");
            string name = Console.ReadLine();
            Console.WriteLine("Enter Student Marks:");
            int marks = Convert.ToInt32(Console.ReadLine());


            if (marks >= 75)
            {
                Console.WriteLine($"Congratulations {name}, you have achieved Distinction with marks {marks}.");
            }
            else if (marks >= 50)
            {
                Console.WriteLine($"Well done {name}, you have achieved First Class with marks {marks}.");
            }
            else if (marks >= 35)
            {
                Console.WriteLine($"Good effort {name}, you have passed with marks {marks}.");
            }
            else
            {
                Console.WriteLine($"Sorry {name}, you have failed with marks {marks}. Better luck next time!");

            }
        }
    }
}
