// CRUD.cs
using postgr;
using System;
using System.Windows.Forms;

namespace postgr2
{
    public partial class CRUD : Form
    {
        public bool view = false;
        public bool allow_upd = true;
        public string table = "";
        public string pk_name = "";
        public string pk_name2 = "";
        public int n = 5;

        public string tcom = "";

        public string sel_id_name = "";
        public string sel_id = "";

        private int sz = 0;
        private int pages = 0;

        public CRUD()
        {
            InitializeComponent();
        }

        private void resize()
        {
            if (table != "")
            {
                sz = (int)PG.Select_size(table);
                pages = sz / n + (sz % n == 0 ? 0 : 1);
            }
        }

        private void reload_view()
        {
            int pg = Convert.ToInt32(textBox1.Text);
            if (table != "") PG.Populate_grid(table, dataGridView1, n, pg - 1);
        }

        private void CRUD_Load(object sender, EventArgs e)
        {
            resize();
            reload_view();
            if (view)
            {
                button1.Hide();
                button2.Hide();
                button3.Hide();
            }
            if (!allow_upd) button2.Hide();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int pg = Convert.ToInt32(textBox1.Text);
            if (pg > 1) textBox1.Text = (pg - 1).ToString();
            reload_view();
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            int pg = Convert.ToInt32(textBox1.Text);
            if (pg < pages) textBox1.Text = (pg + 1).ToString();
            reload_view();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            int pg;
            try
            {
                pg = Convert.ToInt32(textBox1.Text);
                if ((pg < 1) || (pg > pages)) throw new Exception("pg");
            }
            catch (Exception)
            {
                pg = 1;
                textBox1.Text = "1";
            }
            textBox1.Text = pg.ToString();
            reload_view();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if ((table != "") && (pk_name != "") && (pk_name2 != ""))
            {
                foreach (DataGridViewRow x in dataGridView1.SelectedRows)
                    PG.Delete2(table, pk_name, (string)x.Cells[pk_name].Value,
                        pk_name2, (string)x.Cells[pk_name2].Value);
            }
            else if ((table != "") && (pk_name != ""))
            {
                foreach (DataGridViewRow x in dataGridView1.SelectedRows)
                    PG.Delete(table, pk_name, (string)x.Cells[pk_name].Value);
            }
            resize();
            reload_view();
            if (dataGridView1.Rows.Count == 0)
            {
                int pg = Convert.ToInt32(textBox1.Text);
                if (pg > 1) textBox1.Text = (pg - 1).ToString();
                reload_view();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (table == "Инвестор")
            {
                Specs s = new Specs();
                s.parent = this;
                s.empty_start = true;
                DialogResult d = s.ShowDialog();
                if (d == DialogResult.OK)
                {
                    PG.SendCU(tcom);
                    resize();
                    reload_view();
                }
            }
            else if (table == "Портфель")
            {
                Sets s = new Sets();
                s.parent = this;
                s.empty_start = true;
                DialogResult d = s.ShowDialog();
                if (d == DialogResult.OK)
                {
                    PG.SendCU(tcom);
                    resize();
                    reload_view();
                }
            }
            else if (table == "Фонд")
            {
                Found s = new Found();
                s.parent = this;
                s.empty_start = true;
                DialogResult d = s.ShowDialog();
                if (d == DialogResult.OK)
                {
                    PG.SendCU(tcom);
                    resize();
                    reload_view();
                }
            }
            else if (table == "Риск-Профиль")
            {
                RiskProfileForm s = new RiskProfileForm();
                s.parent = this;
                s.empty_start = true;
                DialogResult d = s.ShowDialog();
                if (d == DialogResult.OK)
                {
                    PG.SendCU(tcom);
                    resize();
                    reload_view();
                }
            }
            else if (table == "Транзакции")
            {
                TransactionsForm s = new TransactionsForm();
                s.parent = this;
                s.empty_start = true;
                DialogResult d = s.ShowDialog();
                if (d == DialogResult.OK)
                {
                    PG.SendCU(tcom);
                    resize();
                    reload_view();
                }
            }
            else if (table == "Актив")
            {
                AssetForm s = new AssetForm();
                s.parent = this;
                s.empty_start = true;
                DialogResult d = s.ShowDialog();
                if (d == DialogResult.OK)
                {
                    PG.SendCU(tcom);
                    resize();
                    reload_view();
                }
            }
            else if (table == "Рынок")
            {
                MarketForm s = new MarketForm();
                s.parent = this;
                s.empty_start = true;
                DialogResult d = s.ShowDialog();
                if (d == DialogResult.OK)
                {
                    PG.SendCU(tcom);
                    resize();
                    reload_view();
                }
            }
            else if (table == "Компания")
            {
                CompanyForm s = new CompanyForm();
                s.parent = this;
                s.empty_start = true;
                DialogResult d = s.ShowDialog();
                if (d == DialogResult.OK)
                {
                    PG.SendCU(tcom);
                    resize();
                    reload_view();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count != 0)
            {
                var row = dataGridView1.SelectedRows[0];

                if (table == "Инвестор")
                {
                    Specs s = new Specs();
                    s.parent = this;
                    s.empty_start = false;

                    s.Aid = row.Cells["InvestorID"].Value.ToString();
                    s.Alast = row.Cells["Фамилия"].Value.ToString();
                    s.Afirst = row.Cells["Имя"].Value.ToString();
                    s.Aemail = row.Cells["email"].Value.ToString();
                    s.Aphone = row.Cells["Телефон"].Value.ToString();
                    s.Areg = row.Cells["ДатаРегистрации"].Value.ToString();

                    DialogResult d = s.ShowDialog();
                    if (d == DialogResult.OK)
                    {
                        PG.SendCU(tcom);
                        resize();
                        reload_view();
                    }
                }
                else if (table == "Портфель")
                {
                    Sets s = new Sets();
                    s.parent = this;
                    s.empty_start = false;

                    s.Aid = row.Cells["ПортфельID"].Value.ToString();
                    s.Ainv = row.Cells["InvestorID"].Value.ToString();
                    s.Afound = row.Cells["FoundID"].Value.ToString();
                    s.Aname = row.Cells["Название"].Value.ToString();
                    s.Acost = row.Cells["Общая стоимость"].Value.ToString();

                    DialogResult d = s.ShowDialog();
                    if (d == DialogResult.OK)
                    {
                        PG.SendCU(tcom);
                        resize();
                        reload_view();
                    }
                }
                else if (table == "Фонд")
                {
                    Found s = new Found();
                    s.parent = this;
                    s.empty_start = false;

                    s.Aid = row.Cells["FoundID"].Value.ToString();
                    s.Atip = row.Cells["Тип"].Value.ToString();
                    s.Aname = row.Cells["Название"].Value.ToString();
                    s.Acapital = row.Cells["Общий капитал"].Value.ToString();
                    s.Adate = row.Cells["дата регистрации"].Value.ToString();
                    s.Amanager = row.Cells["УправляющийID"].Value.ToString();
                    s.Arisk = row.Cells["RiskProfillID"].Value.ToString();

                    DialogResult d = s.ShowDialog();
                    if (d == DialogResult.OK)
                    {
                        PG.SendCU(tcom);
                        resize();
                        reload_view();
                    }
                }
                else if (table == "Риск-Профиль")
                {
                    RiskProfileForm s = new RiskProfileForm();
                    s.parent = this;
                    s.empty_start = false;

                    s.Aid = row.Cells["RiskProfillID(PK)"].Value.ToString();
                    s.AriskLevel = row.Cells["Уровень Риска"].Value.ToString();
                    s.Adescription = row.Cells["Описание"].Value.ToString();
                    s.AupdateDate = row.Cells["Дата обновления"].Value.ToString();

                    DialogResult d = s.ShowDialog();
                    if (d == DialogResult.OK)
                    {
                        PG.SendCU(tcom);
                        resize();
                        reload_view();
                    }
                }
                else if (table == "Транзакции")
                {
                    TransactionsForm s = new TransactionsForm();
                    s.parent = this;
                    s.empty_start = false;

                    s.Aid = row.Cells["TransactionID"].Value.ToString();
                    s.AportfolioId = row.Cells["ПортфельID"].Value.ToString();
                    s.AtransactionType = row.Cells["Тип-Транзакции"].Value.ToString();
                    s.AupdateDate = row.Cells["Дата обновления"].Value.ToString();
                    s.AunitPrice = row.Cells["ЦенаЗаЕдиницу"].Value.ToString();
                    s.AtransactionDate = row.Cells["Дата транзакции"].Value.ToString();

                    DialogResult d = s.ShowDialog();
                    if (d == DialogResult.OK)
                    {
                        PG.SendCU(tcom);
                        resize();
                        reload_view();
                    }
                }
                else if (table == "Актив")
                {
                    AssetForm s = new AssetForm();
                    s.parent = this;
                    s.empty_start = false;

                    s.Aid = row.Cells["AssetID"].Value.ToString();
                    s.AcompanyId = row.Cells["КомпанияID"].Value.ToString();
                    s.AtransactionId = row.Cells["TransactionID"].Value.ToString();
                    s.Atype = row.Cells["Тип"].Value.ToString();
                    s.Acost = row.Cells["Стоимость"].Value.ToString();
                    s.Aname = row.Cells["Название"].Value.ToString();

                    DialogResult d = s.ShowDialog();
                    if (d == DialogResult.OK)
                    {
                        PG.SendCU(tcom);
                        resize();
                        reload_view();
                    }
                }
                else if (table == "Рынок")
                {
                    MarketForm s = new MarketForm();
                    s.parent = this;
                    s.empty_start = false;

                    s.Aid = row.Cells["MarketID"].Value.ToString();
                    s.AassetId = row.Cells["AssetID"].Value.ToString();
                    s.Aname = row.Cells["Название"].Value.ToString();
                    s.Atype = row.Cells["Тип"].Value.ToString();
                    s.Acountry = row.Cells["Страна"].Value.ToString();
                    s.Acurrency = row.Cells["Волюта"].Value.ToString();

                    DialogResult d = s.ShowDialog();
                    if (d == DialogResult.OK)
                    {
                        PG.SendCU(tcom);
                        resize();
                        reload_view();
                    }
                }
                else if (table == "Компания")
                {
                    CompanyForm s = new CompanyForm();
                    s.parent = this;
                    s.empty_start = false;

                    s.Aid = row.Cells["КомпанияID"].Value.ToString();
                    s.Aname = row.Cells["Название"].Value.ToString();
                    s.Acountry = row.Cells["Страна"].Value.ToString();
                    s.Asector = row.Cells["Отрасль"].Value.ToString();
                    s.AupdateDate = row.Cells["Дата обновления"].Value.ToString();

                    DialogResult d = s.ShowDialog();
                    if (d == DialogResult.OK)
                    {
                        PG.SendCU(tcom);
                        resize();
                        reload_view();
                    }
                }
            }
        }
    }
}
