using System;
using System.Threading.Tasks;
namespace BasicPracticeCode
{
    public class NumberLoop
    {
        public static void PrintNumbers()
        {
//            Task Logic:
//Ask user a number n
//Print numbers from 1 to n

            Console.WriteLine("Enter a number:");
            int n = Convert.ToInt32(Console.ReadLine());

            for(int i=1; i<=n; i++)
            {
                Console.WriteLine(i);

            }

        }
    }
}
