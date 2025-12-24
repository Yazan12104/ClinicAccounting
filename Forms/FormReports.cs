using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ClinicAccountingApp.Database;

namespace ClinicAccountingApp.Forms
{
	public class FormReports : Form
	{
		private ComboBox cmbCustomers = null!;
		private DateTimePicker dtFrom = null!;
		private DateTimePicker dtTo = null!;
		private Button btnRun = null!;
		private DataGridView dataGridView1 = null!;
		private Label lblIncomeValue = null!;
		private Label lblExpenseValue = null!;
		private Label lblNetValue = null!;

		public FormReports()
		{
			InitializeComponent();
			LoadCustomers();
			RunReport();
		}

		private void InitializeComponent()
		{
			this.Text = "التقارير";
			this.Size = new Size(820, 560);

			var lblCustomer = new Label { Text = "الزبون:", Location = new Point(20, 20), AutoSize = true };
			cmbCustomers = new ComboBox { Location = new Point(80, 16), Width = 200, DropDownStyle = ComboBoxStyle.DropDownList };

			var lblFrom = new Label { Text = "من:", Location = new Point(300, 20), AutoSize = true };
			dtFrom = new DateTimePicker { Location = new Point(340, 16), Format = DateTimePickerFormat.Short, Width = 110 };

			var lblTo = new Label { Text = "إلى:", Location = new Point(470, 20), AutoSize = true };
			dtTo = new DateTimePicker { Location = new Point(510, 16), Format = DateTimePickerFormat.Short, Width = 110 };

			btnRun = new Button { Text = "تنفيذ", Location = new Point(640, 14), Width = 120 };
			btnRun.Click += BtnRun_Click;

			var lblIncome = new Label { Text = "إجمالي الإيرادات:", Location = new Point(20, 60), AutoSize = true };
			lblIncomeValue = new Label { Text = "0", Location = new Point(150, 60), AutoSize = true, Font = new Font(DefaultFont, FontStyle.Bold) };

			var lblExpense = new Label { Text = "إجمالي المصروفات:", Location = new Point(250, 60), AutoSize = true };
			lblExpenseValue = new Label { Text = "0", Location = new Point(390, 60), AutoSize = true, Font = new Font(DefaultFont, FontStyle.Bold) };

			var lblNet = new Label { Text = "الصافي:", Location = new Point(500, 60), AutoSize = true };
			lblNetValue = new Label { Text = "0", Location = new Point(560, 60), AutoSize = true, Font = new Font(DefaultFont, FontStyle.Bold) };

			dataGridView1 = new DataGridView
			{
				Location = new Point(20, 100),
				Size = new Size(760, 400),
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				ReadOnly = true,
				AllowUserToAddRows = false
			};

			this.Controls.AddRange(new Control[]
			{
				lblCustomer, cmbCustomers, lblFrom, dtFrom, lblTo, dtTo, btnRun,
				lblIncome, lblIncomeValue, lblExpense, lblExpenseValue, lblNet, lblNetValue,
				dataGridView1
			});
		}

		private void LoadCustomers()
		{
			using var connection = DatabaseHelper.GetConnection();
			connection.Open();

			var cmd = connection.CreateCommand();
			cmd.CommandText = "SELECT Id, Name FROM Customers ORDER BY Name";

			var table = new DataTable();
			using (var reader = cmd.ExecuteReader())
				table.Load(reader);

			// صف "الكل"
			var row = table.NewRow();
			row["Id"] = -1L; // long
			row["Name"] = "الكل";
			table.Rows.InsertAt(row, 0);

			cmbCustomers.DataSource = table;
			cmbCustomers.DisplayMember = "Name";
			cmbCustomers.ValueMember = "Id";
			cmbCustomers.SelectedIndex = 0;

			// نطاق تاريخ افتراضي: اليوم
			dtFrom.Value = DateTime.Today;
			dtTo.Value = DateTime.Today;
		}

		private void BtnRun_Click(object? sender, EventArgs e) => RunReport();

		private void RunReport()
		{
			var from = dtFrom.Value.Date;
			var to = dtTo.Value.Date.AddDays(1).AddTicks(-1); // نهاية اليوم
			string fromStr = from.ToString("yyyy-MM-dd HH:mm:ss");
			string toStr = to.ToString("yyyy-MM-dd HH:mm:ss");

			long selectedId = -1;
			if (cmbCustomers.SelectedValue != null)
				selectedId = Convert.ToInt64(cmbCustomers.SelectedValue);

			using var connection = DatabaseHelper.GetConnection();
			connection.Open();

			// الإجماليات
			decimal income = GetTotal(connection, "Income", fromStr, toStr, selectedId);
			decimal expense = GetTotal(connection, "Expense", fromStr, toStr, selectedId);
			decimal net = income - expense;

			lblIncomeValue.Text = income.ToString("0.##");
			lblExpenseValue.Text = expense.ToString("0.##");
			lblNetValue.Text = net.ToString("0.##");

			// تفاصيل الحركات
			var cmd = connection.CreateCommand();
			cmd.CommandText = @"
                SELECT t.Date, t.Type, t.Amount, t.Description, c.Name AS Customer
                FROM Transactions t
                LEFT JOIN Customers c ON t.CustomerId = c.Id
                WHERE t.Date >= $from AND t.Date <= $to
                /**customer**/
                ORDER BY t.Date DESC
            ";

			if (selectedId >= 0)
			{
				cmd.CommandText = cmd.CommandText.Replace("/**customer**/", "AND t.CustomerId = $cid");
				cmd.Parameters.AddWithValue("$cid", selectedId);
			}
			else
			{
				cmd.CommandText = cmd.CommandText.Replace("/**customer**/", "");
			}

			cmd.Parameters.AddWithValue("$from", fromStr);
			cmd.Parameters.AddWithValue("$to", toStr);

			var table = new DataTable();
			using (var reader = cmd.ExecuteReader())
				table.Load(reader);

			dataGridView1.DataSource = table;
		}

		private decimal GetTotal(SqliteConnection connection, string type, string from, string to, long customerId)
		{
			var cmd = connection.CreateCommand();
			cmd.CommandText = @"
                SELECT COALESCE(SUM(Amount), 0)
                FROM Transactions
                WHERE Type = $type AND Date >= $from AND Date <= $to
                /**customer**/
            ";

			if (customerId >= 0)
			{
				cmd.CommandText = cmd.CommandText.Replace("/**customer**/", "AND CustomerId = $cid");
				cmd.Parameters.AddWithValue("$cid", customerId);
			}
			else
			{
				cmd.CommandText = cmd.CommandText.Replace("/**customer**/", "");
			}

			cmd.Parameters.AddWithValue("$type", type);
			cmd.Parameters.AddWithValue("$from", from);
			cmd.Parameters.AddWithValue("$to", to);

			var result = cmd.ExecuteScalar();
			if (result == null || result == DBNull.Value) return 0m;
			return Convert.ToDecimal(result);
		}
	}
}
