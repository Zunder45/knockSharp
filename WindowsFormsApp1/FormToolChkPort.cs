using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace knockSharp
{
    public partial class FormToolChkPort : Form
    {
        public FormToolChkPort(string addr)
        {
            InitializeComponent();

            listView1.FullRowSelect = true; //выделение всей строки при нажатии на нее
            listView1.MultiSelect = false; //запрет на выделения нескольких строк

            textBox_addr.Text = addr;
        }

        private static bool CheckPort(string host, int port, int timeout = 2000)
        {
            using (var client = new TcpClient())
            {
                try
                {
                    client.ConnectAsync(host, port).Wait(timeout);
                    return client.Connected;
                }
                catch (Exception ex) 
                {
                    return false;
                }
            }
        }

        private void button_chk_Click(object sender, EventArgs e)
        {
            if (!ChekCompletImputForm())
                return;

            string address  = textBox_addr.Text;
            int port        = int.Parse(textBox_port.Text);
            bool chkport    = CheckPort(address, port);

            MessageBox.Show(chkport ? $"({port}) Открыт" : $"({port}) Закрыт", "ChkPort", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private bool ChekCompletIPForm()
        {
            string pattern = @"^(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";

            if (textBox_addr.Text == "")// если поле IP пустое 
            {
                MessageBox.Show("Поле 'Адрес' пустое", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            else
            {
                if (!Regex.IsMatch(textBox_addr.Text, pattern)) // проверка ip на корректный ввод
                {
                    MessageBox.Show("Адрес введен не верно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    return false;
                }
                else return true;
            }
        }
        private bool ChekCompletPortForm()
        {
            if (textBox_port.Text == "" || textBox_port.Text.Contains(" "))
            { // если поле Порт пустое
                MessageBox.Show("Ошибка в поле 'Порт'", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            else
            {

                if (!int.TryParse(textBox_port.Text, out int number) || number > 65535) // Проверка на то что введенны числа и число не более 65535
                {
                    MessageBox.Show("Ошибка в поле 'Порт'", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    return false;
                }
                return true;
            }
        }

        private bool ChekCompletImputForm()
        {
            if (!ChekCompletIPForm())
                return false;
            if (!ChekCompletPortForm()) 
                return false;
            return true;
        }

        private void WritePortsBD()
        {
            string connStr = "Data Source=app.db";
            using (var conn = new SqliteConnection(connStr))
            {
                //Проверяем постая ли таблица
                conn.Open();

                // Таблица для проверок портов
                conn.Open();
                var createChkPortTableCmd = conn.CreateCommand();
                createChkPortTableCmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS PortsList(
                    Id INTEGER PRIMARY KEY,
                    Port TEXT NOT NULL,
                    Descript TEXT);
                    ";
                createChkPortTableCmd.ExecuteNonQuery();

                var checkCmd = conn.CreateCommand();
                checkCmd.CommandText = "SELECT EXISTS(SELECT 1 FROM PortsList);";

                long hasRows = (long)checkCmd.ExecuteScalar();

                if (hasRows == 0)
                {
                    // Список стандартных значений
                    List<List<string>> listDefPorts = new List<List<string>>()
                    {
                        new List<string> { "21","FTP" },
                        new List<string> { "22","SSH" },
                        new List<string> { "80","HTTP" },
                        new List<string> { "443","HTTPS" },
                        new List<string> { "445 ", "SMB" },
                        new List<string> { "3128" ,"PROXY" },
                        new List<string> { "3389" ,"RDP" },
                        new List<string> { "8090" ,"PROXY" },
                        new List<string> { "8291" ,"WINBOX" }
                    };

                    var insertCmd = conn.CreateCommand();
                    for (var i = 0; i < listDefPorts.Count; i++)
                    {
                        insertCmd.CommandText = @"INSERT INTO PortsList (Port, Descript)
                                                VALUES ($port,$descript);";
                        insertCmd.Parameters.AddWithValue("$port", listDefPorts[i][0]);
                        insertCmd.Parameters.AddWithValue("$descript", listDefPorts[i][1]);
                        insertCmd.ExecuteNonQuery();
                        insertCmd.Parameters.Clear();
                    }
                }
            }
        }

        List<(int, string, string)> ReadPortsBD()
        {
            string connStr = "Data Source=app.db";
            using (var conn = new SqliteConnection(connStr))
            {
                // Таблица для проверок портов
                conn.Open();
                var createChkPortTableCmd = conn.CreateCommand();
                createChkPortTableCmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS PortsList(
                    Id INTEGER PRIMARY KEY,
                    Port TEXT NOT NULL,
                    Descript TEXT);
                    ";
                createChkPortTableCmd.ExecuteNonQuery();

                //Читаем содержимое базы
                var selectCmd = conn.CreateCommand();
                selectCmd.CommandText = "SELECT * FROM PortsList";

                var list = new List<(int, string, string)>();
                using (var reader = selectCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add((reader.GetInt32(0), reader.GetString(1), reader.IsDBNull(2) ? " " : reader.GetString(2)));
                    }
                }
                return list;
            }
        }

        private void AddListAddr(List<string> data) // Добавление запсей в таблицу
        {
            listView1.BeginUpdate(); // Блокирует перерисовку

            ListViewItem item = new ListViewItem(data[0]);  // port
            item.SubItems.Add(data[1]);                     // des
            listView1.Items.Add(item);

            listView1.EndUpdate(); // Восстанавливает перерисовку
        }

        private void LoadTable() // Заполнение таблицы данными с базы
        {
            var listAddr = ReadPortsBD(); // Получение результата запроса

            if (listAddr.Count != 0) // Провекра что результат не пустой
            {
                for (var i = 0; i < listAddr.Count; i++)
                {
                    var row = listAddr[i];

                    List<string> data = new List<string>() { row.Item2, row.Item3};

                    AddListAddr(data);
                }
            }
        }

        private void FormToolChkPort_Load(object sender, EventArgs e)
        {
            WritePortsBD();
            LoadTable();
        }

        private bool WriteAddressBD(List<string[]> listAddr) // Перезапись базы новыми данными
        {
            string connStr = "Data Source=app.db";
            using (var conn = new SqliteConnection(connStr))
            {
                //Подключаемся к базе
                conn.Open();

                var delCmd = conn.CreateCommand();
                delCmd.CommandText = "DELETE FROM PortsList";
                delCmd.ExecuteNonQuery();

                var insertCmd = conn.CreateCommand();
                for (var i = 0; i < listAddr.Count; i++)
                {
                    insertCmd.CommandText = @"INSERT INTO PortsList (Port, Descript)
                                                VALUES ($port,$descript);";
                    insertCmd.Parameters.AddWithValue("$port", listAddr[i][0]);
                    insertCmd.Parameters.AddWithValue("$descript", listAddr[i][1]);
                    insertCmd.ExecuteNonQuery();
                    insertCmd.Parameters.Clear();
                }
            }
            return true;
        }

        private bool CheckImputPort()
        {
            if (textBox_port.Text.Count() > 0)
            {
                if (Int32.TryParse(textBox_port.Text, out int port) && port <= 65535)
                    return true;
            }
            return false;
        }

        private void ClearImputForms() //очитска полей ввода 
        {
            textBox_port.Text = "";
            textBox_des.Text = "";
        }


        private void button_add_port_Click(object sender, EventArgs e)
        {
            if (!CheckImputPort())
            {
                MessageBox.Show("Порт введен не верно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return;
            }
            List<string> data = new List<string>() {textBox_port.Text, textBox_des.Text};
            AddListAddr(data);
            ClearImputForms();
        }

        private void SaveList() //Сохранение строк таблицы в базу
        {
            dynamic cell;
            List<String[]> dataList = new List<String[]>();
            for (var i = 0; i < listView1.Items.Count; i++)
            {
                String[] cellMass = new String[4];
                for (var j = 0; j < listView1.Items[i].SubItems.Count; j++)
                {
                    cell = listView1.Items[i].SubItems[j].Text;
                    cellMass[j] = cell;
                }
                dataList.Add(cellMass);
            }

            if (WriteAddressBD(dataList))
            {
                MessageBox.Show("Готово", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
            }
        }


        private void ToolStripButton_save_Click(object sender, EventArgs e)
        {
            SaveList();
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.Items.Count == 0) //Проверка на то что элемент был выбран в listview
                return;
            if (!ChekCompletImputForm())
                return;

            var list = listView1.FocusedItem.SubItems;
            string port = list[0].Text;

            bool chkport = CheckPort(textBox_addr.Text, Int32.Parse(port));
            MessageBox.Show(chkport ? "Открыт" : "Закрыт", "ChkPort", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void batt_delitem_Click(object sender, EventArgs e)
        {
            if (listView1.Items.Count == 0)
                return;
            listView1.Items.Remove(listView1.SelectedItems[0]);
        }

        private void listView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && listView1.SelectedItems.Count > 0) // Если кнопка нажата и строка выбрана
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }
        }

        private void ToolStripButton_Click_clear(object sender, EventArgs e)
        {
            if (listView1.Items.Count == 0)
                return;

            // Вывод диалога с соглащение на удаление все строк
            DialogResult result = MessageBox.Show(
                "Вы действительно хотите очистить весь список?",
                "Подтверждение очистки",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2 // По умолчанию выделена кнопка «Нет» для защиты от случайного нажатия Enter
            );

            if (result == DialogResult.Yes)
            {
                listView1.Items.Clear();
            }
        }

        private bool AvailableDB() //Проверка наличии таблицы SQLite
        {
            using (var connection = new SqliteConnection("Data Source=app.db"))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = @"
                        SELECT count(*) 
                        FROM sqlite_master 
                        WHERE type = 'table' AND name = $name;";
                command.Parameters.AddWithValue("$name", "PortsList");

                // ExecuteScalar возвращает первый столбец первой строки (количество найденных таблиц)
                long count = (long)command.ExecuteScalar();
                return count > 0;
            }
        }

        private void Export() // Выгрузка адресов мз базы в файл
        {
            if (!AvailableDB()) // Проверка на наличие файла базы и таблицы
                return;     
            

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Сохранить файл как...";
                saveFileDialog.Filter = "Текстовые файлы (*.json)|*.json|Все файлы (*.*)|*.*";
                saveFileDialog.DefaultExt = "json";
                saveFileDialog.FileName = $"backup_PortsList_{DateTime.Now:yyyy-MM-dd}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;

                    string connStr = "Data Source=app.db";
                    using (var conn = new SqliteConnection(connStr))
                    {
                        //Подключаемся к базе
                        conn.Open();

                        //Читаем содержимое базы
                        var selectCmd = conn.CreateCommand();
                        selectCmd.CommandText = "SELECT * FROM PortsList";

                        var list = new List<object>();
                        using (var reader = selectCmd.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                list.Add(new
                                {
                                    Port = reader.GetString(1),
                                    Descript = reader.GetString(2)
                                });
                            }
                        }
                        var options = new JsonSerializerOptions
                        {
                            WriteIndented = true, // Переносы строк и отступы (чтобы файл легко читался)
                            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // Чтобы русские буквы не превращались в \u0410
                        };
                        string json = JsonSerializer.Serialize(list, options);
                        File.WriteAllText(filePath, json);
                    }
                }
            }
        }
        private void ToolStripButton_export_Click(object sender, EventArgs e)
        {
            Export();
        }

        private void Import()
        {
            if (!AvailableDB()) // Проврека на наличие базы и таблицы SQLite
                return;
            
            string path = "";
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Выберите JSON-файл для импорта";
                dialog.Filter = "JSON файлы (*.json)|*.json|Все файлы (*.*)|*.*";
                dialog.DefaultExt = "json";

                // Если нажать "Открыть"
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    path = dialog.FileName; // Полный путь, например: C:\Users\User\Desktop\data.json
                }
                else return;
            }

            if (listView1.Items.Count > 0)
            {
                //Диалок выбора Оставить строки и добавить новые строки из файла или удлисть старые
                DialogResult result = MessageBox.Show(
                "Перезаписать текущий список адресов?",
                "Импорт списка",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2 // По умолчанию выделена кнопка «Нет» для защиты от случайного нажатия Enter
                );

                if (result == DialogResult.Yes) // Если согласислись с очитской таблицы
                {
                    listView1.Items.Clear();
                }
            }

            string json = File.ReadAllText(path);
            JsonArray rows = JsonNode.Parse(json)?.AsArray();

            if (rows != null)
            {
                foreach (var row in rows)
                {
                    string port = row?["Port"]?.ToString() ?? "";
                    string descript = row?["Descript"]?.ToString() ?? "";
                    List<string> list = new List<string>() {port, descript };
                    AddListAddr(list);
                }
            }
        }

        private void ToolStripButton_Click_import(object sender, EventArgs e)
        {
            Import();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0)
                return;

            var list = listView1.FocusedItem.SubItems;
            textBox_port.Text = list[0].Text;
            textBox_des.Text = list[1].Text;
        }
    }
}
