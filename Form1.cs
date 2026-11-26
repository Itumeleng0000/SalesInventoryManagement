using Microsoft.VisualBasic;
using System;
using System.Linq;
using System.Windows.Forms;


namespace SalesInventoryManagement
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        public void LoadProduct()
        {
            using (AppDbContext dbContext = new AppDbContext())
            {
                dataGridView1.DataSource = dbContext.Products.ToList();
            }

        }

        //counting number of products
        public void CountingProducts()
        {
            using (AppDbContext context = new AppDbContext())
            {
                int totalProducts=context .Products.Count();

                label5.Text = totalProducts.ToString();
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProduct();

            comboBox1.Items.Add("ELECTRONICS");
            comboBox1.Items.Add("FURNITURE");
            comboBox1.Items.Add("STATIONERY");
            comboBox1.Items.Add("CLOTHING");
            comboBox1.Items.Add("GROCERIES");
            comboBox1.Items.Add("HOUSEHOLD ITEMS");
            comboBox1.Items.Add("COMPUTER ACCESSORIES");
            comboBox1.Items.Add("OFFICE EQUIPMENT");
            comboBox1.Items.Add("SPORTS EQUIPMENT");
            comboBox1.Items.Add("OTHER");

            CountingProducts();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            /*validation of inputs*/

            //product name
            // CHECK IF PRODUCT NAME IS EMPTY
            // CHECK IF PRODUCT NAME IS EMPTY
            if (textBox2.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER PRODUCT NAME", "FILL IN THE PRODUCT NAME", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                textBox2.Text = Microsoft.VisualBasic.Interaction.InputBox("PLEASE ENTER PRODUCT NAME:", "PRODUCT NAME REQUIRED");

                if (textBox2.Text.Trim() == "")
                {
                    textBox2.Focus();
                    return;
                }
            }

            // CHECK IF PRODUCT NAME IS CORRECT
            if (!textBox2.Text.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT NAME OF THE PRODUCT", "INVALID NAME ENTERED", MessageBoxButtons.OK, MessageBoxIcon.Error);

                textBox2.Text = Microsoft.VisualBasic.Interaction.InputBox("PLEASE ENTER A VALID PRODUCT NAME:", "INVALID PRODUCT NAME");

                if (string.IsNullOrWhiteSpace(textBox2.Text) || !textBox2.Text.All(c => char.IsLetter(c) || c == ' '))
                {
                    MessageBox.Show("INVALID PRODUCT NAME!", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    textBox2.Focus();
                    return;
                }
            }

            //category
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT THE PRODUCT CATEGORY", "CATEGORY IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            //BUYING PRICE
            if (textBox3.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER PRODUCT BUYING PRICE", "FILL IN THE PRODUCT PRICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }
            if (!textBox3.Text.All(char.IsDigit))
            {
                MessageBox.Show("PLEASE ENTER CORRECT AMOUNT", "INVALID PRODUCT BUYING PRICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }

            //SELLING PRICE
            if (textBox4.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER PRODUCT SELLING PRICE", "FILL IN THE PRODUCT PRICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }
            if (!textBox4.Text.All(char.IsDigit))
            {
                MessageBox.Show("PLEASE ENTER CORRECT AMOUNT", "INVALID PRODUCT SELLING PRICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            //QUANTITY
            /*FOR QUANTITY I HAVE SET MIN NUMBER TO 1 , SO NO NEED FOR VALIDATION*/

            try
            {
                PRODUCT products = new PRODUCT();


                products.ProductName = textBox2.Text;
                products.Category = comboBox1.Text;
                products.BuyingPrice = Convert.ToDouble(textBox3.Text);
                products.SellingPrice = Convert.ToDouble(textBox4.Text);
                products.Quantity = Convert.ToInt32(numericUpDown1.Value);

                using (AppDbContext dbContext = new AppDbContext())
                {
                    dbContext.Products.Add(products);

                    dbContext.SaveChanges();

                    CountingProducts();

                    dataGridView1.DataSource = dbContext.Products.ToList();
                }

                MessageBox.Show("PRODUCT" + " " + textBox2.Text + " HAS BEEN ADDED SUCCESSFULLY!", "ADDED", MessageBoxButtons.OK, MessageBoxIcon.Information);

                //CLEARING COMTROLS
                textBox2.Text = "";
                textBox3.Clear();
                textBox4.Text = "";
                textBox5.Clear();
                comboBox1.SelectedIndex = -1;
                numericUpDown1.Value = 1;

                //SET CURSOR BACK TO CONTROL
                textBox2.Focus();


            }
            catch (FormatException)
            {
                MessageBox.Show("MAKE SURE YOU HAVE ENTERED THE CORRECT BUYING PRICE / SELLING PRICE / QUANTITY", " AN ERROR HAS OCCURED", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception IB)
            {
                MessageBox.Show(IB.Message);
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //TO ADD INFORMATION OR DATA BCK TO THEIR RESPECTIVE CONTROLS

            if (e.RowIndex >= 0)
            {
                textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["ProductName"].Value?.ToString() ?? "";
                comboBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["Category"].Value?.ToString() ?? "";
                textBox3.Text = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells["BuyingPrice"].Value);
                textBox4.Text = Convert.ToString(dataGridView1.Rows[e.RowIndex].Cells["SellingPrice"].Value);
                numericUpDown1.Value = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["Quantity"].Value);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //HERE YOU CAN UPDATE  THE PRODUCT DETAILS 

            //CHECK IF PRODUCT WAS SELECTED
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("PLEASE SELECT A PRODUCT TO UPDATE", "NO PRODUCT SELECTED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            /*VALIDATION OF INPUTS*/
            //product name
            if (textBox2.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE SELECT A PRODUCT TO UPDATE", "FILL IN THE PRODUCT NAME", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return;
            }
            if (!textBox2.Text.All(c => char.IsLetter(c) || c == ' '))
            {
                MessageBox.Show("PLEASE ENTER CORRECT NAME OF THE PRODUCT", "INVALID NAME ENTERED", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus();
                return;
            }

            //category
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("PLEASE SELECT THE PRODUCT CATEGORY", "CATEGORY IS REQUIRED", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.DroppedDown = true;
                return;
            }

            //BUYING PRICE
            if (textBox3.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER PRODUCT BUYING PRICE", "FILL IN THE PRODUCT PRICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }
            if (!textBox3.Text.All(char.IsDigit))
            {
                MessageBox.Show("PLEASE ENTER CORRECT AMOUNT", "INVALID PRODUCT BUYING PRICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return;
            }

            //SELLING PRICE
            if (textBox4.Text.Trim() == "")
            {
                MessageBox.Show("PLEASE ENTER PRODUCT SELLING PRICE", "FILL IN THE PRODUCT PRICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }
            if (!textBox4.Text.All(char.IsDigit))
            {
                MessageBox.Show("PLEASE ENTER CORRECT AMOUNT", "INVALID PRODUCT SELLING PRICE", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            //QUANTITY
            /*FOR QUANTITY I HAVE SET MIN NUMBER TO 1 , SO NO NEED FOR VALIDATION*/

            try
            {
                using (AppDbContext db = new AppDbContext())
                {
                    PRODUCT? PRODUCTS = db.Products.FirstOrDefault(V => V.ProductName == textBox2.Text);

                    if (PRODUCTS == null)
                    {
                        MessageBox.Show("SELECT A PRODUCT TO UPDATE!");
                        return;
                    }

                    PRODUCTS.ProductName = textBox2.Text;
                    PRODUCTS.Category = comboBox1.Text;
                    PRODUCTS.BuyingPrice = Convert.ToDouble(textBox3.Text);
                    PRODUCTS.SellingPrice = Convert.ToDouble(textBox4.Text);
                    PRODUCTS.Quantity = Convert.ToInt32(numericUpDown1.Value);

                    db.SaveChanges();

                }

                LoadProduct();

                MessageBox.Show("THE PRODUCT HAS BEEN UPDATED SUCCESSFULLY!", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox3.Clear();
                textBox2.Text = "";
                textBox4.Clear();
                numericUpDown1.Value = 1;
                comboBox1.SelectedIndex = -1;

            }
            catch (FormatException)
            {

                MessageBox.Show("MAKE SURE YOU HAVE ENTERED THE CORRECT BUYING PRICE / SELLING PRICE / QUANTITY", " AN ERROR HAS OCCURED", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception IB)
            {
                MessageBox.Show(IB.Message);
            }


        }

        private void button3_Click(object sender, EventArgs e)
        {
            //CHECKING IF THE PRODUCT HAS BEEN SELECTED
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("SELECT A PRODUCT TO REMOVE( DELETE )", "REMOVING OF PRODUCT ISN'T QUARANTEE", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            //ASK FOR COMFIRMATION
            DialogResult REMOVING = MessageBox.Show("DO YOU WANT TO DELETE PRODUCT?", "ARE YOU SURE?", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);

            if (REMOVING == DialogResult.Cancel)
            {
                return;
            }

            try
            {
                using (AppDbContext db = new AppDbContext())
                {
                    PRODUCT? PRODUCTS = db.Products.FirstOrDefault(V => V.ProductName == textBox2.Text);

                    if (PRODUCTS == null)
                    {
                        MessageBox.Show("SELECT A PRODUCT TO DELETE!");
                        return;
                    }

                    PRODUCTS.ProductName = textBox2.Text;
                    PRODUCTS.Category = comboBox1.Text;
                    PRODUCTS.BuyingPrice = Convert.ToDouble(textBox3.Text);
                    PRODUCTS.SellingPrice = Convert.ToDouble(textBox4.Text);
                    PRODUCTS.Quantity = Convert.ToInt32(numericUpDown1.Value);

                    db.Products.Remove(PRODUCTS);

                    db.SaveChanges();

                    CountingProducts();

                }

                LoadProduct();

                MessageBox.Show("THE PRODUCT HAS BEEN DELETE SUCCESSFULLY!", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);

                textBox3.Clear();
                textBox2.Text = "";
                textBox4.Clear();
                numericUpDown1.Value = 1;
                comboBox1.SelectedIndex = -1;




            }
            catch (Exception ib)
            {
                MessageBox.Show(ib.Message);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //CHECK IF PRODUCT NAME WAS ENTERED
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("PLEASE ENTER PRODUCT NAME TO SEARCH",
                    "SEARCH PRODUCT", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                textBox5.Focus();
                return;
            }

            using (AppDbContext ctx = new AppDbContext())
            {
                string searchName = textBox5.Text.Trim();

                var results = ctx.Products
                    .Where(p => p.ProductName.Contains(searchName))
                    .ToList();

                dataGridView1.DataSource = null;

                if (results.Count == 0)
                {
                    MessageBox.Show("PRODUCT NOT FOUND!",
                        "SEARCH", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dataGridView1.DataSource = results;
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            SalesForm frm = new SalesForm();
            frm.ShowDialog();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            SalesDetailsForm form = new SalesDetailsForm();
            form.ShowDialog();
        }
        //THE END!
    }
}
