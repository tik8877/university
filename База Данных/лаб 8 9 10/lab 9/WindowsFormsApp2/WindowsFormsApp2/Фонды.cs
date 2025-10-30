using System;
using System.Windows.Forms;

namespace postgr2
{
    public partial class Found : Form
    {
        public CRUD parent;
        public bool empty_start = true;

        public string Aid = "";
        public string Atip = "";
        public string Aname = "";
        public string Acapital = "";
        public string Adate = "";
        public string Amanager = "";
        public string Arisk = "";

        public Found()
        {
            InitializeComponent();
        }

        private void Found_Load(object sender, EventArgs e)
        {
            textBox1.Text = Atip;
            textBox2.Text = Aname;
            textBox3.Text = Acapital;
            dateTimePicker1.Text = Adate;
            textBox4.Text = Amanager;
            textBox5.Text = Arisk;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string tip = textBox1.Text;
            string name = textBox2.Text;
            string capital = textBox3.Text;
            string date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string manager = textBox4.Text;
            string risk = textBox5.Text;

            if (tip == "" || name == "" || capital == "" || manager == "" || risk == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (empty_start)
            {
                parent.tcom = $"INSERT INTO \"Фонд\" VALUES (DEFAULT, '{tip}', '{name}', '{capital}', '{date}', {manager}, {risk})";
            }
            else
            {
                parent.tcom = $"UPDATE \"Фонд\" SET \"Тип\" = '{tip}', \"Название\" = '{name}', \"Общий капитал\" = '{capital}', " +
                    $"\"дата регистрации\" = '{date}', \"УправляющийID\" = {manager}, \"RiskProfillID\" = {risk} WHERE \"FoundID\" = {Aid}";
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
