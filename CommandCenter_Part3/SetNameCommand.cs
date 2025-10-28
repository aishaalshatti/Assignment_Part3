using System;

namespace CommandCenter_Part3
{
    public class SetNameCommand : ICommand
    {
        public string Name => "set_name";

        public void Execute(CommandCenter center)
        {
            Console.Write("Enter your new name: ");
            string newName = Console.ReadLine();
            center.UserName = newName;
            Console.WriteLine($"Name updated! Welcome, {center.UserName}.\n");
        }
    }
}