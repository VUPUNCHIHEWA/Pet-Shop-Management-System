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
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            // Close the current customer form
            this.Close();

            // Assuming "DashboardForm" is the name of your dashboard form class
            Dashboard dashboardForm = new Dashboard();
            dashboardForm.Show(); // Open the dashboard form
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Establish the database connection
                using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;"))
                {
                    con.Open();

                    // Define the SQL command with parameters
                    SqlCommand cmd = new SqlCommand("INSERT INTO Employee (Employee_id, Emp_Name, Email, Phone_number, Hire_date, Salary) VALUES (@Employee_id, @Emp_Name, @Email, @Phone_number, @Hire_date, @Salary)", con);

                    // Add parameter values
                    cmd.Parameters.AddWithValue("@Employee_id", int.Parse(textBox1.Text));
                    cmd.Parameters.AddWithValue("@Emp_Name", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Email", textBox3.Text);

                    string phoneNumberString = new string(textBox4.Text.Where(char.IsDigit).ToArray());
                    cmd.Parameters.AddWithValue("@Phone_number", int.Parse(phoneNumberString));

                    cmd.Parameters.AddWithValue("@Hire_date", DateTime.Parse(textBox5.Text));

                    string salaryString = new string(textBox6.Text.Where(char.IsDigit).ToArray());
                    cmd.Parameters.AddWithValue("@Salary", int.Parse(salaryString));

                    // Execute the SQL command
                    cmd.ExecuteNonQuery();

                    MessageBox.Show("Data saved");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
            con.Open();
            SqlCommand cnn = new SqlCommand("UPDATE Employee SET Emp_Name = @Emp_Name, Email = @Email, Phone_number=@Phone_number, Hire_date=@Hire_date, Salary=@Salary WHERE Employee_id = @Employee_id", con);
            cnn.Parameters.AddWithValue("@Employee_id", int.Parse(textBox1.Text));
            cnn.Parameters.AddWithValue("@Emp_Name", textBox2.Text);
            cnn.Parameters.AddWithValue("@Email", textBox3.Text);

            string phoneNumberString = new string(textBox4.Text.Where(char.IsDigit).ToArray());
            cnn.Parameters.AddWithValue("@Phone_number", int.Parse(phoneNumberString));

            cnn.Parameters.AddWithValue("@Hire_date", DateTime.Parse(textBox5.Text));

            string salaryString = new string(textBox6.Text.Where(char.IsDigit).ToArray());
            cnn.Parameters.AddWithValue("@Salary", int.Parse(salaryString));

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

        private void button5_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;");
            SqlCommand cnn = new SqlCommand("Select*from Employee", con);

            SqlDataAdapter da = new SqlDataAdapter(cnn);
            DataTable table = new DataTable();

            da.Fill(table);

            dataGridView1.DataSource = table;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int Employee_id;
                if (!int.TryParse(textBox1.Text, out Employee_id))
                {
                    MessageBox.Show("Please enter a valid integer for ID.");
                    return; // Exit the method if parsing fails
                }

                using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-OKB48AIS\\SQLEXPRESS;Initial Catalog=petshop;Integrated Security=True;"))
                {
                    con.Open();

                    // Fetch the record before deleting
                    SqlCommand fetchCmd = new SqlCommand("SELECT * FROM Employee WHERE Employee_id = @Employee_id", con);
                    fetchCmd.Parameters.AddWithValue("@Employee_id", Employee_id);
                    SqlDataReader reader = fetchCmd.ExecuteReader();
                    string deletedRecordInfo = "";

                    if (reader.Read())
                    {
                        // Store the record information
                        deletedRecordInfo = $"Deleted Record:\nEmployee_id: {reader["Employee_id"]}\nEmp_Name: {reader["Emp_Name"]}\nEmail: {reader["Email"]}\nPhone_number: {reader["Phone_number"]}\nHire_date: {reader["Hire_date"]}\nSalary: {reader["Salary"]}";
                        reader.Close();

                        // Delete the record
                        SqlCommand deleteCmd = new SqlCommand("DELETE FROM Employee WHERE Employee_id = @Employee_id", con);
                        deleteCmd.Parameters.AddWithValue("@Employee_id", Employee_id);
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
    }
}

