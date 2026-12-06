using AstroShopApplication.Admin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace AstroShopApplication.Forms
{
    public partial class AdminForm : Form
    {
        private AdminService service;
        public AdminForm()
        {
            InitializeComponent();
            service = new AdminService();
            products();

        }

        private void products()
        {
            List<AdminModel> products = service.GetAllProducts();
            ProductsTable.DataSource = products;
        }

        private void AdminExitBtn_Click(object sender, EventArgs e)
        {
            var form1 = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            if (form1 != null)
            {
                form1.Show();
            }
            this.Close();
        }

        private void adminbtn1_Click(object sender, EventArgs e)
        {
            AddPanel.Visible = false;
            ProductsTable.DataSource = service.GetAllProducts();
        }

        private void adminbtn2_Click(object sender, EventArgs e)
        {
            ProductsTable.Visible = false;
            headerLabel1.Visible = false;
            RemovePanel.Visible = false;
            AddPanel.Visible = true;
            AddPanel.BringToFront();
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            string name = TextBoxName.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter a product name.");
                return;
            }

            try
            {
                decimal price = decimal.Parse(TextBoxPrice.Text.Trim());
                int warranty = int.Parse(TextBoxWarranty.Text.Trim());
                decimal discount = decimal.Parse(TextBoxDiscount.Text.Trim());
                decimal deliveryCharges = decimal.Parse(TextBoxCharges.Text.Trim());

                service.AddItem(name, price, warranty, discount, deliveryCharges);

                MessageBox.Show("Product saved!");

                TextBoxName.Clear();
                TextBoxPrice.Clear();
                TextBoxWarranty.Clear();
                TextBoxDiscount.Clear();
                TextBoxCharges.Clear();

                ProductsTable.DataSource = null;
                ProductsTable.DataSource = service.GetAllProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input: " + ex.Message);
            }

        }

        private void adminbtn1_Click_1(object sender, EventArgs e)
        {
            AddPanel.Visible = false;
            UpdatePanel.Visible = false;
            RemovePanel.Visible = false;
            ProductsTable.Visible = true;
            headerLabel1.Visible = true;
            ProductsTable.DataSource = service.GetAllProducts();
        }

        private void adminbtn3_Click(object sender, EventArgs e)
        {
            AddPanel.Visible = false;
            UpdatePanel.Visible = false;
            headerLabel1.Visible = false;
            ProductsTable.Visible = false;

            RemovePanel.Visible = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string targetName = TextBoxRemove.Text.Trim();

            if (string.IsNullOrWhiteSpace(targetName))
            {
                MessageBox.Show("Please enter a product name to remove.");
                return;
            }

            try
            {

                bool removed = service.RemoveItem(targetName);

                if (removed)
                {
                    MessageBox.Show("Product removed!");
                    TextBoxRemove.Clear();


                    ProductsTable.DataSource = null;
                    ProductsTable.DataSource = service.GetAllProducts();
                }
                else
                {
                    MessageBox.Show("Product not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error removing product: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RemovePanel.Visible = false;
            AddPanel.Visible = false;
            UpdatePanel.Visible = false;

            headerLabel1.Visible = true;
            ProductsTable.Visible = true;
            ProductsTable.BringToFront();

            ProductsTable.DataSource = null;
            ProductsTable.DataSource = service.GetAllProducts();
        }

        private void adminbtn4_Click(object sender, EventArgs e)
        {
            AddPanel.Visible = false;
            RemovePanel.Visible = false;
            ProductsTable.Visible = false;
            headerLabel1.Visible = false;

            UpdatePanel.Visible = true;
            UpdatePanel.BringToFront();
        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {
            string targetName = textBoxUpdate.Text.Trim();

            if (string.IsNullOrWhiteSpace(targetName))
            {
                MessageBox.Show("Please enter a product name.");
                return;
            }

            try
            {
                decimal newPrice = decimal.Parse(textBoxUpdatePrice.Text.Trim());


                bool updated = service.UpdatePrice(targetName, newPrice);

                if (updated)
                {
                    MessageBox.Show("Price updated!");
                    textBoxUpdate.Clear();
                    textBoxUpdatePrice.Clear();

                    ProductsTable.DataSource = null;
                    ProductsTable.DataSource = service.GetAllProducts();
                }
                else
                {
                    MessageBox.Show("Product not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid price: " + ex.Message);
            }
        }

        private void updateCancelBtn_Click(object sender, EventArgs e)
        {
            UpdatePanel.Visible = false;
            AddPanel.Visible = false;
            RemovePanel.Visible = false;

            headerLabel1.Visible = true;
            ProductsTable.Visible = true;
            ProductsTable.BringToFront();

            ProductsTable.DataSource = null;
            ProductsTable.DataSource = service.GetAllProducts();
        }
    }
}
