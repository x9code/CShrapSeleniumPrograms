using MySql.Data.MySqlClient;
using System;

class TestDb
{
    static void Main()
    {
        string connStr = "server=localhost;user=root;password=deepak;database=seleniumdb;";

        using (MySqlConnection conn = new MySqlConnection(connStr))
        {
            conn.Open();

            string query = "SELECT tutorial_title, tutorial_author FROM selenium";

            MySqlCommand cmd = new MySqlCommand(query, conn);

            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string title = reader["tutorial_title"].ToString();
                    string author = reader["tutorial_author"].ToString();

                    Console.WriteLine(title + " - " + author);
                }
            }
        }
    }
}