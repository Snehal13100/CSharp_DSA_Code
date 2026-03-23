using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SortedSetCollectionCode.Entity
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Marks { get; set; }

        public Student(int id, string name, double marks)
        {
            Id = id;
            Name = name;
            Marks = marks;

        }

        public override string ToString()
        {
            return $"Id:{Id}, Name:{Name}, Marks:{Marks}";
        }

        public int Compare(Student? x, Student? y)
        {
            return x.Name.CompareTo(y.Name);
        }
    }
}
