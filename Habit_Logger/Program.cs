using Npgsql;

namespace Habit_Logger
{
    internal class Program
    {
        static void Main(string[] args)
        {
           HabitLogger habitLogger = new();
            habitLogger.Run();
            
        }
    }
}