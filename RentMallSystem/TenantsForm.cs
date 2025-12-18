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
    public partial class TenantsForm : Form
    {
        DataTable table = new DataTable();

        public TenantsForm()
        {
            InitializeComponent();

            // Создаем таблицу
            table.Columns.Add("ID", typeof(int));
            table.Columns.Add("Название", typeof(string));
            table.Columns.Add("Телефон", typeof(string));
            table.Columns.Add("Адрес", typeof(string));

            // Тестовые данные
            table.Rows.Add(1, "AG Marine", "+7(495)526-14-53", "Москва, Бабаевская улица д.16");
            table.Rows.Add(2, "Art-elle", "+7(495)250-58-94", "СПб, Амбарная улица д.25");

            dataGridView1.DataSource = table;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int maxId = 0;
                foreach (DataRow row in table.Rows)
                {
                    if ((int)row["ID"] > maxId)
                        maxId = (int)row["ID"];
                }

                table.Rows.Add(maxId + 1, "Новый арендатор", "+7(999)000-00-00", "Адрес");
                MessageBox.Show("Добавлено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                int id = (int)row.Cells["ID"].Value;

                foreach (DataRow tableRow in table.Rows)
                {
                    if ((int)tableRow["ID"] == id)
                    {
                        tableRow["Название"] = tableRow["Название"] + " (изменено)";
                        MessageBox.Show("Изменено!");
                        break;
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку!");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (MessageBox.Show("Удалить?", "Подтверждение",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    var row = dataGridView1.SelectedRows[0];
                    int id = (int)row.Cells["ID"].Value;

                    foreach (DataRow tableRow in table.Rows)
                    {
                        if ((int)tableRow["ID"] == id)
                        {
                            table.Rows.Remove(tableRow);
                            MessageBox.Show("Удалено!");
                            break;
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите строку!");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MenuForm menu = new MenuForm();
            menu.Show();
            this.Close();
        }

        private void TenantsForm_Load(object sender, EventArgs e)
        {

        }

        private void TenantsForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}