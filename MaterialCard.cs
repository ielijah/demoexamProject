using System;
using System.Windows.Forms;

namespace demoexamProject
{
    public partial class MaterialCard : UserControl
    {
        public MaterialCard(string typeName, string matName, decimal minQty, decimal stockQty, decimal price, string unit, decimal packQty)
        {
            InitializeComponent();

            decimal batchCost = 0;
            if (stockQty < minQty)
            {
                decimal shortage = minQty - stockQty;
                decimal packages = Math.Ceiling(shortage / packQty); 
                batchCost = packages * packQty * price;
            }

            lblTitle.Text = $"{typeName} | {matName}";
            lblMin.Text = $"Минимальное количество: {minQty} {unit}";
            lblStock.Text = $"Количество на складе: {stockQty} {unit}";
            lblPrice.Text = $"Цена: {price:F2} р / Единица: {unit}";
            
            lblBatchCost.Text = $"Стоимость партии:\n{batchCost:F2} р";
        }
    }
}