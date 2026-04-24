using WinFormsApp1;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp1
{

    public partial class SetUserForm : Form
    {
        // Импорт функции создания консоли
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool AllocConsole();

        // Импорт функции для освобождения консоли (при закрытии)
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool FreeConsole();
        public SetUserForm()
        {
            InitializeComponent();

            this.CancelButton = _CancelButton;  // ESC → CancelButton_Click
            this.AcceptButton = SaveButton;

            this.AutoValidate=AutoValidate.EnableAllowFocusChange; //более мягкая форма блокировки при валидации, в случае если указано неверно то можно перейти на другое поле
            textBoxFio.Validating += fioBox_Validating;//подписка на события валидации методом
            textBoxAddres.Validating += adressBox_Validating;//подписка на события валидации методом
            textBoxAge.Validating += ageBox_Validating;//подписка на события валидации методом
            comboBoxUserAccess.Validating += accesComboBox_Validating;//подписка на события валидации методом
        }

        //Валидация ошибок заполнения
        private void fioBox_Validating(object? sender, CancelEventArgs e) 
        {
            if (String.IsNullOrEmpty(textBoxFio.Text))
            {
                errorProvider1.SetError(textBoxFio, "Заполните ФИО");
                e.Cancel = true;
                return;
            }
            
            if (textBoxFio.Text.Length < 5)
            {
                errorProvider1.SetError(textBoxFio, "Слишком короткое ФИО");
                e.Cancel = true;
                return;
            }
            
            errorProvider1.Clear();

        }

        private void adressBox_Validating(object? sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxAddres.Text))
            {
                errorProvider1.SetError(textBoxAddres, "Заполните адрес пользователя");
                e.Cancel = true;
                return;
            }
            
            if (textBoxAddres.Text.Length < 3)
            {
                errorProvider1.SetError(textBoxAddres, "Слишком короткий адрес");
                e.Cancel = true;
                return;
            }

            errorProvider1.Clear();

        }        
        private void ageBox_Validating(object? sender, CancelEventArgs e)
        {
            if (String.IsNullOrEmpty(textBoxAge.Text))
            {
                errorProvider1.SetError(textBoxAge, "Некорректный возраст!");
                e.Cancel = true;
                return;
            }
            
            if (!int.TryParse(textBoxAge.Text, out int age))
            {
                errorProvider1.SetError(textBoxAge, "Укажите возраст!");
                e.Cancel = true;
                return;
            }

            if (age < 0||age>150)
            {
                errorProvider1.SetError(textBoxAge, "Укажите возраст от 0 до 150");
                e.Cancel = true;
                return;
            }

            errorProvider1.Clear();
        }
        //Вали

        private void accesComboBox_Validating(object? sender, CancelEventArgs e)
        {
            if (comboBoxUserAccess.SelectedValue == null)
            {
                errorProvider1.SetError(textBoxAge, "Выберите уровень доступа");
                e.Cancel = true;
                return;
            }

            errorProvider1.Clear();
        }



        private void SetUserForm_Load(object sender, EventArgs e)
        {
            DBconnect dBconnect = new DBconnect();
            dBconnect.GetAccess(comboBoxUserAccess);

            comboBoxUserAccess.Text = "Выберите..."; //дефолт для комбобокса 


        }


        private void SaveButton_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren(ValidationConstraints.Enabled))
            {
                return;
            }

            Person person = new Person();
            person.Fio = textBoxFio.Text;
            person.Addres = textBoxAddres.Text;
            person.Age = Convert.ToInt32(textBoxAge.Text);
            person.AccessLevelId = (int)comboBoxUserAccess.SelectedValue;

            DialogResult results = MessageBox.Show(
                $"Вы указали пользователя - {person.Fio}\r\nАдрес - {person.Addres}\r\nВозраст - {person.Age}\r\nУровень доступа - {comboBoxUserAccess.Text}\r\nСохранить пользователя?",
                "Сохранение пользователя",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1,
                MessageBoxOptions.DefaultDesktopOnly);

            if (results == DialogResult.Yes)
            {
                DBconnect dBconnect = new DBconnect();
                dBconnect.InsertedPerson(person);
            }
            if (results == DialogResult.No)
            {
                MessageBox.Show(
                $"Сохранение пользователя отменено",
                "Сохранение пользователя");

                this.Close();
            }




            //DBconnect dBconnect = new DBconnect();
            //dBconnect.InsertedPerson(person);

            //this.DialogResult = DialogResult.OK;
            //this.Close();
        }

        private void _CancelButton_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
