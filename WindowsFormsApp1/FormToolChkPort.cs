using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Windows.Forms;

namespace knockSharp
{
    public partial class FormToolChkPort : Form
    {
        string tableNameSQL = "PortsList";

        public FormToolChkPort(string addr)
        {
            InitializeComponent();

            listView1.FullRowSelect = true; //выделение всей строки при нажатии на нее
            listView1.MultiSelect = false; //запрет на выделения нескольких строк

            textBox_addr.Text = addr;
        }
       
        private void button_chk_Click(object sender, EventArgs e)
        {
            if (!ChkInputForm.ChkTextboxIP(textBox_addr))
            {
                Message.ShowStatusChk(ChkInputForm.Status, textBox_addr);
                return;
            }
            if (!ChkInputForm.ChkTextboxPort(textBox_port))
            {
                Message.ShowStatusChk(ChkInputForm.Status, textBox_port);
                return;
            }

            string address  = textBox_addr.Text;
            int port        = int.Parse(textBox_port.Text);
            var chkport    = NetTool.CheckPort(address, port);

            Message.ShowStatusKnock(chkport.IsConnect,chkport.Error);
        }

        private void WritePortsBD()
        {
            
            using (var conn = new SqliteConnection(SQLData.ConnectString))
            {
                // Таблица для проверок портов
                conn.Open();
                var createChkPortTableCmd = conn.CreateCommand();
                createChkPortTableCmd.CommandText = $@"
                    CREATE TABLE IF NOT EXISTS {tableNameSQL}(
                    Id INTEGER PRIMARY KEY,
                    Port TEXT NOT NULL,
                    Descript TEXT);
                    ";
                createChkPortTableCmd.ExecuteNonQuery();

                var checkCmd = conn.CreateCommand();
                checkCmd.CommandText = $"SELECT EXISTS(SELECT 1 FROM {tableNameSQL});";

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
                        new List<string> { "445", "SMB" },
                        new List<string> { "3128" ,"PROXY" },
                        new List<string> { "3389" ,"RDP" },
                        new List<string> { "8090" ,"PROXY" },
                        new List<string> { "8291" ,"WINBOX" }
                    };

                    var insertCmd = conn.CreateCommand();
                    for (var i = 0; i < listDefPorts.Count; i++)
                    {
                        insertCmd.CommandText = $@"INSERT INTO {tableNameSQL} (Port, Descript)
                                                VALUES ($port,$descript);";
                        insertCmd.Parameters.AddWithValue("$port", listDefPorts[i][0]);
                        insertCmd.Parameters.AddWithValue("$descript", listDefPorts[i][1]);
                        insertCmd.ExecuteNonQuery();
                        insertCmd.Parameters.Clear();
                    }
                }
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

        private List<string> GetColumnName(ListView listView)
        {
            var result = new List<string>();
            for (var i = 0; i < listView.Columns.Count; i++)
            {
                string columName = listView.Columns[i].Tag.ToString();
                result.Add(columName);
            }
            return result;
        }

        private void LoadTable() // Заполнение таблицы данными с базы
        {
            using (var conn = new SqliteConnection(SQLData.ConnectString))
            {
                conn.Open();

                if (!SQLData.Available(tableNameSQL, conn))
                    SQLData.CreateTable(GetColumnName(listView1),tableNameSQL, conn);

                var listAddr = SQLData.Read(tableNameSQL, conn); // Получение результата запроса
                if (listAddr.Count != 0) // Провекра что результат не пустой
                {
                    foreach (var addr in listAddr)
                    {
                        List<string> data = new List<string>() {addr["Port"].ToString(), addr["Descript"].ToString() };

                        AddListAddr(data);
                    }
                }
            }
        }

        private void FormToolChkPort_Load(object sender, EventArgs e)
        {
            //WritePortsBD();
            LoadTable();
        }
        private void ClearImputForms() //очитска полей ввода 
        {
            textBox_port.Text = "";
            textBox_des.Text = "";
        }

        private void button_add_port_Click(object sender, EventArgs e)
        {
            if (!ChkInputForm.ChkTextboxPort(textBox_port))
            {
                Message.ShowStatusChk(ChkInputForm.Status, textBox_port);
                return;
            }

            List<string> data = new List<string>() {textBox_port.Text, textBox_des.Text};
            AddListAddr(data);
            ClearImputForms();
        }

        private void SaveList() //Сохранение строк таблицы в базу
        {
            using (var conn = new SqliteConnection(SQLData.ConnectString))
            {
                conn.Open();

                SQLData.Delete(tableNameSQL, conn);

                var result = new List<Dictionary<string, string>>();
                for (var i = 0; i < listView1.Items.Count; i++)
                {
                    var row = new Dictionary<string, string>();
                    for (var j = 0; j < listView1.Items[i].SubItems.Count; j++)
                    {
                        string columName = listView1.Columns[j].Tag.ToString();
                        string value = listView1.Items[i].SubItems[j].Text;
                        row[columName] = value;
                    }
                    result.Add(row);
                }

                SQLData.Write(result, tableNameSQL, conn);
                Message.ShowInfo("Готово", "Сохранение");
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

            if (!ChkInputForm.ChkTextboxIP(textBox_addr))
            {
                Message.ShowStatusChk(ChkInputForm.Status, textBox_addr);
                return;
            }
            if (!ChkInputForm.ChkTextboxPort(textBox_port))
            {
                Message.ShowStatusChk(ChkInputForm.Status, textBox_port);
                return;
            }

            var list = listView1.FocusedItem.SubItems;
            Int32 port = Int32.Parse(list[0].Text);

            var chkport = NetTool.CheckPort(textBox_addr.Text, port);
            Message.ShowStatusKnock(chkport.IsConnect, chkport.Error);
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
                listView1.Items.Remove(listView1.SelectedItems[0]);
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
                listView1.Items.Clear();
        }

        private void Export() // Выгрузка адресов мз базы в файл
        {
                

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

                        if (!SQLData.Available(tableNameSQL,conn)) // Проверка на наличие файла базы и таблицы
                            return;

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

        private void toolStripButton_add_def_ports_Click(object sender, EventArgs e)
        {
            List<List<string>> listDefPorts = new List<List<string>>()
                    {
                        new List<string> { "21", "FTP" },
                        new List<string> { "22", "SSH" },
                        new List<string> { "23", "Telnet" },
                        new List<string> { "25", "SMTP" },
                        new List<string> { "80", "HTTP" },
                        new List<string> { "110", "POP3" },
                        new List<string> { "143", "IMAP" },
                        new List<string> { "161", "SNMP" },
                        new List<string> { "162", "SNMP Trap" },
                        new List<string> { "443", "HTTPS" },
                        new List<string> { "445", "SMB" },
                        new List<string> { "993", "IMAPS" },
                        new List<string> { "995", "POP3S" },
                        new List<string> { "1080", "SOCKS" },
                        new List<string> { "1194", "OpenVPN" },
                        new List<string> { "3128", "PROXY" },
                        new List<string> { "3389", "RDP" },
                        new List<string> { "5001", "iperf3" },
                        new List<string> { "8090", "PROXY" },
                        new List<string> { "8291", "WINBOX" }
                    };

            foreach(var item in listDefPorts)
                AddListAddr(item);
        }
    }
}
