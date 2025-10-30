namespace postgr2
{
    partial class Sets
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Text = "Название";
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label1.AutoSize = true;
            // 
            // label2
            // 
            this.label2.Text = "Общая стоимость";
            this.label2.Location = new System.Drawing.Point(12, 45);
            this.label2.AutoSize = true;
            // 
            // label3
            // 
            this.label3.Text = "InvestorID";
            this.label3.Location = new System.Drawing.Point(12, 75);
            this.label3.AutoSize = true;
            // 
            // label4
            // 
            this.label4.Text = "FoundID";
            this.label4.Location = new System.Drawing.Point(12, 105);
            this.label4.AutoSize = true;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(150, 12);
            this.textBox1.Size = new System.Drawing.Size(180, 22);
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(150, 42);
            this.textBox2.Size = new System.Drawing.Size(180, 22);
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(150, 72);
            this.textBox3.Size = new System.Drawing.Size(180, 22);
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(150, 102);
            this.textBox4.Size = new System.Drawing.Size(180, 22);
            // 
            // button1
            // 
            this.button1.Text = "ОК";
            this.button1.Location = new System.Drawing.Point(30, 150);
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Text = "Отмена";
            this.button2.Location = new System.Drawing.Point(200, 150);
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // Sets
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 200);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Name = "Sets";
            this.Text = "Портфель";
            this.Load += new System.EventHandler(this.Sets_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
