using System.IO;
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ShowUserForm showUserForm = new ShowUserForm();
            showUserForm.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SetUserForm setUserForm = new SetUserForm();
            setUserForm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ShowLogs showLogs = new ShowLogs();
            showLogs.Show();
        }
    }
}
