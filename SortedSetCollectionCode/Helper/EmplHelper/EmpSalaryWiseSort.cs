using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedSetCollectionCode.Helper.EmplHelper
{
    public class EmpSalaryWiseSort: IComparer<Entity.Employee>
    {
        public int Compare(Entity.Employee? x, Entity.Employee? y)
        {
            return x.Salary.CompareTo(y.Salary);
        }
   
        
    }
}
