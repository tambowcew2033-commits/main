using System;
using System.IO;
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
    public partial class ShowLogs : Form
    {
        public ShowLogs()
        {
            InitializeComponent();
            this.Load += ShowLogs_Load;
        }

        private void ShowLogs_Load(object? sender, EventArgs e)
        {

            string path = @"c:\temp\sqlConnection.txt";
            string content = File.ReadAllText(path); // Считывает весь файл
            textBoxLog.Text = content;

        }

    }
}
