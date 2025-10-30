
using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace postgr2
{
    public partial class Sets : Form
    {
        public CRUD parent;
        public bool empty_start = true;

        public string Aid = "";
        public string Aname = "";
        public string Acost = "";
        public string Ainv = "";
        public string Afound = "";

        public Sets()
        {
            InitializeComponent();
        }

        private void Sets_Load(object sender, EventArgs e)
        {
            textBox1.Text = Aname;
            textBox2.Text = Acost;
            textBox3.Text = Ainv;
            textBox4.Text = Afound;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            string cost = textBox2.Text;
            string inv = textBox3.Text;
            string found = textBox4.Text;

            if (name == "" || cost == "" || inv == "" || found == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (empty_start)
            {
                parent.tcom = $"INSERT INTO \"Портфель\" VALUES (DEFAULT, {inv}, {found}, '{name}', '{cost}')";
            }
            else
            {
                parent.tcom = $"UPDATE \"Портфель\" SET \"Название\" = '{name}', \"Общая стоимость\" = '{cost}', \"InvestorID\" = {inv}, \"FoundID\" = {found} WHERE \"ПортфельID\" = {Aid}";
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