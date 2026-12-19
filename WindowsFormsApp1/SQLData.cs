using Microsoft.Data.Sqlite;
using System.Collections.Generic;


namespace knockSharp
{
    public class SQLData
    {
        // ссылка на файл базы
        string connStr = "Data Source=app.db";

        public void CreateTable(string tableName, SqliteConnection connection)
        {
           
            //Подключаемся к базе
            //При отсуствии файла базы - файл создатся, а если база уже с таблице, то не будет ее создавать
            var createTableCmd = connection.CreateCommand();
            createTableCmd.CommandText = @"
                CREATE TABLE IF NOT EXISTS $name_table(
                Id INTEGER PRIMARY KEY,
                Ip TEXT NOT NULL,
                Port TEXT NOT NULL,
                UDP TEXT,
                Descript TEXT);
                ";
            createTableCmd.Parameters.AddWithValue("$name_table", tableName);
            createTableCmd.ExecuteNonQuery();
            
        }

        public List<(int, string, string, string, string)> ReadAddressBD(string tableName, SqliteConnection connection)
        {
 
            //Читаем содержимое базы
            var selectCmd = connection.CreateCommand();
            selectCmd.CommandText = "SELECT * FROM $name_table";
            selectCmd.Parameters.AddWithValue("$name_table",tableName);

            var list = new List<(int, string, string, string, string)>();
            using (var reader = selectCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    list.Add((reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.IsDBNull(4) ? " " : reader.GetString(4)));
                }
            }
            return list;
            
        }

        public bool Delete(List<string[]> listAddr, string tableName, SqliteConnection connection) // Перезапись базы новыми данными
        {
            var delCmd = connection.CreateCommand();
            delCmd.CommandText = "DELETE FROM $name_table";
            delCmd.Parameters.AddWithValue("$name_table", tableName);
            delCmd.ExecuteNonQuery();
            return true;
        }

        public bool Write(List<string[]> listAddr, string tableName, SqliteConnection connection) // Перезапись базы новыми данными
        {
            var insertCmd = connection.CreateCommand();
            for (var i = 0; i < listAddr.Count; i++)
            {
                insertCmd.CommandText = @"INSERT INTO $name_table (Ip, Port, Udp, Descript)
                                            VALUES ($ip,$port,$udp,$descript);";
                insertCmd.Parameters.AddWithValue("$name_table", tableName);
                insertCmd.Parameters.AddWithValue("$ip", listAddr[i][0]);
                insertCmd.Parameters.AddWithValue("$port", listAddr[i][1]);
                insertCmd.Parameters.AddWithValue("$udp", listAddr[i][2]);
                insertCmd.Parameters.AddWithValue("$descript", listAddr[i][3]);
                insertCmd.ExecuteNonQuery();
                insertCmd.Parameters.Clear();
            }
            return true;
        }


        public bool Available(string tableName, SqliteConnection connection) //Проверка наличии таблицы SQLite
        { 
            var command = connection.CreateCommand();
            command.CommandText = @"
                    SELECT count(*) 
                    FROM sqlite_master 
                    WHERE type = 'table' AND name = $name;";
            command.Parameters.AddWithValue("$name", tableName);

            // ExecuteScalar возвращает первый столбец первой строки (количество найденных таблиц)
            long count = (long)command.ExecuteScalar();
            return count > 0;
        }
    }
}
