using AstroShopApplication.Admin;
using AstroShopApplication.Customer;
using AstroShopApplication.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace AstroShopApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Admin_Click(object sender, EventArgs e)
        {
            PnlLogin.Visible = true;
        }

        private void Customer_Click(object sender, EventArgs e)
        {
            this.Hide();
            using (CustomerForm customerForm = new CustomerForm())
            {
                customerForm.ShowDialog();
            }
            this.Show();
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void pnlButton_Click(object sender, EventArgs e)
        {
            PnlLogin.Visible = false;
        }

        private void pnlButton1_Click(object sender, EventArgs e)
        {
            string name = textbox1.Text.Trim();
            string password = textbox2.Text.ToString();

            if (name == "usman" && password == "661")
            {
                this.Hide();
                using (AdminForm adminForm = new AdminForm())
                {
                    adminForm.ShowDialog();
                }
                this.Show();
            }
            else
            {
                textbox1.Text = "";
                textbox2.Text = "";
                textbox3.Text = "WRONG NAME OR PASSWORD...TRY AGAIN";
                MessageBox.Show("try again...!");
            }

        }
    }
}
