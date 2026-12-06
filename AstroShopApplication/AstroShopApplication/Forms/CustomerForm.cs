using AstroShopApplication.Customer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AstroShopApplication.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerService _customerService = new CustomerService();
        private List<CustomerModel> _products = new List<CustomerModel>();

        public CustomerForm()
        {
            InitializeComponent();
            LoadProducts();
        }
        private void LoadProducts()
        {
            _products = _customerService.GetProducts();
            table.AutoGenerateColumns = true;
            table.DataSource = null;
            table.DataSource = _products;
        }

        private void table_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var item = table.Rows[e.RowIndex].DataBoundItem as CustomerModel;
            if (item == null) return;
            textBoxPrice.Text = item.price.ToString();
            textBoxWarranty.Text = item.warranty.ToString();
            textBoxCharges.Text = item.deliveryCharges.ToString();

        }

        private void textBoxQuanatity_TextChanged(object sender, EventArgs e)
        {
            var item = table.CurrentRow?.DataBoundItem as CustomerModel;
            if (item == null) return;

            if (int.TryParse(textBoxQuanatity.Text.Trim(), out int qty) && qty > 0)
            {
                decimal discountedPrice = item.price - (item.price * item.discount);
                decimal total = (discountedPrice * qty) + item.deliveryCharges;
                textBoxTotal.Text = total.ToString();
            }
            else
            {
                textBoxTotal.Text = "";
            }
        }

        private void buttonBuy_Click(object sender, EventArgs e)
        {
            var item = table.CurrentRow?.DataBoundItem as CustomerModel;
            if (item == null) return;

            int qty = int.Parse(textBoxQuanatity.Text.Trim());
            decimal totalBill = 0m;
            _customerService.BuyProduct(item.name, qty, ref totalBill);

            textBoxBillProduct.Text = item.name;
            textBoxBillQty.Text = qty.ToString();
            textBoxbillTotal.Text = totalBill.ToString();

            panelBill.Visible = true;
            panelBill.BringToFront();
        }

        private void buttonCancal_Click(object sender, EventArgs e)
        {
            textBoxPrice.Clear();
            textBoxWarranty.Clear();
            textBoxCharges.Clear();
            textBoxQuanatity.Clear();
            textBoxTotal.Clear();
            panelBill.Visible = false;
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
