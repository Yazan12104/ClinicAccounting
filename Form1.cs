using System;
using System.Windows.Forms;
using ClinicAccountingApp.Database;
using ClinicAccountingApp.Forms;

namespace ClinicAccountingApp
{
    public class Form1 : Form
    {
        private Button btnCustomers;
        private Button btnTransactions;
        private Button btnReports = null!;
        private Button btnBalances = null!;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Clinic Accounting App";
            this.Size = new System.Drawing.Size(400, 250);

            // زر إدارة الزبائن
            btnCustomers = new Button();
            btnCustomers.Text = "إدارة الزبائن";
            btnCustomers.Location = new System.Drawing.Point(120, 50);
            btnCustomers.Width = 150;
            btnCustomers.Click += new EventHandler(this.BtnCustomers_Click);

            // زر إدارة الحركات
            btnTransactions = new Button();
            btnTransactions.Text = "إدارة الحركات";
            btnTransactions.Location = new System.Drawing.Point(120, 100);
            btnTransactions.Width = 150;
            btnTransactions.Click += new EventHandler(this.BtnTransactions_Click);
            //التقارير 
            btnReports = new Button();
            btnReports.Text = "التقارير";
            btnReports.Location = new System.Drawing.Point(120, 150);
            btnReports.Width = 150;
            btnReports.Click += new EventHandler(this.BtnReports_Click);
            this.Controls.Add(btnReports);

            // إضافة الأزرار للفورم
            this.Controls.Add(btnCustomers);
            this.Controls.Add(btnTransactions);

            this.Load += new EventHandler(this.Form1_Load);
            //الارصدة 
            // زر أرصدة العملاء
            btnBalances = new Button();
            btnBalances.Text = "أرصدة العملاء";
            btnBalances.Location = new System.Drawing.Point(120, 200);
            btnBalances.Width = 150;
            btnBalances.Click += new EventHandler(this.BtnBalances_Click);
            this.Controls.Add(btnBalances);

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DatabaseHelper.InitializeDatabase();
        }

        private void BtnCustomers_Click(object sender, EventArgs e)
        {
            var f = new FormCustomers();
            f.ShowDialog();
        }

        private void BtnTransactions_Click(object sender, EventArgs e)
        {
            var f = new FormTransactions();
            f.ShowDialog();
        }
        private void BtnReports_Click(object sender, EventArgs e)
        {
            var f = new FormReports();
            f.ShowDialog();
        }
        private void BtnBalances_Click(object sender, EventArgs e)
        {
            var f = new FormBalances();
            f.ShowDialog();
        }

    }
}
