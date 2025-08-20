using System;
using System.Collections.Generic;
using System.Windows.Forms;


namespace Cafa_Project
{
    public partial class CashierCustomerForm : UserControl
    {
        public CashierCustomerForm()
        {
            InitializeComponent();

            displayCustomerData();

        }
        public void refeshData()
        {
            if (InvokeRequired)
            {
                Invoke((MethodInvoker)refeshData);
                return;
            }
            InitializeComponent();

        } 
        public void displayCustomerData()
        {
            CustomersData cData = new CustomersData();

            List<CustomersData> listData = cData.allCustomers();

            datagridView1.DataSource = listData;
            Console.WriteLine();
        }
    
        private void datagridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
