using Microsoft.Data.Sqlite;
using System.Collections.Generic;
using System.Xml;


namespace knockSharp
{
    public class SQLData
    {
        // ссылка на файл базы
        public static string ConnectString = "Data Source=app.db";


        //Создание таблицы и базы
        public static void CreateTable(string tableName, SqliteConnection connection)
        {
           
            //Подключаемся к базе
            //При отсуствии файла базы - файл создатся, а если база уже с таблице, то не будет ее создавать
            var createTableCmd = connection.CreateCommand();
            createTableCmd.CommandText = $@"
                CREATE TABLE IF NOT EXISTS {tableName}(
                Id INTEGER PRIMARY KEY,
                Ip TEXT NOT NULL,
                Port TEXT NOT NULL,
                UDP TEXT,
                Descript TEXT);
                ";
            createTableCmd.ExecuteNonQuery();
            
        }

        //Чтение базы
        public static List<Dictionary<string, object>> Read(string tableName, SqliteConnection connection)
        { 
            //Читаем содержимое базы
            var selectCmd = connection.CreateCommand();
            selectCmd.CommandText = $"SELECT * FROM {tableName}";

            var result = new List<Dictionary<string, object>>();
            using (var reader = selectCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    var row = new Dictionary<string, object>();

                    for (int i = 0; i < reader.FieldCount; i++)
                    {
                        string columName    = reader.GetName(i);
                        object value        = reader.IsDBNull(i) ? null : reader.GetValue(i);
                        row[columName]      = value;
                    }
                    result.Add(row);
                }
            }
            return result;
            
        }
        // Удаление содержимого таблицы
        public static bool Delete(List<string[]> listAddr, string tableName, SqliteConnection connection) // Перезапись базы новыми данными
        {
            var delCmd = connection.CreateCommand();
            delCmd.CommandText = $"DELETE FROM {tableName}";
            delCmd.ExecuteNonQuery();
            return true;
        }

        // Запись в базу 
        public static bool Write(List<string[]> listAddr, string tableName, SqliteConnection connection) // Перезапись базы новыми данными
        {
            var insertCmd = connection.CreateCommand();
            for (var i = 0; i < listAddr.Count; i++)
            {
                insertCmd.CommandText = $"INSERT INTO {tableName} (Ip, Port, Udp, Descript) VALUES ($ip,$port,$udp,$descript);";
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

        // Проверка на наличие таблицы
        public static bool Available(string tableName, SqliteConnection connection) //Проверка наличии таблицы SQLite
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
