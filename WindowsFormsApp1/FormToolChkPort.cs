using System;
using System.Net.Sockets;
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
            bool chkport = CheckPort(textBox_addr.Text, Int32.Parse(listView1.SelectedItems[0].Text));
            MessageBox.Show(chkport.ToString(), "ChkPort", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
