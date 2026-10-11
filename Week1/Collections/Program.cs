/* --ARRAY EXAMPLE--

using System;

namespace Collections
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] grades = { 85, 90, 72, 68, 95 };

            Console.WriteLine("Grades:");

            foreach (int grade in grades)
            {
                Console.WriteLine(grade);
            }


            Console.WriteLine($"Total grades: {grades.Length}");
        }
    }
} */

/* --LIST EXAMPLE--
using System;
using System.Collections.Generic;

namespace Collections
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> students = new List<string>();

            students.Add("Ali");
            students.Add("Ayse");
            students.Add("Mehmet");

            Console.WriteLine("Students:");

            foreach (string student in students)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine($"Student count: {students.Count}");

            students.Remove("Ayse");
            

            Console.WriteLine("\nAfter remove:");

            foreach (string student in students)
            {
                Console.WriteLine(student);
            }
        }
    }
} */

/* --DICTIONARY EXAMPLE--
using System;
using System.Collections.Generic;

namespace Collections
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<int, string> students = new Dictionary<int, string>();

            students.Add(101, "Ali");
            students.Add(102, "Ayse");
            students.Add(103, "Mehmet");

            Console.WriteLine(students[101]);

            foreach (KeyValuePair<int, string> student in students)
            {
                Console.WriteLine($"{student.Key} - {student.Value}");
            }

            if (students.ContainsKey(102))
            {
                Console.WriteLine("Student 102 exists.");
            }
        }
    }
} */