using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace demoexamProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void AuthorizationButton_Click(object sender, EventArgs e)
        {
            try 
            {
                var conn = new NpgsqlConnection("Host=localhost;Port=5432;Username=postgres;Password=pimmini;Database=mozaika");
                conn.Open();

                string sql = @"SELECT r.name FROM ""user"" u JOIN role r ON u.role_id = r.id WHERE u.login = @login AND u.password = @password";
                var cmd = new NpgsqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@login", LoginBox.Text);
                cmd.Parameters.AddWithValue("@password", PasswordBox.Text);

                var result = cmd.ExecuteScalar();

                if (result != null)
                {
                    string role = result.ToString();
                    Form2 form2 = new Form2(role);
                    form2.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка: " + ex.Message);
            }

        }
    }
}
