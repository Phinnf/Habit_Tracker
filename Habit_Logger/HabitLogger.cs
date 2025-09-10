using Npgsql;

namespace Habit_Logger
{
    internal class HabitLogger
    {
        private readonly string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=HabitTracker;";
        private NpgsqlConnection connection;
        public void Run()
        {
            try
            {
                using (connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    Console.WriteLine("Connected to PostgreSQL!");
                    EnsureTableExists();

                    GetUserInput();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        private void EnsureTableExists()
        {
            string createTableSql = @"CREATE TABLE IF NOT EXISTS drinking_water (
                id serial PRIMARY KEY,
                date VARCHAR(255),
                quantity INTEGER
            )";

            using (var createTableCommand = new NpgsqlCommand(createTableSql, connection))
            {
                createTableCommand.ExecuteNonQuery();
            }
            Console.WriteLine("Table ensured.");
        }

        private void GetUserInput()
        {
            bool closeApp = false;
            while (!closeApp)
            {
                Console.Clear();
                Console.WriteLine("\nMAIN MENU");
                Console.WriteLine("What would you like to do?");
                Console.WriteLine("Type 0 to Close Application.");
                Console.WriteLine("Type 1 to View All Records.");
                Console.WriteLine("Type 2 to Insert Record.");
                Console.WriteLine("Type 3 to Delete Record.");
                Console.WriteLine("Type 4 to Update Record.");
                Console.WriteLine("--------------------------------------");

                bool validInput = int.TryParse(Console.ReadLine(), out int userCommandMenu);
                if (validInput)
                {
                    switch (userCommandMenu)
                    {
                        case 0:
                            Console.WriteLine("\nGoodbye!\n");
                            closeApp = true;
                            break;
                        case 2:
                            InsertRecord();
                            break;
                        default:
                            Console.WriteLine("\nInvalid command. Please type a number from 0-4.");
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid number.");
                    Console.WriteLine("Press Enter to continue");
                    Console.ReadLine();
                }
            }
        }

        private void InsertRecord()
        {
            string date = GetDateInput();
            if (date == null) return;

            int quantity = GetNumberInput("\nPlease insert number of glasses or other measure of your choice (no decimal allowed)");
            if (quantity < 1) return;

            string insertSql = "INSERT INTO drinking_water (date, quantity) VALUES (@date, @quantity)";
            using var insertCommand = new NpgsqlCommand(insertSql, connection);
            insertCommand.Parameters.AddWithValue("@date", date);
            insertCommand.Parameters.AddWithValue("@quantity", quantity);
            int rowsAffected = insertCommand.ExecuteNonQuery();
            Console.WriteLine($"Inserted {rowsAffected} row(s)!");
            Console.ReadLine();
        }

        private string GetDateInput()
        {
            Console.WriteLine("\nPlease insert the date: (Format: dd-mm-yy). Type 0 to return to main menu");
            string dateInput = Console.ReadLine();
            if (dateInput == "0") GetUserInput();
            if (string.IsNullOrEmpty(dateInput))
            {
                Console.WriteLine("Invalid input");
                return GetDateInput();
            }
             return dateInput; 
        }

        private int GetNumberInput(string message)
        {
            Console.WriteLine(message);
            bool userInputNumber = int.TryParse(Console.ReadLine(), out int finalNumber);
            if (!userInputNumber || finalNumber < 1)
            {
                Console.WriteLine("Invalid input");
                return GetNumberInput(message);
            }
            return finalNumber;
        }
    }
}