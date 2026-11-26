namespace SalesInventoryManagement
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            numericUpDown1 = new NumericUpDown();
            comboBox1 = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            dataGridView1 = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            textBox5 = new TextBox();
            button5 = new Button();
            button6 = new Button();
            label4 = new Label();
            label5 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Blue;
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Consolas", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, -3);
            label1.Name = "label1";
            label1.Size = new Size(1015, 58);
            label1.TabIndex = 0;
            label1.Text = "Inventory Management System\r\nProduct Management Screen";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 11.25F);
            textBox1.Location = new Point(11, 139);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Product Code";
            textBox1.Size = new Size(154, 27);
            textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 11.25F);
            textBox2.Location = new Point(11, 194);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Product Name";
            textBox2.Size = new Size(154, 27);
            textBox2.TabIndex = 2;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 11.25F);
            textBox3.Location = new Point(11, 298);
            textBox3.Name = "textBox3";
            textBox3.PlaceholderText = "Buying Price";
            textBox3.Size = new Size(154, 27);
            textBox3.TabIndex = 3;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 11.25F);
            textBox4.Location = new Point(11, 345);
            textBox4.Name = "textBox4";
            textBox4.PlaceholderText = "Selling Price";
            textBox4.Size = new Size(154, 27);
            textBox4.TabIndex = 4;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Font = new Font("Segoe UI", 11.25F);
            numericUpDown1.Location = new Point(11, 403);
            numericUpDown1.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(153, 27);
            numericUpDown1.TabIndex = 5;
            numericUpDown1.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // comboBox1
            // 
            comboBox1.Font = new Font("Segoe UI", 11.25F);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(11, 255);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(154, 28);
            comboBox1.TabIndex = 6;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F);
            label2.Location = new Point(11, 380);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 7;
            label2.Text = "QUANTITY:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F);
            label3.Location = new Point(11, 232);
            label3.Name = "label3";
            label3.Size = new Size(84, 20);
            label3.TabIndex = 8;
            label3.Text = "CATEGORY:";
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.FromArgb(64, 64, 64);
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(187, 122);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(818, 299);
            dataGridView1.TabIndex = 9;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // button1
            // 
            button1.BackColor = Color.Blue;
            button1.Font = new Font("Segoe UI", 11.25F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(11, 479);
            button1.Name = "button1";
            button1.Size = new Size(118, 40);
            button1.TabIndex = 10;
            button1.Text = "Add Product";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Blue;
            button2.Font = new Font("Segoe UI", 11.25F);
            button2.ForeColor = Color.White;
            button2.Location = new Point(149, 479);
            button2.Name = "button2";
            button2.Size = new Size(116, 40);
            button2.TabIndex = 11;
            button2.Text = "Edit Product";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Blue;
            button3.Font = new Font("Segoe UI", 11.25F);
            button3.ForeColor = Color.White;
            button3.Location = new Point(281, 479);
            button3.Name = "button3";
            button3.Size = new Size(138, 40);
            button3.TabIndex = 12;
            button3.Text = "Remove Product";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.Blue;
            button4.Font = new Font("Segoe UI", 11.25F);
            button4.ForeColor = Color.White;
            button4.Location = new Point(852, 79);
            button4.Name = "button4";
            button4.Size = new Size(137, 30);
            button4.TabIndex = 13;
            button4.Text = "Search Product";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI", 11.25F);
            textBox5.Location = new Point(676, 79);
            textBox5.Name = "textBox5";
            textBox5.PlaceholderText = "Search";
            textBox5.Size = new Size(154, 27);
            textBox5.TabIndex = 14;
            // 
            // button5
            // 
            button5.BackColor = Color.Blue;
            button5.Font = new Font("Segoe UI", 11.25F);
            button5.ForeColor = Color.White;
            button5.Location = new Point(829, 479);
            button5.Name = "button5";
            button5.Size = new Size(176, 40);
            button5.TabIndex = 15;
            button5.Text = "Manage Product Sales";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.Blue;
            button6.Font = new Font("Segoe UI", 11.25F);
            button6.ForeColor = Color.White;
            button6.Location = new Point(829, 427);
            button6.Name = "button6";
            button6.Size = new Size(176, 40);
            button6.TabIndex = 16;
            button6.Text = "View Sales Details";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F);
            label4.Location = new Point(187, 447);
            label4.Name = "label4";
            label4.Size = new Size(217, 20);
            label4.TabIndex = 17;
            label4.Text = "TOTAL NUMBER OF PRODUCTS:";
            // 
            // label5
            // 
            label5.BorderStyle = BorderStyle.Fixed3D;
            label5.Font = new Font("Segoe UI", 11.25F);
            label5.Location = new Point(410, 427);
            label5.Name = "label5";
            label5.Size = new Size(136, 40);
            label5.TabIndex = 18;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1017, 531);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(textBox5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(numericUpDown1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "Form1";
            Text = " ";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private NumericUpDown numericUpDown1;
        private ComboBox comboBox1;
        private Label label2;
        private Label label3;
        private DataGridView dataGridView1;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private TextBox textBox5;
        private Button button5;
        private Button button6;
        private Label label4;
        private Label label5;
    }
}
