using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace postgr2
{
    public partial class CompanyForm : Form
    {
        public CRUD parent;
        public bool empty_start = true;

        public string Aid = "";
        public string Aname = "";
        public string Acountry = "";
        public string Asector = "";
        public string AupdateDate = "";

        public CompanyForm()
        {
            InitializeComponent();
        }

        private void CompanyForm_Load(object sender, EventArgs e)
        {
            textBox1.Text = Aname;
            textBox2.Text = Acountry;
            textBox3.Text = Asector;
            textBox4.Text = AupdateDate;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string country = textBox2.Text;
            string sector = textBox3.Text;
            string updateDate = textBox4.Text;

            if (name == "" || country == "" || sector == "" || updateDate == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (empty_start)
            {
                parent.tcom = $"INSERT INTO \"Компания\" VALUES (DEFAULT, '{name}', '{country}', '{sector}', '{updateDate}')";
            }
            else
            {
                parent.tcom = $"UPDATE \"Компания\" SET \"Название\" = '{name}', \"Страна\" = '{country}', " +
                    $"\"Отрасль\" = '{sector}', \"Дата обновления\" = '{updateDate}' " +
                    $"WHERE \"КомпанияID\" = {Aid}";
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