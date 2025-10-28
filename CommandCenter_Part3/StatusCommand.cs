using System;

namespace CommandCenter_Part3
{
    public class StatusCommand : ICommand
    {
        public string Name => "status";

        public void Execute(CommandCenter center)
        {
            Console.WriteLine("\n=== System Status ===");
            Console.WriteLine($"User Name: {center.UserName}");
            Console.WriteLine($"Operational: {center.IsOperational}");
            Console.WriteLine($"Commands Processed: {center.CommandsProcessed}");
           
        }
    }
}