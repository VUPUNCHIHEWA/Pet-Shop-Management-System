using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pet_Shop_Management_System
{
    public partial class Cus : Form
    {
        public Cus()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {


            try
            {
                // Your code here

                SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
                con.Open();
                SqlCommand cnn = new SqlCommand("Insert into Customer values(@Customer_id, @Cus_Name, @Address,@Phone_number,@Email)", con);


                cnn.Parameters.AddWithValue("@Customer_id", int.Parse(textBox1.Text));

                cnn.Parameters.AddWithValue("@Cus_Name", textBox2.Text);

                cnn.Parameters.AddWithValue("@Address", textBox3.Text);

                cnn.Parameters.AddWithValue("@Phone_number", int.Parse(textBox4.Text));

                cnn.Parameters.AddWithValue("@Email", textBox5.Text);

                cnn.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Data saved");


            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }






           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            /*SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
            SqlCommand cnn = new SqlCommand("Select*from Customer", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();

            da.Fill(table);

            dataGridView1.DataSource = table;*/

        }

        private void button3_Click(object sender, EventArgs e)
        {

            try
            {
                SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
                con.Open();
                SqlCommand cnn = new SqlCommand("UPDATE Customer SET Cus_Name = @Cus_Name, Address = @Address, Phone_number=@Phone_number,Email=@Email WHERE Customer_id = @Customer_id", con);

                cnn.Parameters.AddWithValue("@Customer_id", int.Parse(textBox1.Text));

                cnn.Parameters.AddWithValue("@Cus_Name", textBox2.Text);

                cnn.Parameters.AddWithValue("@Address", textBox3.Text);

                cnn.Parameters.AddWithValue("@Phone_number", int.Parse(textBox4.Text));

                cnn.Parameters.AddWithValue("@Email", textBox5.Text);

                int rowsAffected = cnn.ExecuteNonQuery();

                if (rowsAffected > 0)
                {
                    MessageBox.Show("Data updated");
                }
                else
                {
                    MessageBox.Show("No records updated. Please check the ID.");
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }







            /* SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
             con.Open();
             SqlCommand cnn = new SqlCommand("Update Customer set Name =  @Name, Address = @Address)", con);

             cnn.Parameters.AddWithValue("@ID", int.Parse(textBox1.Text));

             cnn.Parameters.AddWithValue("@Name", textBox2.Text);

             cnn.Parameters.AddWithValue("@Address", textBox3.Text);

             cnn.ExecuteNonQuery();

             con.Close();

             MessageBox.Show("Data updated");*/
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("Delete Customer where Customer_id = @Customer_id", con);
            cnn.Parameters.AddWithValue("@Customer_id", int.Parse(textBox1.Text));

            cnn.ExecuteNonQuery();

            con.Close();

            MessageBox.Show("Data deleted");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
            SqlCommand cnn = new SqlCommand("Select*from Customer", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();

            da.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();


        }

        private void button8_Click(object sender, EventArgs e)
        {
            // Close the current customer form
            this.Close();

            // Assuming "DashboardForm" is the name of your dashboard form class
            Dashboard dashboardForm = new Dashboard();
            dashboardForm.Show(); // Open the dashboard form
        }
    }
}
