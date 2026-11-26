namespace SalesInventoryManagement
{
    partial class SalesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            textBox2 = new TextBox();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            dateTimePicker1 = new DateTimePicker();
            textBox1 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label5 = new Label();
            label6 = new Label();
            button5 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(0, 0, 192);
            label1.BorderStyle = BorderStyle.FixedSingle;
            label1.Font = new Font("Consolas", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(-5, 2);
            label1.Name = "label1";
            label1.Size = new Size(1044, 59);
            label1.TabIndex = 0;
            label1.Text = "\U0001f6d2      Sales Management System";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.FromArgb(0, 0, 192);
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Font = new Font("Consolas", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.White;
            label2.Location = new Point(-5, 237);
            label2.Name = "label2";
            label2.Size = new Size(1044, 59);
            label2.TabIndex = 1;
            label2.Text = "Sales Records";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dataGridView1
            // 
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 299);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1027, 197);
            dataGridView1.TabIndex = 2;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(button4);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(dateTimePicker1);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(12, 64);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1027, 170);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sales Details";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI Historic", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.Location = new Point(901, 137);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Search Sale ID";
            textBox2.Size = new Size(114, 29);
            textBox2.TabIndex = 8;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // button4
            // 
            button4.BackColor = Color.Blue;
            button4.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(915, 33);
            button4.Name = "button4";
            button4.Size = new Size(100, 98);
            button4.TabIndex = 7;
            button4.Text = "🔍\r\n\r\nSearch Sale";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.Blue;
            button3.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(814, 34);
            button3.Name = "button3";
            button3.Size = new Size(85, 98);
            button3.TabIndex = 6;
            button3.Text = "🚮\r\n\r\nDelete Sale";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.Blue;
            button2.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(709, 34);
            button2.Name = "button2";
            button2.Size = new Size(85, 97);
            button2.TabIndex = 5;
            button2.Text = "📝\r\n\r\nUpdate Sale";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.Blue;
            button1.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(607, 34);
            button1.Name = "button1";
            button1.Size = new Size(89, 97);
            button1.TabIndex = 4;
            button1.Text = "➕\r\n\r\nAdd Sale";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold);
            dateTimePicker1.Location = new Point(6, 97);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(355, 33);
            dateTimePicker1.TabIndex = 3;
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold);
            textBox1.Location = new Point(421, 97);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Enter Amount..";
            textBox1.Size = new Size(156, 33);
            textBox1.TabIndex = 2;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold);
            label4.Location = new Point(421, 69);
            label4.Name = "label4";
            label4.Size = new Size(138, 25);
            label4.TabIndex = 1;
            label4.Text = "Total Amount";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold);
            label3.Location = new Point(6, 69);
            label3.Name = "label3";
            label3.Size = new Size(100, 25);
            label3.TabIndex = 0;
            label3.Text = "Sale Date";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold);
            label5.Location = new Point(12, 499);
            label5.Name = "label5";
            label5.Size = new Size(227, 25);
            label5.TabIndex = 9;
            label5.Text = "Total Number Of Sales:";
            // 
            // label6
            // 
            label6.BorderStyle = BorderStyle.Fixed3D;
            label6.Font = new Font("Segoe UI Historic", 14.25F, FontStyle.Bold);
            label6.Location = new Point(245, 499);
            label6.Name = "label6";
            label6.Size = new Size(419, 25);
            label6.TabIndex = 10;
            // 
            // button5
            // 
            button5.BackColor = Color.Blue;
            button5.Font = new Font("Segoe UI Historic", 12F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(903, 502);
            button5.Name = "button5";
            button5.Size = new Size(136, 54);
            button5.TabIndex = 9;
            button5.Text = "&BACK";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // SalesForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1039, 557);
            Controls.Add(button5);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "SalesForm";
            Text = "SalesForm";
            Load += SalesForm_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Button button3;
        private Button button2;
        private Button button1;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox1;
        private Label label4;
        private Label label3;
        private TextBox textBox2;
        private Button button4;
        private Label label5;
        private Label label6;
        private Button button5;
    }
}