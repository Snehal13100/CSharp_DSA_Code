using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedSetCollectionCode.Entity
{
    public class Payment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Amount { get; set; }
       

    public Payment(int id, string name,double amount)
        {
            Id = id;
            Name = name;
            Amount = amount;
        }

        public override string ToString()
        {

            return $"Id: {Id}, Name: {Name}, Amount: {Amount}";
        }
    }
}
