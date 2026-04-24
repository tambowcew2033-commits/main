namespace WinFormsApp1
{
    partial class SaveForm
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
            saveButton = new Button();
            _cancellButton = new Button();
            SuspendLayout();
            // 
            // saveButton
            // 
            saveButton.Location = new Point(12, 177);
            saveButton.Name = "saveButton";
            saveButton.Size = new Size(116, 23);
            saveButton.TabIndex = 1;
            saveButton.Text = "Сохранить";
            saveButton.UseVisualStyleBackColor = true;
            saveButton.Click += button1_Click;
            // 
            // _cancellButton
            // 
            _cancellButton.Location = new Point(134, 177);
            _cancellButton.Name = "_cancellButton";
            _cancellButton.Size = new Size(113, 23);
            _cancellButton.TabIndex = 2;
            _cancellButton.Text = "Отменить";
            _cancellButton.UseVisualStyleBackColor = true;
            _cancellButton.Click += _cancellButton_Click;
            // 
            // SaveForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(259, 212);
            Controls.Add(_cancellButton);
            Controls.Add(saveButton);
            Name = "SaveForm";
            Text = "SaveForm";
            ResumeLayout(false);
        }

        #endregion
        private Button saveButton;
        private Button _cancellButton;
    }
}