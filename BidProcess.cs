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

namespace Antique_Buy_and_Sell_Auction_Management_System
{
    public partial class BidProcess : Form
    {

        string ConnectionString = @"Data Source=.\SQLEXPRESS;Initial Catalog=PropertyDb;Integrated Security=True";
        public BidProcess()
        {
            InitializeComponent();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            int userID;
            int propertyID;
            decimal bidAmount;

            if (!int.TryParse(textBox1.Text.Trim(), out userID) ||
                !int.TryParse(textBox2.Text.Trim(), out propertyID) ||
                !decimal.TryParse(textBox3.Text.Trim(), out bidAmount))
            {
                MessageBox.Show("Please enter valid User ID, Item ID and Bid Amount.");
                return;
            }

            if (bidAmount <= 0)
            {
                MessageBox.Show("Bid amount must be greater than zero.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(ConnectionString))
            {
                connection.Open();

                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    // Check Buyer
                    string userQuery = "SELECT COUNT(*) FROM Users WHERE UserID=@UserID AND UserType='buyer'";

                    using (SqlCommand cmd = new SqlCommand(userQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);

                        if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                        {
                            throw new Exception("Invalid Buyer User ID.");
                        }
                    }

                    // Check Antique Item
                    string propertyQuery = @"SELECT BasePrice,
                ISNULL(CurrentHighestBid, 0)
                FROM Property
                WHERE PropertyID=@PropertyID";

                    decimal basePrice;
                    decimal highestBid;

                    using (SqlCommand cmd = new SqlCommand(propertyQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@PropertyID", propertyID);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                throw new Exception("Antique Item not found.");
                            }

                            basePrice = Convert.ToDecimal(reader[0]);
                            highestBid = Convert.ToDecimal(reader[1]);
                        }
                    }

                    // Validate Bid
                    if (bidAmount <= Math.Max(basePrice, highestBid))
                    {
                        throw new Exception("Your bid must be higher than the Base Price and Current Highest Bid.");
                    }

                    // Insert Bid
                    string insertQuery = @"INSERT INTO Bidtable
                (UserID, PropertyId, BidAmount)
                VALUES (@UserID, @PropertyID, @BidAmount)";

                    using (SqlCommand cmd = new SqlCommand(insertQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        cmd.Parameters.AddWithValue("@PropertyID", propertyID);

                        SqlParameter amountParam = cmd.Parameters.Add("@BidAmount", SqlDbType.Decimal);
                        amountParam.Precision = 18;
                        amountParam.Scale = 2;
                        amountParam.Value = bidAmount;

                        cmd.ExecuteNonQuery();
                    }

                    // Update Highest Bid
                    string updateQuery = @"UPDATE Property
                SET CurrentHighestBid=@BidAmount
                WHERE PropertyID=@PropertyID";

                    using (SqlCommand cmd = new SqlCommand(updateQuery, connection, transaction))
                    {
                        cmd.Parameters.AddWithValue("@PropertyID", propertyID);
                        cmd.Parameters.AddWithValue("@BidAmount", bidAmount);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Bid Submitted Successfully!");

                    textBox3.Clear();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show(ex.Message, "Bid Error");
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            using (SqlConnection sqlCon = new SqlConnection(ConnectionString))
            {
                sqlCon.Open();


                string query = "Select * from Bidtable";
                SqlCommand cmd = new SqlCommand(query, sqlCon);
                var reader = cmd.ExecuteReader();
                DataTable bidtable = new DataTable();
                bidtable.Load(reader);
                dataGridView1.DataSource = bidtable;
                sqlCon.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            BuyerDashboard buyerDashboard = new BuyerDashboard();   
            buyerDashboard.Show();  
            this.Hide();
        }

        private void BidProcess_Load(object sender, EventArgs e)
        {

        }
    }
    }

    

