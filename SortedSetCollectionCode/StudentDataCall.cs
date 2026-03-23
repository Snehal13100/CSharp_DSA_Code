using SortedSetCollectionCode.Entity;
using SortedSetCollectionCode.Helper.StudHelper;
using System;
using System.Collections.Generic;

namespace SortedSetCollectionCode
{
    public class StudentDataCall
    {
        public static void Run()
        {
            NameWiseSort nws = new NameWiseSort();
            SortedSet<Student> stud = new SortedSet<Student>(nws);

            Student s1 = new Student(103, "Snehal", 84);
            Student s2 = new Student(107, "Pavi", 94);
            Student s3 = new Student(108, "Tirpude", 74);
            Student s4 = new Student(110, "Lata", 70);

            stud.Add(s1);
            stud.Add(s2);
            stud.Add(s3);
            stud.Add(s4);

            Console.WriteLine("Sorted using Name : \n");

            foreach (var s in stud)
            {
                Console.WriteLine($"{s.Id} {s.Name} {s.Marks}");
            }


            Console.WriteLine("=====================================================================");

            IdWiseSort idws = new IdWiseSort();
            SortedSet<Student> stud1 = new SortedSet<Student>(idws);


            Student st1 = new Student(103, "Snehal", 84);
            Student st2 = new Student(107, "Pavi", 94);
            Student st3 = new Student(108, "Tirpude", 74);
            Student st4 = new Student(110, "Lata", 70);

            stud1.Add(s1);
            stud1.Add(s2);
            stud1.Add(s3);
            stud1.Add(s4);
            Console.WriteLine("Sorted using Id : \n");
            foreach (var s in stud1)
            {
                Console.WriteLine(s);
            }
        }
    }
}