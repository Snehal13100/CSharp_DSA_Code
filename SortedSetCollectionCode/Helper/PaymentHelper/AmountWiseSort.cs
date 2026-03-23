using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedSetCollectionCode.Helper.PaymentHelper
{
    public class AmountWiseSort : IComparer<Entity.Payment>
    {
        public int Compare(Entity.Payment? x, Entity.Payment? y)
        {
            return x.Amount.CompareTo(y.Amount);
        }
    }
}
