// Specs.cs — используется как форма добавления/редактирования Инвестора
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace postgr2
{
    public partial class Specs : Form
    {
        public CRUD parent;
        public bool empty_start = true;

        public string Aid = "";
        public string Alast = "";
        public string Afirst = "";
        public string Aemail = "";
        public string Aphone = "";
        public string Areg = "";

        public Specs()
        {
            InitializeComponent();
        }

        private void Specs_Load(object sender, EventArgs e)
        {
            textBox1.Text = Alast;
            textBox2.Text = Afirst;
            textBox3.Text = Aemail;
            textBox4.Text = Aphone;
            dateTimePicker1.Value = DateTime.TryParse(Areg, out DateTime dt) ? dt : DateTime.Today;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string last = textBox1.Text;
            string first = textBox2.Text;
            string email = textBox3.Text;
            string phone = textBox4.Text;
            string date = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            if (last == "" || first == "" || email == "" || phone == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (empty_start)
            {
                parent.tcom = $"INSERT INTO \"Инвестор\" VALUES (DEFAULT, '{last}', '{first}', '{email}', '{phone}', '{date}')";
            }
            else
            {
                parent.tcom = $"UPDATE \"Инвестор\" SET \"Фамилия\" = '{last}', \"Имя\" = '{first}', email = '{email}', \"Телефон\" = '{phone}', \"ДатаРегистрации\" = '{date}' WHERE \"InvestorID\" = {Aid}";
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
