using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Xml;
using System.Linq;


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
        public static bool Delete(string tableName, SqliteConnection connection) // Перезапись базы новыми данными
        {
            var delCmd = connection.CreateCommand();
            delCmd.CommandText = $"DELETE FROM {tableName}";
            delCmd.ExecuteNonQuery();
            return true;
        }

        // Запись в базу 
        public static bool Write(List<Dictionary<string, string>> list, string tableName, SqliteConnection connection) // Перезапись базы новыми данными
        {
            using (var transaction = connection.BeginTransaction())
            {
                foreach (var row in list)
                {

                    var keys = row.Keys.ToList(); 

                    if (keys.Count == 0)
                        continue;

                    // Формируем строки столбцов и параметров: "[Ip], [Port]" и "$p0, $p1"
                    string columnsSql = string.Join(", ", keys.Select(k => string.Format("[{0}]", k)));
                    string paramsSql = string.Join(", ", keys.Select((k, index) => "$p" + index));

                    using (var insertCmd = connection.CreateCommand())
                    {
                        insertCmd.Transaction = transaction;
                        insertCmd.CommandText = string.Format(
                            "INSERT INTO [{0}] ({1}) VALUES ({2});",
                            tableName, columnsSql, paramsSql);

                        for (int i = 0; i < keys.Count; i++)
                        {
                            object val = row[keys[i]];
                            insertCmd.Parameters.AddWithValue("$p" + i, val ?? DBNull.Value);
                        }

                        insertCmd.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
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
