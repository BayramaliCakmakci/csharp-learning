
using System;
using System.Linq;

namespace EnumAndTuple
{
    enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered
    }

    [Flags]
    enum FilePermission
    {
        None = 0,
        Read = 1,
        Write = 2,
        Execute = 4,
        All = Read | Write | Execute
    }

    class Program
    {
        // Returns two values using a tuple
        static (int min, int max) FindMinMax(int[] numbers)
        {
            int minimum = numbers.Min();
            int maximum = numbers.Max();

            return (minimum, maximum);
        }

        static void Main(string[] args)
        {
            // 1. ENUM
            Console.WriteLine("=== ENUM ===");

            OrderStatus status = OrderStatus.Shipped;

            Console.WriteLine($"Status: {status}");
            Console.WriteLine($"Numeric value: {(int)status}");

            // 2. FLAGS ENUM
            Console.WriteLine("\n=== FLAGS ENUM ===");

            FilePermission permissions =
                FilePermission.Read | FilePermission.Write;

            Console.WriteLine($"Permissions: {permissions}");

            bool canExecute =
                permissions.HasFlag(FilePermission.Execute);

            Console.WriteLine($"Can execute: {canExecute}");

            // Add Execute permission
            permissions |= FilePermission.Execute;

            Console.WriteLine($"Updated permissions: {permissions}");

            // Remove Write permission
            permissions &= ~FilePermission.Write;

            Console.WriteLine($"After removing Write: {permissions}");

            // 3. TUPLE
            Console.WriteLine("\n=== TUPLE ===");

            int[] numbers = { 12, 5, 28, 3, 19 };

            var result = FindMinMax(numbers);

            Console.WriteLine($"Minimum: {result.min}");
            Console.WriteLine($"Maximum: {result.max}");

            // 4. TUPLE DECONSTRUCTION
            Console.WriteLine("\n=== DECONSTRUCTION ===");

            (int minimum, int maximum) = FindMinMax(numbers);

            Console.WriteLine($"Min: {minimum}");
            Console.WriteLine($"Max: {maximum}");
        }
    }
}
