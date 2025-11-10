using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Singleton Logger Demo\n");

        // Get the logger instance
        Logger logger1 = Logger.GetInstance();
        Logger logger2 = Logger.GetInstance();

        // Log sample events
        logger1.Log("User opened the application.");
        logger1.Log("User clicked the start button.");
        logger2.Log("Settings updated.");

        // Check if both loggers are the same instance
        Console.WriteLine($"\nAre logger1 and logger2 the same instance? " +
                          $"{(logger1 == logger2 ? "YES" : "NO")}");

        // Print the complete log history
        logger1.PrintLog();
    }
}
