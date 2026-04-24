namespace WinFormsApp1
{
    partial class SetUserForm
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
            components = new System.ComponentModel.Container();
            splitContainer1 = new SplitContainer();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            _CancelButton = new Button();
            SaveButton = new Button();
            comboBoxUserAccess = new ComboBox();
            textBoxAge = new TextBox();
            textBoxAddres = new TextBox();
            textBoxFio = new TextBox();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(label4);
            splitContainer1.Panel1.Controls.Add(label3);
            splitContainer1.Panel1.Controls.Add(label2);
            splitContainer1.Panel1.Controls.Add(label1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(_CancelButton);
            splitContainer1.Panel2.Controls.Add(SaveButton);
            splitContainer1.Panel2.Controls.Add(comboBoxUserAccess);
            splitContainer1.Panel2.Controls.Add(textBoxAge);
            splitContainer1.Panel2.Controls.Add(textBoxAddres);
            splitContainer1.Panel2.Controls.Add(textBoxFio);
            splitContainer1.Size = new Size(492, 195);
            splitContainer1.SplitterDistance = 163;
            splitContainer1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 102);
            label4.Name = "label4";
            label4.Size = new Size(99, 15);
            label4.TabIndex = 3;
            label4.Text = "Уровень доступа";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 73);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 2;
            label3.Text = "Возраст";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 44);
            label2.Name = "label2";
            label2.Size = new Size(40, 15);
            label2.TabIndex = 1;
            label2.Text = "Адрес";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 15);
            label1.Name = "label1";
            label1.Size = new Size(112, 15);
            label1.TabIndex = 0;
            label1.Text = "ФИО пользователя";
            // 
            // _CancelButton
            // 
            _CancelButton.Location = new Point(154, 160);
            _CancelButton.Name = "_CancelButton";
            _CancelButton.Size = new Size(142, 23);
            _CancelButton.TabIndex = 6;
            _CancelButton.Text = "Отменить";
            _CancelButton.UseVisualStyleBackColor = true;
            _CancelButton.Click += _CancelButton_Click;
            // 
            // SaveButton
            // 
            SaveButton.Location = new Point(12, 160);
            SaveButton.Name = "SaveButton";
            SaveButton.Size = new Size(142, 23);
            SaveButton.TabIndex = 5;
            SaveButton.Text = "Сохранить";
            SaveButton.UseVisualStyleBackColor = true;
            SaveButton.Click += SaveButton_Click;
            // 
            // comboBoxUserAccess
            // 
            comboBoxUserAccess.FormattingEnabled = true;
            comboBoxUserAccess.Location = new Point(12, 102);
            comboBoxUserAccess.Name = "comboBoxUserAccess";
            comboBoxUserAccess.Size = new Size(284, 23);
            comboBoxUserAccess.TabIndex = 4;
            // 
            // textBoxAge
            // 
            textBoxAge.Location = new Point(12, 70);
            textBoxAge.Name = "textBoxAge";
            textBoxAge.PlaceholderText = "Укажите возраст пользователя";
            textBoxAge.Size = new Size(284, 23);
            textBoxAge.TabIndex = 2;
            // 
            // textBoxAddres
            // 
            textBoxAddres.Location = new Point(12, 41);
            textBoxAddres.Name = "textBoxAddres";
            textBoxAddres.PlaceholderText = "Укажите Адрес пользователя";
            textBoxAddres.Size = new Size(284, 23);
            textBoxAddres.TabIndex = 1;
            // 
            // textBoxFio
            // 
            textBoxFio.Location = new Point(12, 12);
            textBoxFio.Name = "textBoxFio";
            textBoxFio.PlaceholderText = "Укажите ФИО пользователя";
            textBoxFio.Size = new Size(284, 23);
            textBoxFio.TabIndex = 0;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // SetUserForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(492, 195);
            Controls.Add(splitContainer1);
            Name = "SetUserForm";
            Text = "SetUserForm";
            Load += SetUserForm_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TextBox textBoxAge;
        private TextBox textBoxAddres;
        private TextBox textBoxFio;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private ComboBox comboBoxUserAccess;
        private Button _CancelButton;
        private Button SaveButton;
        private ErrorProvider errorProvider1;
    }
}