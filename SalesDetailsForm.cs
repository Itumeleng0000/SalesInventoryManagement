using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SalesInventoryManagement
{
    public partial class SalesDetailsForm : Form
    {
        public SalesDetailsForm()
        {
            InitializeComponent();
        }

        public void LoadSales()
        {
            using (AppDbContext dbContext = new AppDbContext())
            {
                comboBox1.DataSource = dbContext.Sales.ToList();
                comboBox1.DisplayMember = "SaleId";
                comboBox1.ValueMember = "SaleId";
            }
        }

        //loading sales into combo box2 which is for selecting sales
        public void LoadProduct()
        {
            using (AppDbContext ctx = new AppDbContext())
            {
                comboBox2.DataSource = ctx.Products.ToList();
                comboBox2.DisplayMember = "ProductName";
                comboBox2.ValueMember = "ProductId";
            }
        }

        //for adding salesDetails
        public void AddingSalesDetails()
        {
            /*7validation of inputs*/

            //for sales
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT PRODUCT SALE", "SELECT SALE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            //for product
            if (comboBox2.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT A PRODUCT ", "SELECT PRODUCT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox2.DroppedDown = true;
                return;
            }

            //FOR QUANTITY I HAVE SET IT TO 1 SO NO NEED FOR VALIDATION

            //FOR UNIT PRICE
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER UNIT PRICE", "ENTER AMOUNT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (!textBox1.Text.All(char.IsDigit))
            {
                MessageBox.Show("PLEASE ENTER CORRECT AMOUNT ", "INVALID AMOUNT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }

            try
            {
                SalesDetails sales = new SalesDetails();

                sales.SalesId = Convert.ToInt32(comboBox1.SelectedValue);
                sales.ProductId = Convert.ToInt32(comboBox2.SelectedValue);
                sales.Quantity = Convert.ToInt32(numericUpDown1.Value);
                sales.UnitPrice = Convert.ToDouble(textBox1.Text);

                using (AppDbContext ctx = new AppDbContext())
                {
                    ctx.SalesDetails.Add(sales);
                    ctx.SaveChanges();

                    MessageBox.Show("SALE DETAILS HAS BEEN ADDED", "SUCCESSFUL ADDED", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }


            }
            catch (FormatException)
            {
                MessageBox.Show("MAKE SURE YOU'VE ENTERED CORRECT UNIT-AMOUNT / QUANTITY", "AN ERROR HAS OCCURED", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception IB)
            {
                MessageBox.Show(IB.Message);

            }



        }


        //for SQL Table To Appear In The DataGridView
        public void loadTableSales()
        {
            using (AppDbContext ctx = new AppDbContext())
            {
                dataGridView1.DataSource = ctx.SalesDetails.ToList();
            }
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            loadTableSales();
        }

        private void SalesDetailsForm_Load(object sender, EventArgs e)
        {
            LoadProduct();
            LoadSales();
            loadTableSales();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddingSalesDetails();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //GOING BCK TO FORM 1
            Form1 FORM=new Form1();
            FORM.ShowDialog();
        }
    }
}
