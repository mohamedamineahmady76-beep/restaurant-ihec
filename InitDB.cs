using System;
using System.IO;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace RunDbScripts
{
    class Program
    {
        static void Main(string[] args)
        {
            string server = @"localhost\SQLEXPRESS";
            string connStringMaster = $"Server={server};Database=master;Trusted_Connection=True;";
            string connStringDb = $"Server={server};Database=DB_RestaurantIHEC;Trusted_Connection=True;";

            string[] files = {
                @"Database\01_CreateDatabase.sql",
                @"Database\02_StoredProcedures.sql",
                @"Database\03_Triggers.sql",
                @"Database\04_InsertData.sql"
            };

            foreach (var file in files)
            {
                Console.WriteLine($"\nExecuting {file}...");
                string script = File.ReadAllText(file);
                var batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

                string connString = file.Contains("01_CreateDatabase") ? connStringMaster : connStringDb;

                using (var conn = new SqlConnection(connString))
                {
                    conn.Open();
                    foreach (var batch in batches)
                    {
                        if (string.IsNullOrWhiteSpace(batch)) continue;

                        try
                        {
                            using (var cmd = new SqlCommand(batch, conn))
                            {
                                cmd.ExecuteNonQuery();
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error executing batch: {ex.Message}");
                            // Commenting out the batch content to not pollute console
                            // Console.WriteLine(batch);
                        }
                    }
                }
                Console.WriteLine($"Finished {file}");
            }
        }
    }
}
