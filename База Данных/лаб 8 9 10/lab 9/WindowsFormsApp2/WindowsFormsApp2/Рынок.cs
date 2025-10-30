using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace postgr2
{
    public partial class MarketForm : Form
    {
        public CRUD parent;
        public bool empty_start = true;

        public string Aid = "";
        public string AassetId = "";
        public string Aname = "";
        public string Atype = "";
        public string Acountry = "";
        public string Acurrency = "";

        public MarketForm()
        {
            InitializeComponent();
        }

        private void MarketForm_Load(object sender, EventArgs e)
        {
            textBox1.Text = AassetId;
            textBox2.Text = Aname;
            textBox3.Text = Atype;
            textBox4.Text = Acountry;
            textBox5.Text = Acurrency;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string assetId = textBox1.Text;
            string name = textBox2.Text;
            string type = textBox3.Text;
            string country = textBox4.Text;
            string currency = textBox5.Text;

            if (assetId == "" || name == "" || type == "" || country == "" || currency == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (empty_start)
            {
                parent.tcom = $"INSERT INTO \"Рынок\" VALUES (DEFAULT, {assetId}, '{name}', '{type}', '{country}', '{currency}')";
            }
            else
            {
                parent.tcom = $"UPDATE \"Рынок\" SET \"AssetID\" = {assetId}, \"Название\" = '{name}', " +
                    $"\"Тип\" = '{type}', \"Страна\" = '{country}', \"Волюта\" = '{currency}' " +
                    $"WHERE \"MarketID\" = {Aid}";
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