using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
namespace Demo_exam
{
    public partial class Form1 : Form
    {
        dataBase dataBase = new dataBase();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private role.UserRole ParseRole(string roleName)
        {
            roleName = roleName.Trim().ToLower();
            if (roleName.Contains("Админ")) return role.UserRole.Admin;
            if (roleName.Contains("Менедж")) return role.UserRole.Manager;
            if (roleName.Contains("клиент")) return role.UserRole.Client;

            return role.UserRole.Guest;
        }


        private void loginButton_Click(object sender, EventArgs e)
        {
            var login = loginTextBox.Text;
            var password = passwordTextBox.Text;

            if (login == " " || password == " ")
            {
                MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SqlDataAdapter adapter = new SqlDataAdapter();
            DataTable table = new DataTable();

            string loginString = $"select Role, UserSurname, UserName, UserPatronymic, Login, Password from [User] where Login='{login}' and Password='{password}'";

            SqlCommand command = new SqlCommand(loginString, dataBase.getConnection());
            adapter.SelectCommand = command;

            adapter.Fill(table);

            if (table.Rows.Count == 1)
            {
                MessageBox.Show("Вы успешно вошли!", "Успешно!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                string roleName = table.Rows[0]["Role"].ToString();
                string surName = table.Rows[0]["USerSurname"].ToString();
                string name = table.Rows[0]["UserName"].ToString();
                string patronymic = table.Rows[0]["UserPatronymic"].ToString();
                string fio = surName + ' ' + name + ' ' + patronymic;
                role.UserName = string.IsNullOrWhiteSpace(fio) ? login : fio;
                role.Role = ParseRole(roleName);
                Product_Form product_frm = new Product_Form();
                this.Hide();
                product_frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Такого аккаунта не существует!", "Аккаунт не найден!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void GuestButton_Click(object sender, EventArgs e)
        {
            Product_Form product_frm = new Product_Form();
            product_frm.Show();
            this.Hide();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
