using Microsoft.Data.Sqlite;

namespace ClinicAccountingApp.Database
{
    public static class DatabaseHelper
    {
        private static string connectionString = "Data Source=clinic.db";

        public static void InitializeDatabase()
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();

                // جدول العملاء
                var createCustomers = connection.CreateCommand();
                createCustomers.CommandText =
                @"
                    CREATE TABLE IF NOT EXISTS Customers (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Name TEXT NOT NULL,
                        Phone TEXT NOT NULL,
                        Balance REAL DEFAULT 0
                    );
                ";
                createCustomers.ExecuteNonQuery();

                // جدول الحركات (الإيرادات/المصروفات)
                var createTransactions = connection.CreateCommand();
                createTransactions.CommandText =
                @"
                    CREATE TABLE IF NOT EXISTS Transactions (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Date TEXT NOT NULL,
                        Type TEXT NOT NULL, -- Income or Expense
                        Amount REAL NOT NULL,
                        Description TEXT,
                        CustomerId INTEGER,
                        FOREIGN KEY(CustomerId) REFERENCES Customers(Id)
                    );
                ";
                createTransactions.ExecuteNonQuery();
                // فهارس لتسريع التقارير
                var idx1 = connection.CreateCommand();
                idx1.CommandText = "CREATE INDEX IF NOT EXISTS idx_transactions_date ON Transactions(Date)";
                idx1.ExecuteNonQuery();

                var idx2 = connection.CreateCommand();
                idx2.CommandText = "CREATE INDEX IF NOT EXISTS idx_transactions_customer ON Transactions(CustomerId)";
                idx2.ExecuteNonQuery();

            }
        }

        public static SqliteConnection GetConnection()
        {
            return new SqliteConnection(connectionString);
        }
    }
}
