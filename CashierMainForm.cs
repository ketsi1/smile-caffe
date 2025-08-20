using System;
using System.Windows.Forms;

namespace Cafa_Project
{
    public partial class CashierMainForm : Form
    {
        public CashierMainForm()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are You Sure You Want to exit", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes) {

                Application.Exit();
            }
        }
        public void disable()
        {
            AdminDashbord.Hide();
            AddProduct.Hide();
            Customer.Hide();
            label3.Hide();
            label4.Hide();
            label5.Hide();

            adminDashbord2.Visible = false;
            adminAddProduct1.Visible = false;
            cashierOrderForm3.Visible = false;
            cashierCustomerForm4.Visible = false;
            guest1.Visible = true;



        }
        private void button2_Click(object sender, EventArgs e)
        {
           
        }

        private void adminAddProduct1_Load(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            adminDashbord2.Visible = false;
            adminAddProduct1.Visible = false;
            cashierOrderForm3.Visible = true;
            cashierCustomerForm4.Visible = false;
            guest1.Visible=false;

            CashierOrderForm coForm= cashierOrderForm3 as CashierOrderForm;
            if (coForm != null)
            {
                coForm.refeshData();
            }

        }

        private void cashierOrderForm1_Load(object sender, EventArgs e)
        {

        }

        private void lblLogout_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are You Sure You Want to Sign out", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();


                this.Hide();
            }
        }

        private void lblclose_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are You Sure You Want to Exit", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {


                Application.Exit();
            }
        }

        public void AdminDashbord_Click(object sender, EventArgs e)
        {
            adminDashbord2.Visible = true;
            adminAddProduct1.Visible=false;
            cashierOrderForm3.Visible=false;
            cashierCustomerForm4.Visible=false;
            guest1.Visible = false;


            AdminDashbord adForm = adminDashbord2 as AdminDashbord;

            if (adForm != null)
            {
                adForm.refeshData();
               }

        }

        public void AddProduct_Click(object sender, EventArgs e)
        {
            adminDashbord2.Visible = false;
            adminAddProduct1.Visible = true;
            cashierOrderForm3.Visible = false;
            cashierCustomerForm4.Visible = false;
            guest1.Visible = false;


            AdminAddProduct aaProd = adminAddProduct1 as AdminAddProduct;
            if (aaProd != null)
            {
                aaProd.refeshData();
            }

        }

        public void Customer_Click(object sender, EventArgs e)
        {
            adminDashbord2.Visible = false;
            adminAddProduct1.Visible = false;
            cashierOrderForm3.Visible = false;
            cashierCustomerForm4.Visible = true;
            guest1.Visible = false;




            CashierCustomerForm ccForm = cashierCustomerForm4 as CashierCustomerForm;
            if (ccForm != null)
            {
                ccForm.refeshData();
            }
            else
            {

            }
        }

        private void adminAddUsers1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void adminDashbord2_Load(object sender, EventArgs e)
        {

        }

        private void guest1_Load(object sender, EventArgs e)
        {

        }
    }
}
