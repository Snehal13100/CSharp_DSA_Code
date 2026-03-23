using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedSetCollectionCode.Helper.StudHelper
{
    public class NameWiseSort: IComparer<Entity.Student>
    {
        public int Compare(Entity.Student? x, Entity.Student? y)
        {
            return x.Name.CompareTo(y.Name);
        }
    }
}
