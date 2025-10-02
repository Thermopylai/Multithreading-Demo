namespace Multithreading_Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create and start a new task
            // This task runs in a separate thread
            // The main thread continues executing independently
            // The program waits for user input before exiting
            // This allows the task to complete before the program terminates
            // The Add method is a simple function that adds two integers
            // The result of the addition is printed to the console
            // This demonstrates basic multithreading in C#
            // The Task class is part of the System.Threading.Tasks namespace
            // Tasks are a higher-level abstraction over threads
            // They are easier to work with and manage
            // This example is a simple demonstration of using tasks for concurrency    
            // In a real-world application, tasks can be used for I/O operations, computations, etc.
            // Proper error handling and task management should be implemented in production code
            // This example is for educational purposes only

            Task task = new Task(() =>
            {
                Console.WriteLine("Running task in a separate thread...");
                int result = Add(5, 10);
                Console.WriteLine($"Result of addition: {result}");
            });
            // Start the task
            // The main thread continues executing
            task.Start();
            Console.WriteLine("Main thread is done.");
            Console.WriteLine("Press any key to exit..");
            Console.ReadKey();
        }
        // Simple method to add two integers
        static int Add(int a, int b) => a + b;
    }
}
