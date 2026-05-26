namespace Demo_exam
{
    partial class Product_Form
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.fio_textBox = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.productList = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.authButton = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.authButton);
            this.panel1.Controls.Add(this.fio_textBox);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.productList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 129);
            this.panel1.TabIndex = 0;
            // 
            // fio_textBox
            // 
            this.fio_textBox.Location = new System.Drawing.Point(639, 15);
            this.fio_textBox.Name = "fio_textBox";
            this.fio_textBox.ReadOnly = true;
            this.fio_textBox.Size = new System.Drawing.Size(126, 20);
            this.fio_textBox.TabIndex = 2;
            this.fio_textBox.TextChanged += new System.EventHandler(this.role_textBox_TextChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Demo_exam.Properties.Resources.Icon;
            this.pictureBox1.Location = new System.Drawing.Point(256, 22);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(63, 54);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // productList
            // 
            this.productList.AutoSize = true;
            this.productList.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.productList.Location = new System.Drawing.Point(25, 47);
            this.productList.Name = "productList";
            this.productList.Size = new System.Drawing.Size(203, 29);
            this.productList.TabIndex = 0;
            this.productList.Text = "Список товаров ";
            this.productList.Click += new System.EventHandler(this.label1_Click);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 135);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(800, 315);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // authButton
            // 
            this.authButton.Location = new System.Drawing.Point(30, 12);
            this.authButton.Name = "authButton";
            this.authButton.Size = new System.Drawing.Size(154, 23);
            this.authButton.TabIndex = 3;
            this.authButton.Text = "<- Окно авторизации";
            this.authButton.UseVisualStyleBackColor = true;
            this.authButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // Product_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Name = "Product_Form";
            this.Text = "Product_Form";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label productList;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.TextBox fio_textBox;
        private System.Windows.Forms.Button authButton;
    }
}