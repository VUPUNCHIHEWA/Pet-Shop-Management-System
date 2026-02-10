using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pet_Shop_Management_System
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Cus CustomerInfo = new Cus();
             CustomerInfo.Show();  

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Product ProductInfo = new Product();
            ProductInfo.Show();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Sales SalesInfo = new Sales();
            SalesInfo.Show();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to logout ?", "Confirm Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (check == DialogResult.Yes)
            {
                // go to login form

                Form2 login = new Form2();
                login.Show();
                // this.Hide();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Employee EmployeeInfo = new Employee();
            EmployeeInfo.Show();
        }
    }
}
