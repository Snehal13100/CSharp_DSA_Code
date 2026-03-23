using SortedSetCollectionCode.Entity;
using SortedSetCollectionCode.Helper.EmplHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedSetCollectionCode
{
    public class EmployeeDataCall
    {
       public static void Run()
        {
            //using name sorting
            //EmpNameWiseSort enws = new EmpNameWiseSort();

            //using salary sorting

            EmpSalaryWiseSort esws = new EmpSalaryWiseSort();

            SortedSet<Employee> emp = new SortedSet<Employee>(esws);
            //SortedSet<Employee> emp = new SortedSet<Employee>(enws);

            Employee emp1 = new Employee(127, "Snehal", 6900);
            Employee emp2 = new Employee(254, "Willems", 3683);
            Employee emp3 = new Employee(365, "Patil", 4500);
            Employee emp4 = new Employee(368, "Elone", 89200);

            emp.Add(emp1);
            emp.Add(emp2);
            emp.Add(emp3);
            emp.Add(emp4);

            foreach (var e in emp)
            {
                Console.WriteLine(e);
            }

        }

    }
}
