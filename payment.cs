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
    public partial class payment : Form
    {

        string ConnectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=PropertyDb;Integrated Security=True";
        public payment()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(ConnectionString))
                {
                    connection.Open();

                    string query = @"
                INSERT INTO PaymentTable
                (UserID, PropertyId, PaymentAmount)
                VALUES
                (@UserID, @PropertyId, @PaymentAmount);

                UPDATE Property
                SET Status =
                    CASE
                        WHEN @PaymentAmount = ISNULL(CurrentHighestBid, 0)
                        THEN 'Sold'
                        ELSE 'UnSold'
                    END
                WHERE PropertyId = @PropertyId;
            ";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID",
                            Convert.ToInt32(textBox1.Text));

                        command.Parameters.AddWithValue("@PropertyId",
                            Convert.ToInt32(textBox2.Text));

                        command.Parameters.AddWithValue("@PaymentAmount",
                            Convert.ToDecimal(textBox3.Text));

                        command.ExecuteNonQuery();

                        MessageBox.Show("Payment Added Successfully!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Payment Error: " + ex.Message);
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {

            using (SqlConnection sqlCon = new SqlConnection(ConnectionString))
            {
                sqlCon.Open();


                string query = "Select * from PaymentTable";
                SqlCommand cmd = new SqlCommand(query, sqlCon);
                var reader = cmd.ExecuteReader();
                DataTable payment = new DataTable();
                payment.Load(reader);
                dataGridView1.DataSource = payment;
                sqlCon.Close();
            }
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            BuyerDashboard buyerDashboard = new BuyerDashboard();   
            buyerDashboard.Show();  
            this.Hide();
        }

        private void payment_Load(object sender, EventArgs e)
        {

        }
    }
}
