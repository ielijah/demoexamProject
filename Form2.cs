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
    public partial class Form2 : Form
    {
        public Form2(string role)
        {
            InitializeComponent();
            toolStripStatusLabel1.Text = $"Привет, {role}!";
            LoadMaterials();
        }

        private void LoadMaterials()
        {

            flowLayoutPanel1.Controls.Clear();

            try
            {
                using (var conn = new NpgsqlConnection(Program.connString))
                {
                    conn.Open(); 

                    string sql = @"
                SELECT mt.name, m.name, m.minimal_quantity, m.quantity_in_stock, 
                       m.cost_of_unit, u.name, m.quantity_in_pack 
                FROM public.material m
                JOIN public.material_type mt ON m.material_type_id = mt.id
                JOIN public.unit u ON m.unit_of_measure_id = u.id";

                    var cmd = new NpgsqlCommand(sql, conn);
                    var reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {

                        string typeName = reader.GetString(0);
                        string matName = reader.GetString(1);
                        decimal minQty = reader.GetDecimal(2);
                        decimal stockQty = reader.GetDecimal(3);
                        decimal price = reader.GetDecimal(4);
                        string unit = reader.GetString(5);
                        decimal packQty = reader.GetDecimal(6);

                        MaterialCard card = new MaterialCard(typeName, matName, minQty, stockQty, price, unit, packQty);

                        flowLayoutPanel1.Controls.Add(card);
                    }
                }
            }
            catch (Exception ex)
            {
                Program.ShowError(ex, "Ошибка при загрузке материалов: ");
            }
        }


        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (Program.ShowQuestion("Вы уверены, что хотите завершить работу программы?") == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            f3.ShowDialog();
            LoadMaterials();
        }
    }
}
