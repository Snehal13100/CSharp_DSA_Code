using SortedSetCollectionCode.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedSetCollectionCode.Helper.StudHelper
{
    public class IdWiseSort : Comparer<Entity.Student>
    {
        public override int Compare(Entity.Student? x, Entity.Student? y)
        {
            return x.Id.CompareTo(y.Id);
        }
    }
}
