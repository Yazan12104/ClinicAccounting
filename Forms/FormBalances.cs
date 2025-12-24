using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;
using ClinicAccountingApp.Database;

namespace ClinicAccountingApp.Forms
{
	public class FormBalances : Form
	{
		private DataGridView dataGridView1 = null!;
		private Button btnRefresh = null!;
		private TextBox txtSearch = null!;
		private CheckBox chkNonZero = null!;

		public FormBalances()
		{
			InitializeComponent();
			LoadData();
		}

		private void InitializeComponent()
		{
			this.Text = "أرصدة العملاء";
			this.Size = new Size(820, 560);

			btnRefresh = new Button
			{
				Text = "تحديث",
				Location = new Point(20, 16),
				Width = 120
			};
			btnRefresh.Click += (s, e) => LoadData();
			var lblSearch = new Label { Text = "بحث:", Location = new Point(160, 20), AutoSize = true };
			txtSearch = new TextBox { Location = new Point(210, 16), Width = 200 };
			txtSearch.TextChanged += (s, e) => LoadData();

			chkNonZero = new CheckBox { Text = "إظهار غير الصفري فقط", Location = new Point(430, 18), AutoSize = true };
			chkNonZero.CheckedChanged += (s, e) => LoadData();

			this.Controls.Add(lblSearch);
			this.Controls.Add(txtSearch);
			this.Controls.Add(chkNonZero);

			dataGridView1 = new DataGridView
			{
				Location = new Point(20, 60),
				Size = new Size(760, 430),
				AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
				ReadOnly = true,
				AllowUserToAddRows = false
			};
			dataGridView1.CellFormatting += DataGridView1_CellFormatting;

			this.Controls.Add(btnRefresh);
			this.Controls.Add(dataGridView1);
		}

		private void LoadData()
		{
			using var connection = DatabaseHelper.GetConnection();
			connection.Open();

			var cmd = connection.CreateCommand();
			cmd.CommandText = @"
        SELECT 
            c.Id,
            c.Name,
            c.Phone,
            COALESCE(SUM(
                CASE 
                    WHEN t.Type = 'Income' THEN t.Amount
                    WHEN t.Type = 'Expense' THEN -t.Amount
                    ELSE 0
                END
            ), 0) AS Balance
        FROM Customers c
        LEFT JOIN Transactions t ON t.CustomerId = c.Id
        /**where**/
        GROUP BY c.Id, c.Name, c.Phone
        /**having**/
        ORDER BY c.Name;
    ";

			// البحث
			if (!string.IsNullOrWhiteSpace(txtSearch.Text))
			{
				cmd.CommandText = cmd.CommandText.Replace("/**where**/", "WHERE c.Name LIKE $q OR c.Phone LIKE $q");
				cmd.Parameters.AddWithValue("$q", "%" + txtSearch.Text + "%");
			}
			else
			{
				cmd.CommandText = cmd.CommandText.Replace("/**where**/", "");
			}

			// فلترة الرصيد
			if (chkNonZero.Checked)
				cmd.CommandText = cmd.CommandText.Replace("/**having**/", "HAVING Balance <> 0");
			else
				cmd.CommandText = cmd.CommandText.Replace("/**having**/", "");

			var table = new DataTable();
			using (var reader = cmd.ExecuteReader())
				table.Load(reader);

			dataGridView1.DataSource = table;

			if (dataGridView1.Columns.Contains("Balance"))
				dataGridView1.Columns["Balance"].DefaultCellStyle.Format = "0.##";
		}


		private void DataGridView1_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
		{
			if (dataGridView1.Columns[e.ColumnIndex].Name.Equals("Balance", StringComparison.OrdinalIgnoreCase)
				&& e.Value != null && e.Value != DBNull.Value)
			{
				decimal bal = Convert.ToDecimal(e.Value);
				var rowStyle = dataGridView1.Rows[e.RowIndex].DefaultCellStyle;
				if (bal < 0) rowStyle.ForeColor = Color.DarkRed;
				else if (bal > 0) rowStyle.ForeColor = Color.DarkGreen;
				else rowStyle.ForeColor = SystemColors.ControlText;
			}
		}
	}
}
