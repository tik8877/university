namespace postgr2
{
    partial class Found
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.textBox1 = new System.Windows.Forms.TextBox(); // Тип
            this.textBox2 = new System.Windows.Forms.TextBox(); // Название
            this.textBox3 = new System.Windows.Forms.TextBox(); // Общий капитал
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker(); // Дата регистрации
            this.textBox4 = new System.Windows.Forms.TextBox(); // УправляющийID
            this.textBox5 = new System.Windows.Forms.TextBox(); // RiskProfillID

            this.label1 = new System.Windows.Forms.Label(); // Тип
            this.label2 = new System.Windows.Forms.Label(); // Название
            this.label3 = new System.Windows.Forms.Label(); // Капитал
            this.label4 = new System.Windows.Forms.Label(); // Дата регистрации
            this.label5 = new System.Windows.Forms.Label(); // Управляющий
            this.label6 = new System.Windows.Forms.Label(); // Риск-профиль

            this.button1 = new System.Windows.Forms.Button(); // OK
            this.button2 = new System.Windows.Forms.Button(); // Отмена

            this.SuspendLayout();

            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(170, 12);
            this.textBox1.Size = new System.Drawing.Size(200, 22);

            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(170, 42);
            this.textBox2.Size = new System.Drawing.Size(200, 22);

            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(170, 72);
            this.textBox3.Size = new System.Drawing.Size(200, 22);

            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(170, 102);
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);

            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(170, 132);
            this.textBox4.Size = new System.Drawing.Size(200, 22);

            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(170, 162);
            this.textBox5.Size = new System.Drawing.Size(200, 22);

            // 
            // label1
            // 
            this.label1.Text = "Тип";
            this.label1.Location = new System.Drawing.Point(12, 15);

            // 
            // label2
            // 
            this.label2.Text = "Название";
            this.label2.Location = new System.Drawing.Point(12, 45);

            // 
            // label3
            // 
            this.label3.Text = "Общий капитал";
            this.label3.Location = new System.Drawing.Point(12, 75);

            // 
            // label4
            // 
            this.label4.Text = "Дата регистрации";
            this.label4.Location = new System.Drawing.Point(12, 105);

            // 
            // label5
            // 
            this.label5.Text = "УправляющийID";
            this.label5.Location = new System.Drawing.Point(12, 135);

            // 
            // label6
            // 
            this.label6.Text = "RiskProfillID";
            this.label6.Location = new System.Drawing.Point(12, 165);

            // 
            // button1
            // 
            this.button1.Text = "OK";
            this.button1.Location = new System.Drawing.Point(40, 200);
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // 
            // button2
            // 
            this.button2.Text = "Отмена";
            this.button2.Location = new System.Drawing.Point(200, 200);
            this.button2.Click += new System.EventHandler(this.button2_Click);

            // 
            // Found
            // 
            this.ClientSize = new System.Drawing.Size(400, 250);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Name = "Found";
            this.Text = "Фонд";
            this.Load += new System.EventHandler(this.Found_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}
