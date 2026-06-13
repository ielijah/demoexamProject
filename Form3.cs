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
        public Form3()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                decimal price = Convert.ToDecimal(txtPrice.Text.Replace('.', ',')); // Используй NumericUpDown и свойства ThousandsSeparator, Minimum, Maximum  
                decimal stock = Convert.ToDecimal(txtStock.Text.Replace('.', ',')); // Используй NumericUpDown и свойства ThousandsSeparator, Minimum, Maximum  
                decimal min = Convert.ToDecimal(txtMin.Text.Replace('.', ',')); // Используй NumericUpDown и свойства ThousandsSeparator, Minimum, Maximum  
                decimal pack = Convert.ToDecimal(txtPack.Text.Replace('.', ',')); // Используй NumericUpDown и свойства ThousandsSeparator, Minimum, Maximum  

                if (price < 0 || min < 0)
                {
                    Program.ShowWarning("Ошибка: Цена и мин. количество не могут быть меньше нуля!");
                    return;
                }

                using (var conn = new NpgsqlConnection(Program.connString))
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

                    //MessageBox.Show("Ура! Материал добавлен!");//колхоз
                    Program.ShowInfo("Ура! Материал добавлен!");//Текстовку поменять
                    this.Close(); 
                }
            }
            catch (Exception ex)
            {
                Program.ShowError(ex);
            }
        }

        private void Form3_Load(object sender, EventArgs e)//Куда тут  try-catch девался?
        {
            using (var conn = new NpgsqlConnection(Program.connString))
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

