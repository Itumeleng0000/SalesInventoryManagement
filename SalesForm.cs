using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace SalesInventoryManagement
{
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
        }

        public void LoadSales()
        {
            using (AppDbContext dbContext = new AppDbContext())
            {
                dataGridView1.DataSource = dbContext.Sales.ToList();
            }
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            LoadSales();
            CountSales();
        }

        //searching using linq
        public void SearchingSub()
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("PLEASE ENTER SALE ID TO SEARCH", "EMPTY SEARCH",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }

            int searching;

            if (!int.TryParse(textBox2.Text.Trim(), out searching))
            {
                MessageBox.Show("PLEASE ENTER A VALID SALE ID");
                textBox2.Focus();
                return;
            }

            using (AppDbContext ctx = new AppDbContext())
            {
                var search = ctx.Sales
                    .Where(x => x.SaleId == searching)
                    .ToList();

                dataGridView1.DataSource = null;

                if (search.Count == 0)
                {
                    MessageBox.Show("SALE ISNT FOUND!", "NO SALE FOUND",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dataGridView1.DataSource = search;
            }

        }

        //sub procedure for deleting 
        public void deletingSub()
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("PLEASE SELECT A SALE TO DELETE", "DELETING ISN'T GUARANTEED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult deleting = MessageBox.Show("DO YOU WANT TO DELETE THE SALE?", "ARE YOU SURE", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (deleting == DialogResult.No)
            {
                return;
            }

            try
            {
                using (AppDbContext ctx = new AppDbContext())
                {
                    int saleID = Convert.ToInt32(textBox1.Text);

                    SALES? sale = ctx.Sales.FirstOrDefault(x => x.SaleId == saleID);

                    if (sale == null)
                    {
                        MessageBox.Show("SALE ISNT FOUND!", "SELECT A SALE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    ctx.Sales.Remove(sale);
                    ctx.SaveChanges();
                }

                LoadSales();
                CountSales();

                MessageBox.Show("SALE HAS BEEN DELETED SUCCESSFULLY!", "DELETING IS GUARANTEED", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox1.Clear();
            }
            catch (Exception IB)
            {
                MessageBox.Show(IB.Message);
            }

        }

        //counting number of sales
        public void CountSales()
        {
            using (AppDbContext ctx = new AppDbContext())
            {
                int totalSales = ctx.Sales.Count();

                label6.Text = "Total Sales: " + totalSales;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            /*validation of inputs*/

            //total amount
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER TOTAL AMOUNT", "ENTER AMOUNT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (!textBox1.Text.All(char.IsDigit))
            {
                MessageBox.Show("PLEASE ENTER CORRECT TOTAL AMOUNT", "INVALID AMOUNT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }

            //SALES DATE CAN'T BE GREATER THAN TODAY
            if (dateTimePicker1.Value.Date > DateTime.Today)
            {
                MessageBox.Show("SALES DATE CANT BE GREATER THAN TODAY'S DATE", "INVALID DATE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dateTimePicker1.Focus();
                return;
            }

            try
            {
                SALES sales = new SALES();

                sales.SaleDate = Convert.ToDateTime(dateTimePicker1.Value.Date);
                sales.TotalAmount = Convert.ToDouble(textBox1.Text);

                using (AppDbContext dbContext = new AppDbContext())
                {
                    dbContext.Sales.Add(sales);

                    dbContext.SaveChanges();

                    CountSales();


                }

                LoadSales();

                MessageBox.Show("THE SALE HAS BEEN ADDED SUCCESSFULLY!", "ADDED GRANTEED", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dateTimePicker1.Value = DateAndTime.Now;
                dateTimePicker1.CustomFormat = "";
                textBox1.Clear();

                textBox1.Focus();

            }
            catch (FormatException)
            {
                MessageBox.Show("PLEASE MAKE SURE YOU HAVE ENTERED CORRECT DATE AND CORRECT TOTAL AMOUNT OF SALE", "AN ERROR HAS OCCURE. CHECK FOR INPUTS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception IB)
            {
                MessageBox.Show(IB.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                textBox1.Text = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells["TotalAmount"].Value);
                dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["SaleDate"].Value);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            /*validation of inputs*/

            //total amount
            if (textBox1.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER TOTAL AMOUNT", "ENTER AMOUNT", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }
            if (!textBox1.Text.All(char.IsDigit))
            {
                MessageBox.Show("PLEASE ENTER CORRECT TOTAL AMOUNT", "INVALID AMOUNT", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus();
                return;
            }

            //SALES DATE CAN'T BE GREATER THAN TODAY
            if (dateTimePicker1.Value.Date > DateTime.Today)
            {
                MessageBox.Show("SALES DATE CANT BE GREATER THAN TODAY'S DATE", "INVALID DATE", MessageBoxButtons.OK, MessageBoxIcon.Error);
                dateTimePicker1.Focus();
                return;
            }

            try
            {


            }
            catch (FormatException)
            {
                MessageBox.Show("PLEASE MAKE SURE YOU HAVE ENTERED CORRECT DATE AND CORRECT TOTAL AMOUNT OF SALE", "AN ERROR HAS OCCURE. CHECK FOR INPUTS", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception IB)
            {
                MessageBox.Show(IB.Message);
            }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //calling searching method in search button
            SearchingSub();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //calling the deleting sub 
            deletingSub();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 FORM = new Form1();
            FORM.ShowDialog();
        }
        //THE END
    }
}
