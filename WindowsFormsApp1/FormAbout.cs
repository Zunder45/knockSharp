using System.Reflection;
using System.Windows.Forms;

namespace knockSharp
{
    public partial class FormAbout : Form
    {
        private FormMain _formMain;

        public FormAbout(FormMain form)
        {
            _formMain = form;
            _formMain.Hide();

            InitializeComponent();

            label_ver.Text = $"Версия: {Assembly.GetExecutingAssembly().GetName().Version.ToString()}";
        }

        private void linkLabel_github_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(linkLabel_github.Text);
        }

        private void FormAbout_FormClosing(object sender, FormClosingEventArgs e)
        {
            _formMain.Show();
        }
    }
}
