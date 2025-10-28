using System;
using System.Collections.Generic;

namespace CommandCenter_Part3
{
    public class CommandCenter
    {
        public string UserName { get; set; } = "Guest";
        public bool IsOperational { get; set; } = true;
        public int CommandsProcessed { get; set; } = 0;

        private List<ICommand> commands;

        public CommandCenter()
        {
            commands = new List<ICommand>
            {
                new HelpCommand(),
                new SetNameCommand(),
                new StatusCommand(),
                new ExitCommand()
            };
        }

        public void Run()
        {
            Console.WriteLine("=== Welcome to the Command Center (Part 3) ===");
            Console.WriteLine("Type 'help' to see available commands.\n");

            while (IsOperational)
            {
                Console.Write("Enter command: ");
                string input = Console.ReadLine()?.Trim().ToLower();
                CommandsProcessed++;

                bool found = false;

                foreach (var cmd in commands)
                {
                    if (input == cmd.Name)
                    {
                        cmd.Execute(this);
                        found = true;
                        break;
                    }
                }

                if (!found)
                    Console.WriteLine("Invalid command. Try again.");
            }
        }
    }
}
