using System;
using System.Data;
using System.Data.OleDb;
using System.IO;

namespace IBTMS.Data
{
    public static class Session
    {
        public static string Username { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty; // "Admin", "Operator", "Viewer"
    }

    internal static class DatabaseService
    {
        public static string DatabasePath { get; private set; } = GetDatabasePath();

        private static string ConnectionString =>
            $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={DatabasePath};Persist Security Info=False;";

        public static bool DatabaseExists => File.Exists(DatabasePath);

        private static string GetDatabasePath()
        {
            string localPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "IBTMS-DB.accdb");
            if (File.Exists(localPath))
            {
                return localPath;
            }

            string projectFolderDB = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "IBTMS-DB.accdb");
            if (File.Exists(projectFolderDB))
            {
                return Path.GetFullPath(projectFolderDB);
            }

            string userProfile = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            string primaryPath = Path.Combine(userProfile, "Downloads", "IBTMS-DB.accdb");
            if (File.Exists(primaryPath))
            {
                return primaryPath;
            }

            return localPath;
        }

        public static void InitializeDatabase()
        {
            if (!DatabaseExists) return;

            try
            {
                using OleDbConnection connection = CreateConnection();
                connection.Open();

                DataTable schema = connection.GetSchema("Tables");
                DataRow[] rows = schema.Select("TABLE_NAME = 'UserTable'");
                if (rows.Length == 0)
                {
                    // Create UserTable with bracketed reserved names and FaceImagePath
                    using OleDbCommand createCommand = new(
                        "CREATE TABLE UserTable (Username VARCHAR(50) PRIMARY KEY, [Password] VARCHAR(50), [UserRole] VARCHAR(50), [FaceImagePath] VARCHAR(255))",
                        connection);
                    createCommand.ExecuteNonQuery();

                    // Seed default admin
                    using OleDbCommand seedCommand = new(
                        "INSERT INTO UserTable (Username, [Password], [UserRole]) VALUES ('admin', 'admin123', 'Admin')",
                        connection);
                    seedCommand.ExecuteNonQuery();
                }
                else
                {
                    // Verify if FaceImagePath column exists, if not add it
                    DataTable columns = connection.GetSchema("Columns", new string?[] { null, null, "UserTable", "FaceImagePath" });
                    if (columns.Rows.Count == 0)
                    {
                        using OleDbCommand alterCommand = new(
                            "ALTER TABLE UserTable ADD COLUMN [FaceImagePath] VARCHAR(255)",
                            connection);
                        alterCommand.ExecuteNonQuery();
                    }
                }

                // Verify and add Barcode column to all tables
                string[] assetTables = { "EmployeeTable", "GunTable", "InstrumentTable", "LocationTable", "TaskDetails" };
                foreach (string table in assetTables)
                {
                    DataTable columns = connection.GetSchema("Columns", new string?[] { null, null, table, "Barcode" });
                    if (columns.Rows.Count == 0)
                    {
                        using OleDbCommand alterCommand = new(
                            $"ALTER TABLE [{table}] ADD COLUMN [Barcode] VARCHAR(100)",
                            connection);
                        alterCommand.ExecuteNonQuery();
                    }
                }

                // Verify and create BarcodeStorageTable
                DataRow[] storageRows = schema.Select("TABLE_NAME = 'BarcodeStorageTable'");
                if (storageRows.Length == 0)
                {
                    using OleDbCommand createCommand = new(
                        "CREATE TABLE BarcodeStorageTable (Barcode VARCHAR(100) PRIMARY KEY, TableName VARCHAR(100), SerializedData MEMO)",
                        connection);
                    createCommand.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error initializing UserTable: " + ex.ToString());
            }
        }

        public static OleDbConnection CreateConnection()
        {
            return new OleDbConnection(ConnectionString);
        }

        public static void TestConnection()
        {
            using OleDbConnection connection = CreateConnection();
            connection.Open();
        }

        public static DataTable GetUserTables()
        {
            using OleDbConnection connection = CreateConnection();
            connection.Open();

            DataTable schema = connection.GetSchema("Tables");
            DataRow[] rows = schema.Select("TABLE_TYPE = 'TABLE'");
            DataTable tables = schema.Clone();

            foreach (DataRow row in rows)
            {
                tables.ImportRow(row);
            }

            return tables;
        }

        public static DataTable ExecuteQuery(string sql, params OleDbParameter[] parameters)
        {
            using OleDbConnection connection = CreateConnection();
            using OleDbCommand command = new(sql, connection);
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            using OleDbDataAdapter adapter = new(command);
            DataTable dt = new();
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string sql, params OleDbParameter[] parameters)
        {
            using OleDbConnection connection = CreateConnection();
            using OleDbCommand command = new(sql, connection);
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            connection.Open();
            return command.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params OleDbParameter[] parameters)
        {
            using OleDbConnection connection = CreateConnection();
            using OleDbCommand command = new(sql, connection);
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }
            connection.Open();
            return command.ExecuteScalar();
        }
    }
}
