using System;

namespace CommandCenter_Part3
{
    public class ExitCommand : ICommand
    {
        public string Name => "exit";

        public void Execute(CommandCenter center)
        {
            Console.WriteLine($"Goodbye, {center.UserName}!");
            center.IsOperational = false;
        }
    }
}