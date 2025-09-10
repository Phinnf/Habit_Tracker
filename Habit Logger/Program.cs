
using Microsoft.Data.Sqlite;
using Npgsql;
using System.Data.SqlClient;


namespace Habit_Logger
{
    internal class Program
    {
        static void Main(string[] args)
        {

            string connectionString = @" ""Data Source=(local);Initial Catalog=Northwind;""
            + ""Integrated Security=true""";
            using (SqlConnection connection =
            new(connectionString))
            {

                connection.Open();
                var tableCmd = connection.CreateCommand();
                tableCmd.CommandText = @"CREATE TABLE IF NOT EXISTS drinking_water (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Date TEXT,
                    Quantity INTEGER
                    )";

                tableCmd.ExecuteNonQuery();
                connection.Close();
            }
        }
        public static void UserInput<T>(T input)
        {

        }
    }
}
