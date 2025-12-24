using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using ClinicAccountingApp.Database;

namespace ClinicAccountingApp.Forms
{
    public class FormCustomers : Form
    {
        private DataGridView dataGridView1;
        private TextBox txtName;
        private TextBox txtPhone;
        private Button btnAdd;
        private TextBox txtSearch; // مربع البحث

        public FormCustomers()
        {
            InitializeComponent();
            LoadCustomers(); // افتراضياً يعرض كل العملاء
        }

        private void InitializeComponent()
        {
            this.Text = "إدارة الزبائن";
            this.Size = new System.Drawing.Size(650, 450);

            // مربع البحث
            var lblSearch = new Label { Text = "بحث:", Location = new Point(20, 20), AutoSize = true };
            txtSearch = new TextBox { Location = new Point(70, 18), Width = 200 };
            txtSearch.PlaceholderText = "ابحث بالاسم أو الهاتف";
            txtSearch.TextChanged += (s, e) => LoadCustomers(txtSearch.Text);

            // TextBox للاسم
            txtName = new TextBox();
            txtName.Location = new Point(20, 60);
            txtName.Width = 200;
            txtName.PlaceholderText = "اسم الزبون";

            // TextBox للهاتف
            txtPhone = new TextBox();
            txtPhone.Location = new Point(20, 100);
            txtPhone.Width = 200;
            txtPhone.PlaceholderText = "رقم الهاتف";

            // زر إضافة
            btnAdd = new Button();
            btnAdd.Text = "إضافة";
            btnAdd.Location = new Point(240, 60);
            btnAdd.Click += btnAdd_Click;

            // DataGridView
            dataGridView1 = new DataGridView();
            dataGridView1.Location = new Point(20, 160);
            dataGridView1.Size = new System.Drawing.Size(590, 220);
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;

            // إضافة الأدوات إلى الفورم
            this.Controls.Add(lblSearch);
            this.Controls.Add(txtSearch);
            this.Controls.Add(txtName);
            this.Controls.Add(txtPhone);
            this.Controls.Add(btnAdd);
            this.Controls.Add(dataGridView1);
        }

        private void LoadCustomers(string? filter = null)
        {
            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();

                if (string.IsNullOrWhiteSpace(filter))
                {
                    command.CommandText = "SELECT Id, Name, Phone, Balance FROM Customers ORDER BY Name";
                }
                else
                {
                    command.CommandText =
                        "SELECT Id, Name, Phone, Balance FROM Customers " +
                        "WHERE Name LIKE $filter OR Phone LIKE $filter ORDER BY Name";
                    command.Parameters.AddWithValue("$filter", "%" + filter + "%");
                }

                var table = new DataTable();
                using (var reader = command.ExecuteReader())
                {
                    table.Load(reader);
                }

                dataGridView1.DataSource = table;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("الرجاء إدخال الاسم ورقم الهاتف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var connection = DatabaseHelper.GetConnection())
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "INSERT INTO Customers (Name, Phone) VALUES ($name, $phone)";
                command.Parameters.AddWithValue("$name", txtName.Text);
                command.Parameters.AddWithValue("$phone", txtPhone.Text);
                command.ExecuteNonQuery();
            }

            LoadCustomers(); // إعادة تحميل مع كل العملاء
            txtName.Clear();
            txtPhone.Clear();
        }
    }
}
