using SortedSetCollectionCode.Entity;
using SortedSetCollectionCode.Helper.PaymentHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedSetCollectionCode
{
    public class PaymentDataCall
    {
        public static void Run()
        {
            AmountWiseSort aws = new AmountWiseSort();
            SortedSet<Payment> pay = new SortedSet<Payment>(aws);

            Payment p1 = new Payment(234, "Snehal", 5910);
            Payment p2 = new Payment(274, "Tirpude", 5680);
            Payment p3 = new Payment(239, "Chaku", 680);
            Payment p4 = new Payment(257, "Lata", 900);

            pay.Add(p1);
            pay.Add(p2);
            pay.Add(p3);
            pay.Add(p4);

            foreach ( var p in pay)
            {
                Console.WriteLine(p);
            }


        }
    }
}
