
namespace postgr
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripComboBox1 = new System.Windows.Forms.ToolStripComboBox();
            this.справочникиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.инвесторыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.фондыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.активыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.профилирискаToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.типыактивовToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.данныеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.сделкиToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.рынокToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.портфельToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.отчетыToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.фондыиУправляющиеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.общаяСтоимостьToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.оПрограммеToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.выходToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(23, 576);
            this.button1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(84, 29);
            this.button1.TabIndex = 0;
            this.button1.Text = "connect";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(23, 401);
            this.textBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(112, 26);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "127.0.0.1";
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(142, 405);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(40, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "host";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(142, 440);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(37, 20);
            this.label2.TabIndex = 4;
            this.label2.Text = "port";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(23, 436);
            this.textBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(112, 26);
            this.textBox2.TabIndex = 3;
            this.textBox2.Text = "5432";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(142, 475);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 20);
            this.label3.TabIndex = 6;
            this.label3.Text = "user";
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(23, 471);
            this.textBox3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(112, 26);
            this.textBox3.TabIndex = 5;
            this.textBox3.Text = "postgres";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(142, 510);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "pass";
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(23, 506);
            this.textBox4.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(112, 26);
            this.textBox4.TabIndex = 7;
            this.textBox4.Text = "123";
            this.textBox4.UseSystemPasswordChar = true;
            this.textBox4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(142, 545);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(32, 20);
            this.label5.TabIndex = 10;
            this.label5.Text = "DB";
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(23, 541);
            this.textBox5.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(112, 26);
            this.textBox5.TabIndex = 9;
            this.textBox5.Text = "StudentsDB";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(188, 440);
            this.button2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(84, 29);
            this.button2.TabIndex = 11;
            this.button2.Text = "select all";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(188, 405);
            this.textBox6.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(112, 26);
            this.textBox6.TabIndex = 12;
            this.textBox6.Text = "groups";
            this.textBox6.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(307, 408);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(96, 20);
            this.label6.TabIndex = 13;
            this.label6.Text = "table or view";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(188, 476);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(33, 36);
            this.dataGridView1.TabIndex = 14;
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripComboBox1,
            this.справочникиToolStripMenuItem,
            this.данныеToolStripMenuItem,
            this.отчетыToolStripMenuItem,
            this.оПрограммеToolStripMenuItem,
            this.выходToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1178, 39);
            this.menuStrip1.TabIndex = 15;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripComboBox1
            // 
            this.toolStripComboBox1.Name = "toolStripComboBox1";
            this.toolStripComboBox1.Size = new System.Drawing.Size(121, 33);
            this.toolStripComboBox1.Click += new System.EventHandler(this.toolStripComboBox1_Click);
            // 
            // справочникиToolStripMenuItem
            // 
            this.справочникиToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.инвесторыToolStripMenuItem,
            this.фондыToolStripMenuItem,
            this.активыToolStripMenuItem,
            this.профилирискаToolStripMenuItem,
            this.типыактивовToolStripMenuItem});
            this.справочникиToolStripMenuItem.Name = "справочникиToolStripMenuItem";
            this.справочникиToolStripMenuItem.Size = new System.Drawing.Size(139, 33);
            this.справочникиToolStripMenuItem.Text = "Справочники";
            // 
            // инвесторыToolStripMenuItem
            // 
            this.инвесторыToolStripMenuItem.Name = "инвесторыToolStripMenuItem";
            this.инвесторыToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.инвесторыToolStripMenuItem.Text = "Инвесторы";
            this.инвесторыToolStripMenuItem.Click += new System.EventHandler(this.инвесторыToolStripMenuItem_Click);
            // 
            // фондыToolStripMenuItem
            // 
            this.фондыToolStripMenuItem.Name = "фондыToolStripMenuItem";
            this.фондыToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.фондыToolStripMenuItem.Text = "Фонды";
            this.фондыToolStripMenuItem.Click += new System.EventHandler(this.фондыToolStripMenuItem_Click);
            // 
            // активыToolStripMenuItem
            // 
            this.активыToolStripMenuItem.Name = "активыToolStripMenuItem";
            this.активыToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.активыToolStripMenuItem.Text = "Активы";
            this.активыToolStripMenuItem.Click += new System.EventHandler(this.активыToolStripMenuItem_Click);
            // 
            // профилирискаToolStripMenuItem
            // 
            this.профилирискаToolStripMenuItem.Name = "профилирискаToolStripMenuItem";
            this.профилирискаToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.профилирискаToolStripMenuItem.Text = "Профили_риска";
            this.профилирискаToolStripMenuItem.Click += new System.EventHandler(this.профилирискаToolStripMenuItem_Click);
            // 
            // типыактивовToolStripMenuItem
            // 
            this.типыактивовToolStripMenuItem.Name = "типыактивовToolStripMenuItem";
            this.типыактивовToolStripMenuItem.Size = new System.Drawing.Size(270, 34);
            this.типыактивовToolStripMenuItem.Text = "Типы_активов";
            this.типыактивовToolStripMenuItem.Click += new System.EventHandler(this.типыактивовToolStripMenuItem_Click);
            // 
            // данныеToolStripMenuItem
            // 
            this.данныеToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.сделкиToolStripMenuItem,
            this.рынокToolStripMenuItem,
            this.портфельToolStripMenuItem});
            this.данныеToolStripMenuItem.Name = "данныеToolStripMenuItem";
            this.данныеToolStripMenuItem.Size = new System.Drawing.Size(91, 33);
            this.данныеToolStripMenuItem.Text = "Данные";
            // 
            // сделкиToolStripMenuItem
            // 
            this.сделкиToolStripMenuItem.Name = "сделкиToolStripMenuItem";
            this.сделкиToolStripMenuItem.Size = new System.Drawing.Size(195, 34);
            this.сделкиToolStripMenuItem.Text = "Сделки";
            this.сделкиToolStripMenuItem.Click += new System.EventHandler(this.сделкиToolStripMenuItem_Click);
            // 
            // рынокToolStripMenuItem
            // 
            this.рынокToolStripMenuItem.Name = "рынокToolStripMenuItem";
            this.рынокToolStripMenuItem.Size = new System.Drawing.Size(195, 34);
            this.рынокToolStripMenuItem.Text = "Рынок";
            this.рынокToolStripMenuItem.Click += new System.EventHandler(this.рынокToolStripMenuItem_Click);
            // 
            // портфельToolStripMenuItem
            // 
            this.портфельToolStripMenuItem.Name = "портфельToolStripMenuItem";
            this.портфельToolStripMenuItem.Size = new System.Drawing.Size(195, 34);
            this.портфельToolStripMenuItem.Text = "Портфель";
            this.портфельToolStripMenuItem.Click += new System.EventHandler(this.портфельToolStripMenuItem_Click);
            // 
            // отчетыToolStripMenuItem
            // 
            this.отчетыToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.фондыиУправляющиеToolStripMenuItem,
            this.общаяСтоимостьToolStripMenuItem});
            this.отчетыToolStripMenuItem.Name = "отчетыToolStripMenuItem";
            this.отчетыToolStripMenuItem.Size = new System.Drawing.Size(88, 33);
            this.отчетыToolStripMenuItem.Text = "Отчеты";
            // 
            // фондыиУправляющиеToolStripMenuItem
            // 
            this.фондыиУправляющиеToolStripMenuItem.Name = "фондыиУправляющиеToolStripMenuItem";
            this.фондыиУправляющиеToolStripMenuItem.Size = new System.Drawing.Size(312, 34);
            this.фондыиУправляющиеToolStripMenuItem.Text = "Фонды_и_Управляющие";
            this.фондыиУправляющиеToolStripMenuItem.Click += new System.EventHandler(this.фондыиУправляющиеToolStripMenuItem_Click);
            // 
            // общаяСтоимостьToolStripMenuItem
            // 
            this.общаяСтоимостьToolStripMenuItem.Name = "общаяСтоимостьToolStripMenuItem";
            this.общаяСтоимостьToolStripMenuItem.Size = new System.Drawing.Size(312, 34);
            this.общаяСтоимостьToolStripMenuItem.Text = "Общая стоимость";
            this.общаяСтоимостьToolStripMenuItem.Click += new System.EventHandler(this.общаяСтоимостьToolStripMenuItem_Click);
            // 
            // оПрограммеToolStripMenuItem
            // 
            this.оПрограммеToolStripMenuItem.Name = "оПрограммеToolStripMenuItem";
            this.оПрограммеToolStripMenuItem.Size = new System.Drawing.Size(141, 33);
            this.оПрограммеToolStripMenuItem.Text = "О программе";
            // 
            // выходToolStripMenuItem
            // 
            this.выходToolStripMenuItem.Name = "выходToolStripMenuItem";
            this.выходToolStripMenuItem.Size = new System.Drawing.Size(80, 33);
            this.выходToolStripMenuItem.Text = "Выход";
            this.выходToolStripMenuItem.Click += new System.EventHandler(this.выходToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1178, 667);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.menuStrip1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.Text = "PG Connect";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripComboBox toolStripComboBox1;
        private System.Windows.Forms.ToolStripMenuItem справочникиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem инвесторыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem фондыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem активыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem профилирискаToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem типыактивовToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem данныеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem отчетыToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem оПрограммеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem выходToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem сделкиToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem рынокToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem портфельToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem фондыиУправляющиеToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem общаяСтоимостьToolStripMenuItem;
    }
}

