using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace postgr2
{
    public partial class TransactionsForm : Form
    {
        public CRUD parent;
        public bool empty_start = true;

        public string Aid = "";
        public string AportfolioId = "";
        public string AtransactionType = "";
        public string AupdateDate = "";
        public string AunitPrice = "";
        public string AtransactionDate = "";

        public TransactionsForm()
        {
            InitializeComponent();
        }

        private void TransactionsForm_Load(object sender, EventArgs e)
        {
            textBox1.Text = AportfolioId;
            textBox2.Text = AtransactionType;
            textBox3.Text = AunitPrice;
            dateTimePicker1.Text = AupdateDate;
            dateTimePicker2.Text = AtransactionDate;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string portfolioId = textBox1.Text;
            string transactionType = textBox2.Text;
            string unitPrice = textBox3.Text;
            string updateDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string transactionDate = dateTimePicker2.Value.ToString("yyyy-MM-dd");

            if (portfolioId == "" || transactionType == "" || unitPrice == "" || updateDate == "" || transactionDate == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (empty_start)
            {
                parent.tcom = $"INSERT INTO \"Транзакции\" VALUES (DEFAULT, {portfolioId}, '{transactionType}', " +
                    $"'{updateDate}', '{unitPrice}', '{transactionDate}')";
            }
            else
            {
                parent.tcom = $"UPDATE \"Транзакции\" SET \"ПортфельID\" = {portfolioId}, " +
                    $"\"Тип-Транзакции\" = '{transactionType}', \"Дата обновления\" = '{updateDate}', " +
                    $"\"ЦенаЗаЕдиницу\" = '{unitPrice}', \"Дата транзакции\" = '{transactionDate}' " +
                    $"WHERE \"TransactionID\" = {Aid}";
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
