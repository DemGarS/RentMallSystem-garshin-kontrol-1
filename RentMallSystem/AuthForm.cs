using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RentMallSystem.Model;


namespace RentMallSystem
{
    public partial class AuthForm : Form
    {
        public AuthForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text;
            string password = txtPassword.Text;

            MessageBox.Show($"Вы ввели: {login} / {password}"); // Для теста
            if (login == "admin" && password == "123")
            {
                CurrentUser.Id = 1;
                CurrentUser.FirstName = "Иван";
                CurrentUser.SecondName = "Иванов";
                CurrentUser.MiddleName = "Иванович";
                CurrentUser.Role = "Администратор";

                MenuForm menu = new MenuForm();
                menu.Show();
                this.Hide();
            }
            else if (login == "Vladlena@gmai.com" && password == "07i7Lb")
            {
                CurrentUser.Id = 2;
                CurrentUser.FirstName = "Владлена";
                CurrentUser.SecondName = "Филенкова";
                CurrentUser.MiddleName = "Олеговна";
                CurrentUser.Role = "Менеджер А";

                MenuForm menu = new MenuForm();
                menu.Show();
                this.Hide();
            }
            else if (login == "Kar@gmai.com" && password == "6QF1WB")
            {
                MessageBox.Show("Ваш аккаунт заблокирован (Удален)!");
            }
            else
            {
                MessageBox.Show("Неверный логин или пароль!");
            }
        }

        private void AuthForm_Load(object sender, EventArgs e)
        {
            txtLogin.Text = "Vladlena@gmai.com";
            txtPassword.Text = "07i7Lb";
        }
    }
}