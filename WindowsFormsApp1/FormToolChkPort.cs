using System;
using System.Net.Sockets;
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
            { 
                MessageBox.Show("Не выбран порт", "Порт", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            bool chkport = CheckPort(textBox_addr.Text, Int32.Parse(listView1.SelectedItems[0].Text));
            MessageBox.Show(chkport.ToString(), "ChkPort", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (listView1.SelectedItems.Count != 0)
                return true;
            else return false;
        }

        private bool ChekCompletImputForm()
        {
            if (!ChekCompletIPForm())
                return false;
            if (!ChekCompletPortForm()) 
                return false;
            return true;
        }
    }
}
