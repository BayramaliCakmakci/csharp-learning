
using System;

namespace NullableTypes
{
    class Student
    {
        public string Name { get; set; }
        public int? Grade { get; set; }
        public string? MiddleName { get; set; }

        public Student(string name, int? grade, string? middleName)
        {
            Name = name;
            Grade = grade;
            MiddleName = middleName;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}");

            if (Grade.HasValue)
            {
                Console.WriteLine($"Grade: {Grade.Value}");
            }
            else
            {
                Console.WriteLine("Grade: Not available");
            }

            Console.WriteLine(
                $"Middle name: {MiddleName ?? "Unknown"}"
            );
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 1. NULLABLE VALUE TYPES
            Console.WriteLine("=== NULLABLE VALUE TYPES ===");

            int? score = null;

            Console.WriteLine($"Has value: {score.HasValue}");
            Console.WriteLine($"Default value: {score.GetValueOrDefault()}");
            Console.WriteLine($"Fallback value: {score ?? -1}");

            score = 85;

            Console.WriteLine($"Updated score: {score.Value}");

            // 2. NULL-COALESCING OPERATOR
            Console.WriteLine("\n=== NULL COALESCING ===");

            string? username = null;

            string displayName = username ?? "Guest";

            Console.WriteLine($"Display name: {displayName}");

            // 3. NULL-COALESCING ASSIGNMENT
            Console.WriteLine("\n=== NULL COALESCING ASSIGNMENT ===");

            username ??= "DefaultUser";

            Console.WriteLine($"Username: {username}");

            // 4. NULL-CONDITIONAL OPERATOR
            Console.WriteLine("\n=== NULL CONDITIONAL ===");

            string? message = null;

            int? length = message?.Length;

            Console.WriteLine($"Message length: {length ?? 0}");

            message = "Hello CSharp";

            Console.WriteLine($"Updated length: {message?.Length}");

            // 5. NULLABLE REFERENCE TYPES
            Console.WriteLine("\n=== NULLABLE REFERENCE TYPES ===");

            Student student1 = new Student("Alice", 90, null);
            Student student2 = new Student("Bob", null, "James");

            student1.DisplayInfo();

            Console.WriteLine();

            student2.DisplayInfo();

            // 6. NULL PATTERN MATCHING
            Console.WriteLine("\n=== NULL PATTERN MATCHING ===");

            if (student2.Grade is null)
            {
                Console.WriteLine("Bob's grade is not available.");
            }

            if (student1.Grade is int validGrade)
            {
                Console.WriteLine($"Alice's grade: {validGrade}");
            }
        }
    }
}
