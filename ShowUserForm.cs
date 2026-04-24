using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class ShowUserForm : Form
    {
        public ShowUserForm()
        {
            InitializeComponent();
        }

        private void ShowUser_Load(object sender, EventArgs e)
        {

            dataGridView1.AutoGenerateColumns = false;
            DBconnect dBconnect = new DBconnect();
            dBconnect.GetPerson(dataGridView1);

        }
    }
}
