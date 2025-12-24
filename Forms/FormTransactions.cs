using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ClinicAccountingApp.Database;

namespace ClinicAccountingApp.Forms
{
	public class FormTransactions : Form
	{
		private ComboBox cmbCustomers;
		private ComboBox cmbType;
		private TextBox txtAmount;
		private TextBox txtDescription;
		private Button btnAdd;
		private DataGridView dataGridView1;

		public FormTransactions()
		{
			InitializeComponent();
			LoadCustomers();
			LoadTransactions();
		}

		private void InitializeComponent()
		{
			this.Text = "إدارة الحركات";
			this.Size = new System.Drawing.Size(700, 500);

			// ComboBox الزبائن
			cmbCustomers = new ComboBox();
			cmbCustomers.Location = new System.Drawing.Point(20, 20);
			cmbCustomers.Width = 200;

			// ComboBox نوع العملية
			cmbType = new ComboBox();
			cmbType.Location = new System.Drawing.Point(240, 20);
			cmbType.Width = 120;
			cmbType.Items.AddRange(new string[] { "Income", "Expense" });
			cmbType.SelectedIndex = 0;

			// TextBox المبلغ
			txtAmount = new TextBox();
			txtAmount.Location = new System.Drawing.Point(380, 20);
			txtAmount.Width = 100;
			txtAmount.PlaceholderText = "المبلغ";

			// TextBox الوصف
			txtDescription = new TextBox();
			txtDescription.Location = new System.Drawing.Point(20, 60);
			txtDescription.Width = 460;
			txtDescription.PlaceholderText = "الوصف (اختياري)";

			// زر الإضافة
			btnAdd = new Button();
			btnAdd.Text = "إضافة حركة";
			btnAdd.Location = new System.Drawing.Point(500, 20);
			btnAdd.Click += BtnAdd_Click;

			// DataGridView لعرض الحركات
			dataGridView1 = new DataGridView();
			dataGridView1.Location = new System.Drawing.Point(20, 120);
			dataGridView1.Size = new System.Drawing.Size(640, 300);
			dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

			// إضافة الأدوات للفورم
			this.Controls.Add(cmbCustomers);
			this.Controls.Add(cmbType);
			this.Controls.Add(txtAmount);
			this.Controls.Add(txtDescription);
			this.Controls.Add(btnAdd);
			this.Controls.Add(dataGridView1);
		}

		// تحميل الزبائن في ComboBox
		private void LoadCustomers()
		{
			using (var connection = DatabaseHelper.GetConnection())
			{
				connection.Open();
				var command = connection.CreateCommand();
				command.CommandText = "SELECT Id, Name FROM Customers";

				using (var reader = command.ExecuteReader())
				{
					var table = new DataTable();
					table.Load(reader);

					cmbCustomers.DataSource = table;
					cmbCustomers.DisplayMember = "Name";
					cmbCustomers.ValueMember = "Id";
				}
			}
		}

		// تحميل الحركات في الجدول
		private void LoadTransactions()
		{
			using (var connection = DatabaseHelper.GetConnection())
			{
				connection.Open();
				var command = connection.CreateCommand();
				command.CommandText = @"
                    SELECT t.Id, t.Date, t.Type, t.Amount, t.Description, c.Name AS Customer
                    FROM Transactions t
                    LEFT JOIN Customers c ON t.CustomerId = c.Id
                    ORDER BY t.Date DESC
                ";

				var table = new DataTable();
				using (var reader = command.ExecuteReader())
				{
					table.Load(reader);
				}

				dataGridView1.DataSource = table;
			}
		}

		// زر إضافة حركة
		private void BtnAdd_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtAmount.Text))
			{
				MessageBox.Show("الرجاء إدخال المبلغ");
				return;
			}

			if (!decimal.TryParse(txtAmount.Text, out decimal amount))
			{
				MessageBox.Show("المبلغ غير صحيح");
				return;
			}

			long customerId = (long)cmbCustomers.SelectedValue;
			string type = cmbType.SelectedItem.ToString() ?? "Income";
			string description = txtDescription.Text;

			using (var connection = DatabaseHelper.GetConnection())
			{
				connection.Open();

				// إضافة الحركة
				var cmd = connection.CreateCommand();
				cmd.CommandText = @"
                    INSERT INTO Transactions (Date, Type, Amount, Description, CustomerId)
                    VALUES ($date, $type, $amount, $description, $customerId)
                ";
				cmd.Parameters.AddWithValue("$date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
				cmd.Parameters.AddWithValue("$type", type);
				cmd.Parameters.AddWithValue("$amount", amount);
				cmd.Parameters.AddWithValue("$description", description);
				cmd.Parameters.AddWithValue("$customerId", customerId);
				cmd.ExecuteNonQuery();

				// تحديث رصيد الزبون
				var update = connection.CreateCommand();
				if (type == "Income")
					update.CommandText = "UPDATE Customers SET Balance = Balance + $amount WHERE Id=$id";
				else
					update.CommandText = "UPDATE Customers SET Balance = Balance - $amount WHERE Id=$id";

				update.Parameters.AddWithValue("$amount", amount);
				update.Parameters.AddWithValue("$id", customerId);
				update.ExecuteNonQuery();
			}

			MessageBox.Show("تمت إضافة الحركة!");
			LoadTransactions();
			txtAmount.Clear();
			txtDescription.Clear();
		}
	}
}
