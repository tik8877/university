using System;
using System.Windows.Forms;

namespace postgr2
{
    public partial class Specs : Form
    {

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private DateTimePicker dateTimePicker1;
        private Button button1;
        private Button button2;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;



        private void InitializeComponent()
        {
            this.textBox1 = new TextBox();
            this.textBox2 = new TextBox();
            this.textBox3 = new TextBox();
            this.textBox4 = new TextBox();
            this.dateTimePicker1 = new DateTimePicker();
            this.button1 = new Button();
            this.button2 = new Button();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.label4 = new Label();
            this.label5 = new Label();
            this.SuspendLayout();

            // Labels
            this.label1.Text = "Фамилия";
            this.label1.Location = new System.Drawing.Point(12, 15);
            this.label2.Text = "Имя";
            this.label2.Location = new System.Drawing.Point(12, 45);
            this.label3.Text = "Email";
            this.label3.Location = new System.Drawing.Point(12, 75);
            this.label4.Text = "Телефон";
            this.label4.Location = new System.Drawing.Point(12, 105);
            this.label5.Text = "Дата регистрации";
            this.label5.Location = new System.Drawing.Point(12, 135);

            // TextBoxes
            this.textBox1.Location = new System.Drawing.Point(150, 12);
            this.textBox2.Location = new System.Drawing.Point(150, 42);
            this.textBox3.Location = new System.Drawing.Point(150, 72);
            this.textBox4.Location = new System.Drawing.Point(150, 102);
            this.dateTimePicker1.Location = new System.Drawing.Point(150, 132);
            this.dateTimePicker1.Format = DateTimePickerFormat.Short;

            // Buttons
            this.button1.Text = "ОК";
            this.button1.Location = new System.Drawing.Point(30, 180);
            this.button1.Click += new EventHandler(this.button1_Click);

            this.button2.Text = "Отмена";
            this.button2.Location = new System.Drawing.Point(200, 180);
            this.button2.Click += new EventHandler(this.button2_Click);

            // Specs
            this.ClientSize = new System.Drawing.Size(360, 230);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Name = "Specs";
            this.Text = "Инвестор";
            this.Load += new EventHandler(this.Specs_Load);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}