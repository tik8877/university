using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace postgr2
{
    public partial class AssetForm : Form
    {
        public CRUD parent;
        public bool empty_start = true;

        public string Aid = "";
        public string AcompanyId = "";
        public string AtransactionId = "";
        public string Atype = "";
        public string Acost = "";
        public string Aname = "";

        public AssetForm()
        {
            InitializeComponent();
        }

        private void AssetForm_Load(object sender, EventArgs e)
        {
            textBox1.Text = AcompanyId;
            textBox2.Text = AtransactionId;
            textBox3.Text = Atype;
            textBox4.Text = Acost;
            textBox5.Text = Aname;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string companyId = textBox1.Text;
            string transactionId = textBox2.Text;
            string type = textBox3.Text;
            string cost = textBox4.Text;
            string name = textBox5.Text;

            if (companyId == "" || transactionId == "" || type == "" || cost == "" || name == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (empty_start)
            {
                parent.tcom = $"INSERT INTO \"Актив\" VALUES (DEFAULT, {companyId}, {transactionId}, '{type}', '{cost}', '{name}')";
            }
            else
            {
                parent.tcom = $"UPDATE \"Актив\" SET \"КомпанияID\" = {companyId}, \"TransactionID\" = {transactionId}, " +
                    $"\"Тип\" = '{type}', \"Стоимость\" = '{cost}', \"Название\" = '{name}' " +
                    $"WHERE \"AssetID\" = {Aid}";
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