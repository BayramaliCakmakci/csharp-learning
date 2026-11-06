
using System;
using System.IO;

namespace DisposePattern
{
    // A class that manages a disposable file writer
    sealed class FileLogger : IDisposable
    {
        private readonly StreamWriter _writer;
        private bool _disposed;

        public FileLogger(string filePath)
        {
            _writer = new StreamWriter(filePath);
        }

        public void Log(string message)
        {
            ObjectDisposedException.ThrowIf(_disposed, this);

            _writer.WriteLine(message);
            _writer.Flush();
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _writer.Dispose();
            _disposed = true;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // 1. USING BLOCK
            Console.WriteLine("=== USING BLOCK ===");

            using (FileLogger logger = new FileLogger("app.log"))
            {
                logger.Log("Application started.");
                logger.Log("First operation completed.");
            }

            Console.WriteLine("Logger disposed automatically.");

            // 2. USING DECLARATION
            Console.WriteLine("\n=== USING DECLARATION ===");

            using (StreamWriter writer = new StreamWriter("report.txt"))
            {
                writer.WriteLine("Report created successfully.");
            }

            // 3. OBJECT DISPOSED EXCEPTION
            Console.WriteLine("\n=== DISPOSED OBJECT ===");

            FileLogger testLogger = new FileLogger("test.log");

            testLogger.Log("First message.");
            testLogger.Dispose();

            try
            {
                testLogger.Log("Second message.");
            }
            catch (ObjectDisposedException)
            {
                Console.WriteLine("Cannot use a disposed logger.");
            }

            // 4. MANUAL DISPOSE
            Console.WriteLine("\n=== MANUAL DISPOSE ===");

            FileLogger manualLogger = new FileLogger("manual.log");

            manualLogger.Log("Manual disposal example.");
            manualLogger.Dispose();
            manualLogger.Dispose();

            Console.WriteLine("Dispose called safely.");

            Console.WriteLine("\nProgram completed.");
        }
    }
}
