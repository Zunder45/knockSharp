using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace knockSharp
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void Form_Load(object sender, EventArgs e)
        {
            listView1.FullRowSelect = true; //выделение всей строки при нажатии на нее
            listView1.MultiSelect = false; //запрет на выделения нескольких строк

            LoadTable();
        }

        private void LoadTable() // Заполнение таблицы данными с базы
        {
            var listAddr = ReadDB(); // Получение результата запроса

            if (listAddr.Count != 0) // Провекра что результат не пустой
            {
                for (var i = 0; i < listAddr.Count; i++)
                {
                    var row = listAddr[i];

                    List<string> data = new List<string>() {row.Item2, row.Item3, row.Item4, row.Item5};

                    AddListAddr(data);
                }
            }
        }


        List<(int, string, string, string, string)> ReadDB()
        {
            string connStr = "Data Source=app.db";
            using (var conn = new SqliteConnection(connStr))
            {
                //Подключаемся к базе
                //При отсуствии файла базы - файл создатся, а если база уже с таблице, то не будет ее создавать
                conn.Open();
                var createCmd = conn.CreateCommand();
                createCmd.CommandText = @"
                    CREATE TABLE IF NOT EXISTS Address(
                    Id INTEGER PRIMARY KEY,
                    Ip TEXT NOT NULL,
                    Port TEXT NOT NULL,
                    UDP TEXT,
                    Descript TEXT);
                    ";
                createCmd.ExecuteNonQuery();

                //Читаем содержимое базы
                var selectCmd = conn.CreateCommand();
                selectCmd.CommandText = "SELECT * FROM Address";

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
        }


        private bool WriteBD(List<string[]> listAddr) // Перезапись базы новыми данными
        {
            string connStr = "Data Source=app.db";
            using (var conn = new SqliteConnection(connStr))
            {
                //Подключаемся к базе
                conn.Open();

                var delCmd = conn.CreateCommand();
                delCmd.CommandText = "DELETE FROM Address";
                delCmd.ExecuteNonQuery();

                var insertCmd = conn.CreateCommand();
                for (var i = 0; i < listAddr.Count; i++)
                {
                    insertCmd.CommandText = @"INSERT INTO Address (Ip, Port, Udp, Descript)
                                                VALUES ($ip,$port,$udp,$descript);";
                    insertCmd.Parameters.AddWithValue("$ip", listAddr[i][0]);
                    insertCmd.Parameters.AddWithValue("$port", listAddr[i][1]);
                    insertCmd.Parameters.AddWithValue("$udp", listAddr[i][2]);
                    insertCmd.Parameters.AddWithValue("$descript", listAddr[i][3]);
                    insertCmd.ExecuteNonQuery();
                    insertCmd.Parameters.Clear();
                }
            }
            return true;
        }

        private void ClearImputForms() //очитска полей ввода 
        {
            textBox_ip.Text = "";
            textBox_ports.Text = "";
            textBox_deskript.Text = "";
            checkBox1.Checked = false;
        }

        private bool ChekCompletIPForm()
        {
            string pattern = @"^(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";

            if (textBox_ip.Text == "")// если поле IP пустое 
            {
                MessageBox.Show("Поле 'IP адрес' пустое", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            else
            {
                if (!Regex.IsMatch(textBox_ip.Text, pattern)) // проверка ip на корректный ввод
                {
                    MessageBox.Show("IP введен не верно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                    return false;
                }
                else return true;
            }
        }

        private bool ChekCompletImputForm() // проверка корректных данных в полях ввода
        {
            if (!ChekCompletIPForm())
                return false;
            
            if (textBox_ports.Text == "" || textBox_ports.Text.Contains(" "))
            { // если поле Порт пустое
                MessageBox.Show("Ошибка в поле 'Порт'", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                return false;
            }
            else
            {
                string[] ports = textBox_ports.Text.Split(',', '.'); // разбивка строки в список
                foreach (string port in ports)
                {
                    if (!int.TryParse(port, out int number) || number > 65535) // Проверка на то что введенны числа и число не более 65535
                    {
                        MessageBox.Show("Ошибка в поле 'Порт'", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        return false;
                    }
                }
            }
            return true;
        }
        private void AddListAddr(List<string> data) // Добавление запсей в таблицу
        {
            listView1.BeginUpdate(); // Блокирует перерисовку

            ListViewItem item = new ListViewItem(data[0]);  // ip
            item.SubItems.Add(data[1]);                     // port
            item.SubItems.Add(data[2]);                     //udp
            item.SubItems.Add(data[3]);                     //des
            listView1.Items.Add(item);

            listView1.EndUpdate(); // Восстанавливает перерисовку
        }

        private bool KnockUDP (string ip, string[] ports) // Отправка покетов по UDP
        {
            foreach (var item in ports)
            {
                using (var client = new UdpClient())
                {
                    byte[] data = new byte[] { 1 }; // Любой 1 байт полезной нагрузки
                    client.Send(data, data.Length, ip, int.Parse(item));
                }
            }
            return true;
        }
        private bool KnockTCP(string ip, string[] ports) // Отправка покетов по TCP
        {
            foreach (var item in ports)
            {
                using (var client = new TcpClient())
                {
                    client.ConnectAsync(ip, Int32.Parse(item)).Wait(100); // Отпрвка SYN
                }
            }
            return true;
        }


        private bool Knocking(string ip, string[] ports, bool udp)// простукивание протов
        {
            if (udp) // Если поле UDP True
            {
                KnockUDP(ip,ports);
            }
            else 
            {
                KnockTCP(ip,ports);
            }
            return true;
        }

        private void SaveList() //Сохранение строк таблицы в базу
        {
            dynamic cell = null;
            dynamic row = null;
            List<String[]> dataList = new List<String[]>();
            for (var i = 0; i < listView1.Items.Count; i++)
            {
                String[] cellMass = new String[4];
                for (var j = 0; j < listView1.Items[i].SubItems.Count; j++)
                {
                    cell = listView1.Items[i].SubItems[j].Text;
                    row = listView1.Items[i].Text;
                    cellMass[j] = cell;
                }
                dataList.Add(cellMass);
            }

            if (WriteBD(dataList))
            {
                MessageBox.Show("Готово", "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
            }
        }

        private void DeleteSelectItem() //удаление выбьранных строк в таблице
        {
            for (int i = listView1.SelectedItems.Count - 1; i >= 0; i--)
            {
                listView1.Items.Remove(listView1.SelectedItems[i]);
            }
        }
        private void button_add_Click(object sender, EventArgs e) // добавление занчений с полей в таблицу
        {
            if (ChekCompletImputForm())// проверка валедации полей
            {
                List<string> data = new List<string>() { textBox_ip.Text, textBox_ports.Text, checkBox1.Checked.ToString(), textBox_deskript.Text};

                AddListAddr(data);

                ClearImputForms();
            }
        }

        private void button_send_knock_Click(object sender, EventArgs e)// кнопка запускающая простукивание портов
        {
            if (ChekCompletImputForm()) // Проверка на заполнение портов
            {
                if (Knocking(textBox_ip.Text.Replace(" ", ""), textBox_ports.Text.Split(',', '.'), checkBox1.Checked)) // Проверка на положительную работу knocking
                {
                    MessageBox.Show("Готово", "Отправка",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information,
                        MessageBoxDefaultButton.Button1,
                        MessageBoxOptions.DefaultDesktopOnly);
                }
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
                command.Parameters.AddWithValue("$name", "Address");

                // ExecuteScalar возвращает первый столбец первой строки (количество найденных таблиц)
                long count = (long)command.ExecuteScalar();
                return count > 0;
            }
        }

        private void Export() // Выгрузка адресов мз базы в файл
        {
            if (!AvailableDB()) // Проверка на наличие файла базы и таблицы
            {
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Title = "Сохранить файл как...";
                saveFileDialog.Filter = "Текстовые файлы (*.json)|*.json|Все файлы (*.*)|*.*";
                saveFileDialog.DefaultExt = "json";
                saveFileDialog.FileName = $"backup_address_{DateTime.Now:yyyy-MM-dd}";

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
                        selectCmd.CommandText = "SELECT * FROM Address";

                        var list = new List<object>();
                        using (var reader = selectCmd.ExecuteReader())
                        {

                            while (reader.Read())
                            {
                                list.Add(new
                                {
                                    //Id = reader.GetInt32(0),
                                    Ip      = reader.GetString(1),
                                    Port    = reader.GetString(2),
                                    Udp     = reader.GetString(3),
                                    Descript = reader.GetString(4)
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

        private void Import()
        {
            if (!AvailableDB()) // Проврека на наличие базы и таблицы SQLite
            {
                return;
            }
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
                    string ip = row?["Ip"]?.ToString() ?? "";
                    string port = row?["Port"]?.ToString() ?? "";
                    string udp = row?["Udp"]?.ToString() ?? "";
                    string descript = row?["Descript"]?.ToString() ?? "";
                    List<string> list = new List<string>() { ip, port,udp, descript };
                    AddListAddr(list);
                }
            }
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e) // Заполнение полей приведелении строк в таблице
        {
            // Проверяем, что хотя бы один элемент действительно выбран
            // Обходит ошибку System.NullReferenceException
            if (listView1.SelectedItems.Count == 0)
                return;

            var list = listView1.FocusedItem.SubItems;
            textBox_ip.Text = list[0].Text;
            textBox_ports.Text = list[1].Text;
            checkBox1.Checked = bool.Parse(list[2].Text);
            textBox_deskript.Text = list[3].Text;
        }
        private void toolStripMenuItem_Seve_Click(object sender, EventArgs e) // Вызов процедуры созранение данных с таблицы в SQLite
        {
            SaveList();
        }

        private void toolStripMenuItem_DelItem_Click(object sender, EventArgs e) // Вызов процедуры удаления строки из таблицы
        {
            if (listView1.Items.Count == 0)
                return;
            DeleteSelectItem();
        }

        private void toolStripMenuItem_ClearList_Click(object sender, EventArgs e) // Очистка таблицы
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

        private void KeyDown_del(object sender, KeyEventArgs e) // Удаление убранной позиции из таблицы кнопкой DEL
        {
            if (e.KeyCode == Keys.Delete && listView1.SelectedItems.Count > 0) // Если кнопка нажата и строка выбрана
            {
                listView1.Items.Remove(listView1.SelectedItems[0]);
            }
        }

        private void ToolStripButton_export_Click(object sender, EventArgs e) // Запуск процедуры экспорта БД в JSON
        {
            Export();
        }

        private void ToolStripButton_inport_Click(object sender, EventArgs e)// Зпуск процедуры ипорты из файла JSON в SQLite
        {
            Import();
        }

        private void ToolStripButton_about_Click(object sender, EventArgs e) // Открытие окна О программе
        {
            FormAbout formOpen = new FormAbout(this);
            formOpen.Show();
        }

        private void listView1_DoubleClick(object sender, EventArgs e)// knocking по двойному клику по строке в таблице
        {
            if (listView1.Items.Count == 0) //Проверка на то что элемент был выбран в listview
                return;

            var list        = listView1.FocusedItem.SubItems;
            string ip       = list[0].Text;
            string[] ports  = list[1].Text.Split(',', '.');
            bool udp        = Boolean.Parse(list[2].Text);

            if (Knocking(ip, ports, udp)) // проверка что knocking прошел успешно
            {
                MessageBox.Show("Готово", "Отправка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1,
                    MessageBoxOptions.DefaultDesktopOnly);
            }
        }
        private void ShowDialigNoSaveExit()
        {
            DialogResult result = MessageBox.Show(
                "Сохранить перед выходом?",
                "Сохранить?",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button1
            );

            if (result == DialogResult.Yes)
            {
                SaveList();
            }
        }
        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!AvailableDB()) // Проверка на наличие файла базы и таблицы
            {
                return;
            }
            var listAddr = ReadDB(); // Получение результата запроса

            
            if (listView1.Items.Count == listAddr.Count) // Сравнение количества строк чтобы избежать ошибки если одна из талиц больше или меньше
            {
                for (var i = 0; i < listAddr.Count; i++)
                {
                    var rowList = listAddr[i];
                    if (rowList.Item2 != listView1.Items[i].SubItems[0].Text) { ShowDialigNoSaveExit(); } // IP
                    if (rowList.Item3 != listView1.Items[i].SubItems[1].Text) { ShowDialigNoSaveExit(); } // Порты
                    if (rowList.Item4 != listView1.Items[i].SubItems[2].Text) { ShowDialigNoSaveExit(); } // UDP
                    if (rowList.Item5 != listView1.Items[i].SubItems[3].Text) { ShowDialigNoSaveExit(); } // Описание
                }
                return;
            }
            else ShowDialigNoSaveExit();
        }

        private static async Task<IPStatus> PingHostAsyc(string host, int timeout = 2000)
        {
            using (var ping = new Ping())
            {
                try 
                {
                    PingReply reply = await ping.SendPingAsync(host, timeout);
                    return reply.Status;
                }
                catch
                {
                    return IPStatus.Unknown;
                }
            }
        }

        private async void toolStripMenuItem_ping_Click(object sender, EventArgs e)
        {
            if(!ChekCompletIPForm())
                return;

            var reply = await PingHostAsyc(textBox_ip.Text);
            if (reply == IPStatus.Success)
                MessageBox.Show("Готово", "Ping", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(reply.ToString(), "Ping", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private static async Task<SocketError> CheckPortAsync(string host, int port, int timeout = 2000)
        {
            using (var client = new TcpClient())
            {
                var connTask    = client.ConnectAsync(host, port);
                var delayTask   = Task.Delay(timeout);
                var completedTask = await Task.WhenAny(connTask, delayTask);
                if (completedTask == delayTask)
                {
                    return SocketError.TimedOut;
                }
                try
                {
                    await connTask;
                    return client.Connected ? SocketError.Success : SocketError.NotConnected;
                }
                catch (OperationCanceledException)
                {
                    return SocketError.TimedOut;
                }                    
            }
        }

        private void toolStripMenuItem_check_port_Click(object sender, EventArgs e)
        {
            var chkport = CheckPortAsync("ya.ru",80);
            MessageBox.Show(chkport.ToString(),"ChkPort",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }
    }
}