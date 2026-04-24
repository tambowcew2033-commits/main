namespace WinFormsApp1
{
    partial class ShowUserForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            FIO = new DataGridViewTextBoxColumn();
            Addres = new DataGridViewTextBoxColumn();
            Age = new DataGridViewTextBoxColumn();
            AccessLevelId = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Id, FIO, Addres, Age, AccessLevelId });
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(776, 426);
            dataGridView1.TabIndex = 0;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id пользователя";
            Id.Name = "Id";
            // 
            // FIO
            // 
            FIO.DataPropertyName = "FIO";
            FIO.HeaderText = "ФИО пользователя";
            FIO.Name = "FIO";
            // 
            // Addres
            // 
            Addres.DataPropertyName = "Addres";
            Addres.HeaderText = "Адрес пользователя";
            Addres.Name = "Addres";
            // 
            // Age
            // 
            Age.DataPropertyName = "Age";
            Age.HeaderText = "Возраст";
            Age.Name = "Age";
            // 
            // AccessLevelId
            // 
            AccessLevelId.DataPropertyName = "AccessLevelId";
            AccessLevelId.HeaderText = "Id уровня доступа";
            AccessLevelId.Name = "AccessLevelId";
            // 
            // ShowUserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dataGridView1);
            Name = "ShowUserForm";
            Text = "Просмотр юзеров";
            Load += ShowUser_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn FIO;
        private DataGridViewTextBoxColumn Addres;
        private DataGridViewTextBoxColumn Age;
        private DataGridViewTextBoxColumn AccessLevelId;
    }
}