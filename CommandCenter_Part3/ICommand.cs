namespace CommandCenter_Part3
{
    public interface ICommand
    {
        void Execute(CommandCenter center);
        string Name { get; }
    }
}
