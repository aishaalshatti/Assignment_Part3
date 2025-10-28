using System;

namespace CommandCenter_Part3
{
    public class HelpCommand : ICommand
    {
        public string Name => "help";

        public void Execute(CommandCenter center)
        {
            Console.WriteLine("\nAvailable commands:");
            Console.WriteLine(" help      - Show list of available commands");
            Console.WriteLine(" set_name  - Change your user name");
            Console.WriteLine(" status    - Show current system status");
            Console.WriteLine(" exit      - Close the program\n");
        }
    }
}
