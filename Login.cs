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

namespace Antique_Buy_and_Sell_Auction_Management_System
{
    public partial class Login : Form
    {

        string ConnectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=PropertyDb;Integrated Security=True";
        public Login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();   
            form.Show();
            this.Hide();
        }



        private void button1_Click_1(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection sqlCon = new SqlConnection(ConnectionString))
                {
                    string check = "SELECT COUNT(*) FROM Users WHERE UserName = @UserName AND Password = @Password";

                    using (SqlCommand com = new SqlCommand(check, sqlCon))
                    {
                        com.Parameters.AddWithValue("@UserName", textBox1.Text.Trim());
                        com.Parameters.AddWithValue("@Password", textBox2.Text.Trim());

                        sqlCon.Open();

                        int temp = Convert.ToInt32(com.ExecuteScalar());

                        MessageBox.Show("Database Match: " + temp);

                        if (temp > 0)
                        {
                            SellerDashboard sellerDashboard = new SellerDashboard();
                            sellerDashboard.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Username or Password");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }



        private void label4_Click_1(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Registration registrations = new Registration();    
            registrations.Show();
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }
    }
}
