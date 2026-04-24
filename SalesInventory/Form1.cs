using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;


namespace SalesInventory
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {

        }

        SqlConnection con = new SqlConnection("Data Source = DESKTOP-2SBJ98E\\SQLEXPRESS; Initial Catalog=supermarket; " +
            "User Id = sa; Password=abc123");
        SqlCommand cmd;
        SqlDataReader read;
        string sql;
        private void button1_Click(object sender, EventArgs e)
        {
            string pname = txtPname.Text;
            string price = txtPrice.Text;
            string discount = txtDiscount.Text;

            sql = "insert into products(pname, price, discount) values(@pname, @price, @discount)";
            con.Open();
            cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@pname", pname);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@discount", discount);

            cmd.ExecuteNonQuery();
            MessageBox.Show("Record Added");
            con.Close();
            txtPname.Clear();
            txtPrice.Clear();
            txtDiscount.Clear();
            txtPname.Focus();






        }

        private void button3_Click(object sender, EventArgs e)
        {
            string pID = txtID.Text;
            sql = "Select * from products where id = @pID";
            con.Open();
            cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@pID", pID);
            SqlDataReader dr;
            dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                txtPname.Text = dr["Pname"].ToString();
                txtPrice.Text = dr["Price"].ToString();
                txtDiscount.Text = dr["Discount"].ToString();
            }
            else
            {
                MessageBox.Show("Product ID Not Found");
            }


            con.Close();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            string pname = txtPname.Text;
            string price = txtPrice.Text;
            string discount = txtDiscount.Text;
            string pID = txtID.Text;

            sql = "Update products set pname = @pname, price = @price, discount = @discount where id = @pID ";
            con.Open();
            cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@pname", pname);
            cmd.Parameters.AddWithValue("@price", price);
            cmd.Parameters.AddWithValue("@discount", discount);
            cmd.Parameters.AddWithValue("@pID", pID);

            cmd.ExecuteNonQuery();
            MessageBox.Show("Record Updated");
            con.Close();
            txtPname.Clear();
            txtPrice.Clear();
            txtDiscount.Clear();
            txtPname.Focus();


        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form3 f3 = new Form3();
            this.Hide();
            f3.Show();
        }
    }
}

          

