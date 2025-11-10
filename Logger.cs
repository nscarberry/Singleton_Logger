using System;
using System.Collections.Generic;

public class Logger
{
    // The one and only instance
    private static Logger instance;

    // Lock object for thread safety
    private static readonly object lockObj = new object();

    // Stores all log messages
    private List<string> messages = new List<string>();

    // Private constructor prevents multiple instances
    private Logger() { }

    // Global access point for the single instance
    public static Logger GetInstance()
    {
        if (instance == null)
        {
            lock (lockObj)
            {
                if (instance == null)
                {
                    instance = new Logger();
                }
            }
        }

        return instance;
    }

    // Add log message
    public void Log(string message)
    {
        string entry = $"{DateTime.Now}: {message}";
        messages.Add(entry);
        Console.WriteLine(entry);
    }

    // Print all logged messages
    public void PrintLog()
    {
        Console.WriteLine("\n--- FULL LOG ---");
        foreach (var msg in messages)
        {
            Console.WriteLine(msg);
        }
    }
}
