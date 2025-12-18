using RentMallSystem.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RentMallSystem
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {
            InitializeComponent();
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Добро пожаловать, {CurrentUser.GetFullName()}";
            lblRole.Text = $"Роль: {CurrentUser.Role}";

            if (CurrentUser.Role == "Менеджер А" || CurrentUser.Role == "Менеджер С")
            {
                btnMalls.Enabled = true;
            }
            else
            {
                btnMalls.Enabled = false;
            }

            if (CurrentUser.Role == "Администратор")
            {
                btnTenants.Enabled = true;
            }
            else
            {
                btnTenants.Enabled = false;
            }


        }

        private void btnMalls_Click(object sender, EventArgs e)
        {
            MallsForm form = new MallsForm();
            form.Show();
            this.Hide();
        }

        private void btnTenants_Click(object sender, EventArgs e)
        {
            TenantsForm form = new TenantsForm();
            form.Show();
            this.Hide();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AuthForm auth = new AuthForm();
            auth.Show();
            this.Close();
        }
    }
}