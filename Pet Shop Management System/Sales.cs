using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Pet_Shop_Management_System
{
    public partial class Sales : Form
    {
        // Connection String (Change only if needed)
        string conStr = @"Data Source=LAPTOP-OKB48AIS\SQLEXPRESS;
                          Initial Catalog=petshop;
                          Integrated Security=True;";

        public Sales()
        {
            InitializeComponent();
        }

        // Exit
        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // Clear
        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Clear(); // Sales ID (for Update/Delete)
            textBox2.Clear(); // Product ID
            textBox3.Clear(); // Employee ID
            textBox4.Clear(); // Customer ID
            textBox5.Clear(); // Quantity
            textBox6.Clear(); // Total
        }

        
        // SAVE (INSERT)
        
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBox2.Text, out int productId) ||
                    !int.TryParse(textBox3.Text, out int empId) ||
                    !int.TryParse(textBox4.Text, out int cusId) ||
                    !int.TryParse(textBox5.Text, out int qty) ||
                    !decimal.TryParse(textBox6.Text, out decimal total))
                {
                    MessageBox.Show("Please enter valid numbers");
                    return;
                }

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO Sales2
                    (Sales_date, Employee_id, Customer_id, Product_id, Quantity, Total)
                    VALUES
                    (@date,@emp,@cus,@pro,@qty,@total)", con);

                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@emp", empId);
                    cmd.Parameters.AddWithValue("@cus", cusId);
                    cmd.Parameters.AddWithValue("@pro", productId);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@total", total);

                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Sale Saved Successfully ✅");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
            }
        }

        
        // UPDATE
       
        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBox1.Text, out int saleId) ||
                    !int.TryParse(textBox2.Text, out int productId) ||
                    !int.TryParse(textBox3.Text, out int empId) ||
                    !int.TryParse(textBox4.Text, out int cusId) ||
                    !int.TryParse(textBox5.Text, out int qty) ||
                    !decimal.TryParse(textBox6.Text, out decimal total))
                {
                    MessageBox.Show("Please enter valid numbers");
                    return;
                }

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(@"
                    UPDATE Sales2 SET
                    Sales_date=@date,
                    Employee_id=@emp,
                    Customer_id=@cus,
                    Product_id=@pro,
                    Quantity=@qty,
                    Total=@total
                    WHERE Sales_id=@id", con);

                    cmd.Parameters.AddWithValue("@id", saleId);
                    cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                    cmd.Parameters.AddWithValue("@emp", empId);
                    cmd.Parameters.AddWithValue("@cus", cusId);
                    cmd.Parameters.AddWithValue("@pro", productId);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@total", total);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Updated Successfully ✅");
                    else
                        MessageBox.Show("ID Not Found ❌");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
            }
        }

       
        // DELETE
        
        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(textBox1.Text, out int saleId))
                {
                    MessageBox.Show("Enter valid Sale ID");
                    return;
                }

                using (SqlConnection con = new SqlConnection(conStr))
                {
                    con.Open();

                    SqlCommand cmd = new SqlCommand(
                        "DELETE FROM Sales2 WHERE Sales_id=@id", con);

                    cmd.Parameters.AddWithValue("@id", saleId);

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                        MessageBox.Show("Deleted Successfully ✅");
                    else
                        MessageBox.Show("ID Not Found ❌");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
            }
        }

      
        // DISPLAY
   
        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conStr))
                {
                    SqlCommand cmd =
                        new SqlCommand("SELECT * FROM Sales2", con);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dataGridView1.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error : " + ex.Message);
            }
        }

       
        // BACK TO DASHBOARD
        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();

            Dashboard d = new Dashboard();
            d.Show();
        }
    }
}
