using System;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace postgr2
{
    public partial class RiskProfileForm : Form
    {
        public CRUD parent;
        public bool empty_start = true;

        public string Aid = "";
        public string AriskLevel = "";
        public string Adescription = "";
        public string AupdateDate = "";

        public RiskProfileForm()
        {
            InitializeComponent();
        }

        private void RiskProfileForm_Load(object sender, EventArgs e)
        {
            textBox1.Text = AriskLevel;
            textBox2.Text = Adescription;
            dateTimePicker1.Text = AupdateDate;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string riskLevel = textBox1.Text;
            string description = textBox2.Text;
            string updateDate = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            if (riskLevel == "" || description == "" || updateDate == "")
            {
                MessageBox.Show("Заполните все поля.");
                return;
            }

            if (empty_start)
            {
                parent.tcom = $"INSERT INTO \"Риск-Профиль\" VALUES (DEFAULT, '{riskLevel}', '{description}', '{updateDate}')";
            }
            else
            {
                parent.tcom = $"UPDATE \"Риск-Профиль\" SET \"Уровень Риска\" = '{riskLevel}', " +
                    $"\"Описание\" = '{description}', \"Дата обновления\" = '{updateDate}' " +
                    $"WHERE \"RiskProfillID(PK)\" = {Aid}";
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