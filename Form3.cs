using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoexamProject
{
    public partial class Form3 : Form
    {
        string connString = "Host=localhost;Port=5432;Username=postgres;Password=pimmini;Database=mozaika";
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                decimal price = Convert.ToDecimal(txtPrice.Text.Replace('.', ','));
                decimal stock = Convert.ToDecimal(txtStock.Text.Replace('.', ','));
                decimal min = Convert.ToDecimal(txtMin.Text.Replace('.', ','));
                decimal pack = Convert.ToDecimal(txtPack.Text.Replace('.', ','));

                if (price < 0 || min < 0)
                {
                    MessageBox.Show("Ошибка: Цена и мин. количество не могут быть меньше нуля!", "Внимание");
                    return;
                }

                using (var conn = new NpgsqlConnection(connString))
                {
                    conn.Open();

                    string sql = @"INSERT INTO public.material 
                           (name, material_type_id, cost_of_unit, quantity_in_stock, minimal_quantity, quantity_in_pack, unit_of_measure_id) 
                           VALUES (@name, @type, @cost, @stock, @min, @pack, @unit)";

                    var cmd = new NpgsqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@name", txtName.Text);

                    cmd.Parameters.AddWithValue("@type", Convert.ToInt32(cmbType.SelectedValue));
                    cmd.Parameters.AddWithValue("@unit", Convert.ToInt32(cmbUnit.SelectedValue));

                    cmd.Parameters.AddWithValue("@cost", price);
                    cmd.Parameters.AddWithValue("@stock", stock);
                    cmd.Parameters.AddWithValue("@min", min);
                    cmd.Parameters.AddWithValue("@pack", pack);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Ура! Материал добавлен!");
                    this.Close(); 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            using (var conn = new NpgsqlConnection(connString))
            {
                conn.Open();

                string sqlTypes = "SELECT id, name FROM public.material_type";
                var adapterTypes = new NpgsqlDataAdapter(sqlTypes, conn);
                var dtTypes = new DataTable();
                adapterTypes.Fill(dtTypes);

                cmbType.DataSource = dtTypes;
                cmbType.DisplayMember = "name"; 
                cmbType.ValueMember = "id";     

                string sqlUnits = "SELECT id, name FROM public.unit";
                var adapterUnits = new NpgsqlDataAdapter(sqlUnits, conn);
                var dtUnits = new DataTable();
                adapterUnits.Fill(dtUnits);

                cmbUnit.DataSource = dtUnits;
                cmbUnit.DisplayMember = "name"; 
                cmbUnit.ValueMember = "id";   
            }
        }

    }
}

