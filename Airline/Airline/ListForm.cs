using System.Data;
using MySql.Data.MySqlClient;

namespace Airline
{
    /// <summary>Read-only table of query results (departures, ticket status, archive).</summary>
    internal class ListForm : Form
    {
        public ListForm(string title, string query, Action<string>? onDoubleClickPnr, params MySqlParameter[] parameters)
        {
            Text = title;
            ClientSize = new Size(1000, 500);
            StartPosition = FormStartPosition.CenterScreen;

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells
            };
            Controls.Add(grid);
            Theme.Style(grid, fill: false);
            BackColor = Color.White;

            if (onDoubleClickPnr != null)
            {
                Text += " (double-click a row to open the ticket)";
                grid.CellDoubleClick += (s, e) =>
                {
                    if (e.RowIndex >= 0)
                        onDoubleClickPnr(grid.Rows[e.RowIndex].Cells["PNR"].Value.ToString()!);
                };
            }

            Load += (s, e) =>
            {
                try
                {
                    using var conn = new MySqlConnection(Db.ConnectionString);
                    using var cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddRange(parameters);
                    var table = new DataTable();
                    new MySqlDataAdapter(cmd).Fill(table);
                    grid.DataSource = table;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            };
        }
    }
}
