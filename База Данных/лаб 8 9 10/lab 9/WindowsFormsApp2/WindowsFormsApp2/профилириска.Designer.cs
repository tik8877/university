namespace postgr2
{
    partial class RiskProfileForm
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
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // textBox1 (Уровень Риска)
            this.textBox1.Location = new System.Drawing.Point(170, 12);
            this.textBox1.Size = new System.Drawing.Size(200, 22);

            // textBox2 (Описание)
            this.textBox2.Location = new System.Drawing.Point(170, 42);
            this.textBox2.Size = new System.Drawing.Size(200, 22);
            this.textBox2.Multiline = true;
            this.textBox2.Height = 60;

            // dateTimePicker1 (Дата обновления)
            this.dateTimePicker1.Location = new System.Drawing.Point(170, 110);
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 22);

            // label1 (Уровень Риска)
            this.label1.Text = "Уровень Риска";
            this.label1.Location = new System.Drawing.Point(12, 15);

            // label2 (Описание)
            this.label2.Text = "Описание";
            this.label2.Location = new System.Drawing.Point(12, 45);

            // label3 (Дата обновления)
            this.label3.Text = "Дата обновления";
            this.label3.Location = new System.Drawing.Point(12, 115);

            // button1 (OK)
            this.button1.Text = "OK";
            this.button1.Location = new System.Drawing.Point(40, 150);
            this.button1.Click += new System.EventHandler(this.button1_Click);

            // button2 (Отмена)
            this.button2.Text = "Отмена";
            this.button2.Location = new System.Drawing.Point(200, 150);
            this.button2.Click += new System.EventHandler(this.button2_Click);

            // RiskProfileForm
            this.ClientSize = new System.Drawing.Size(400, 190);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Name = "RiskProfileForm";
            this.Text = "Риск-Профиль";
            this.Load += new System.EventHandler(this.RiskProfileForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
    }
}