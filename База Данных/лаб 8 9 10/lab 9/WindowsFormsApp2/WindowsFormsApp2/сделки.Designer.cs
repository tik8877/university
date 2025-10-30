namespace postgr2
{
    partial class TransactionsForm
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // textBox1 (ПортфельID)
            this.textBox1.Location = new System.Drawing.Point(170, 12);
            this.textBox1.Size = new System.Drawing.Size(200, 22);

            // textBox2 (Тип-Транзакции)
            this.textBox2.Location = new System.Drawing.Point(170, 42);
            this.textBox2.Size = new System.Drawing.Size(200, 22);

            // textBox3 (ЦенаЗаЕдиницу)
            this.textBox3.Location = new System.Drawing.Point(170, 72);
            this.textBox3.Size = new System.Drawing.Size(200, 22);

            // dateTimePicker1 (Дата обновления)
            this.dateTimePicker1.Location = new System.Drawing.Point(170, 102);
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);

            // dateTimePicker2 (Дата транзакции)
            this.dateTimePicker2.Location = new System.Drawing.Point(170, 132);
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 22);

            // label1 (ПортфельID)
            this.label1.Text = "Портфель ID";
            this.label1.Location = new System.Drawing.Point(12, 15);

            // label2 (Тип-Транзакции)
            this.label2.Text = "Тип Транзакции";
            this.label2.Location = new System.Drawing.Point(12, 45);

            // label3 (ЦенаЗаЕдиницу)
            this.label3.Text = "Цена за единицу";
            this.label3.Location = new System.Drawing.Point(12, 75);

            // label4 (Дата обновления)
            this.label4.Text = "Дата обновления";
            this.label4.Location = new System.Drawing.Point(12, 105);

            // label5 (Дата транзакции)
            this.label5.Text = "Дата транзакции";
            this.label5.Location = new System.Drawing.Point(12, 135);

            // button1 (OK)
            this.button1.Text = "OK";
            this.button1.Location = new System.Drawing.Point(40, 170);
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // button2 (Отмена)
            this.button2.Text = "Отмена";
            this.button2.Location = new System.Drawing.Point(200, 170);
            this.button2.Click += new System.EventHandler(this.button2_Click);

            // TransactionsForm
            this.ClientSize = new System.Drawing.Size(400, 210);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dateTimePicker2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Name = "TransactionsForm";
            this.Text = "Транзакции";
            this.Load += new System.EventHandler(this.TransactionsForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}