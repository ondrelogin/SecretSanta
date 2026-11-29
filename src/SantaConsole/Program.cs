using System;

namespace SantaConsole;

public static class Program
{
    static void Main(string[] args)
    {
        var factory = new SantaFactory();

        //  ho ho ho, santa assigns the gift exchange
        var santa = factory.CreateController();
        int exitCode = santa.Assign();
        // assumption if exit code is 0, it should already be outputted to the screen.

        // wait for any key to exit
        Console.Write("Press any key to continue...");
        var anyKey = Console.ReadKey();
        Console.WriteLine();

        // exit
        Environment.Exit(exitCode);
    }
}