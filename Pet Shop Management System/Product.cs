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
    public partial class Product : Form
    {
        public Product()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;"))
                {
                    con.Open();
                    using (SqlCommand cnn = new SqlCommand("Insert into Product values(@Product_id, @Type,@Category,@Price,@Quantity)", con))
                    {
                        cnn.Parameters.AddWithValue("@Product_id", int.Parse(textBox1.Text));
                        
                        cnn.Parameters.AddWithValue("@Type", comboBox1.Text);
                        cnn.Parameters.AddWithValue("@Category", comboBox2.Text);

                        cnn.Parameters.AddWithValue("@Price", int.Parse(textBox5.Text));
                        cnn.Parameters.AddWithValue("@Quantity", int.Parse(textBox6.Text));
                        cnn.ExecuteNonQuery();
                    }
                }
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
            SqlCommand cnn = new SqlCommand("Select*from Product", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();

            da.Fill(table);

            dataGridView1.DataSource = table;*/
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("UPDATE Product SET  Type = @Type,, Category=@Category, Price=@Price ,Quantity=@Quantity WHERE Product_id = @Product_id", con);

            cnn.Parameters.AddWithValue("@Product_id", int.Parse(textBox1.Text));

            

            cnn.Parameters.AddWithValue("@Type", comboBox1.Text);
            cnn.Parameters.AddWithValue("@Category", comboBox2.Text);



            cnn.Parameters.AddWithValue("@Price", int.Parse(textBox5.Text));

            cnn.Parameters.AddWithValue("@Quantity", int.Parse(textBox6.Text));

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

       

        private void button4_Click(object sender, EventArgs e)  


        {
            try
            {
                int id;
                if (!int.TryParse(textBox1.Text, out id))
                {
                    MessageBox.Show("Please enter a valid integer for ID.");
                    return; // Exit the method if parsing fails
                }

                using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;"))
                {
                    con.Open();

                    // Fetch the record before deleting
                    SqlCommand fetchCmd = new SqlCommand("SELECT * FROM Product WHERE Product_id = @Product_id", con);
                    fetchCmd.Parameters.AddWithValue("@Product_id", id);
                    SqlDataReader reader = fetchCmd.ExecuteReader();
                    string deletedRecordInfo = "";

                    if (reader.Read())
                    {
                        // Store the record information
                        deletedRecordInfo = $"Deleted Record:\nProduct_id: {reader["Product_id"]}\nType: {reader["Type"]}\nPrice: {reader["Price"]}";
                        reader.Close();

                        // Delete the record
                        SqlCommand deleteCmd = new SqlCommand("DELETE FROM Product WHERE Product_id = @Product_id", con);
                        deleteCmd.Parameters.AddWithValue("@Product_id", id);
                        int rowsAffected = deleteCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Data deleted\n" + deletedRecordInfo);
                        }
                        else
                        {
                            MessageBox.Show("No records deleted. Please check the ID.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("No record found with the provided ID.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }



        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
            SqlCommand cnn = new SqlCommand("Select*from Product", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();

            da.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            
            /*comboBox1.Items.Clear();
            comboBox2.Items.Clear();*/

            textBox5.Clear();
            textBox6.Clear();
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
