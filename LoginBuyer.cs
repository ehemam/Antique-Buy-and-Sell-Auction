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
    public partial class LoginBuyer : Form
    {

        string ConnectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=PropertyDb;Integrated Security=True";
        public LoginBuyer()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Registration registration = new Registration();
            registration.Show();
            this.Hide();    
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection sqlCon = new SqlConnection(ConnectionString))
            {
                string check = @"SELECT COUNT(*) FROM Users
                         WHERE UserName = @UserName
                         AND [Password] = @Password
                         AND UserType = @UserType";

                using (SqlCommand com = new SqlCommand(check, sqlCon))
                {
                    com.Parameters.AddWithValue("@UserName", textBox1.Text.Trim());
                    com.Parameters.AddWithValue("@Password", textBox2.Text.Trim());
                    com.Parameters.AddWithValue("@UserType", "Buyer");

                    sqlCon.Open();

                    int temp = Convert.ToInt32(com.ExecuteScalar());

                    if (temp == 1)
                    {
                        MessageBox.Show("Buyer Login Successful!");

                        BuyerDashboard bd = new BuyerDashboard();
                        bd.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Invalid Buyer Username or Password!");
                    }
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void LoginBuyer_Load(object sender, EventArgs e)
        {

        }
    }
}
