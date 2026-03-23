using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedSetCollectionCode.Helper.UserHelper
{
    public class UsernameWiseSort: IComparer<Entity.User>
    {
        public int Compare(Entity.User? x, Entity.User? y)
        {
            return x.Username.CompareTo(y.Username);
        }
   
    }
}
