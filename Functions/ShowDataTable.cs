namespace AddinTemplate2026
{
	public partial class AddinTemplate2026
	{
		public static void ShowDataTable(string title, IList<string> headers, IEnumerable<IEnumerable<object>> data )
		{
			if (data == null || !data.Any())
			{
				TaskDialog.Show("Error", "No se encontraron datos para mostrar.");
				return;
			}

			var form = new Winforms.Form
			{
				Text = title,
				Size = new Size(620, 420),
				StartPosition = Winforms.FormStartPosition.CenterScreen,
				FormBorderStyle = Winforms.FormBorderStyle.FixedSingle,
				MaximizeBox = false,
			};

			var grid = new Winforms.DataGridView
			{
				Location = new WindowPoint(10, 10),
				Size = new Size(580, 330),
				AutoSizeColumnsMode = Winforms.DataGridViewAutoSizeColumnsMode.Fill,
				AllowUserToAddRows = false,
				AllowUserToDeleteRows = false,
				ReadOnly = true,
				ColumnHeadersHeightSizeMode = Winforms.DataGridViewColumnHeadersHeightSizeMode.AutoSize,
				SelectionMode = Winforms.DataGridViewSelectionMode.FullRowSelect,
			};

			grid.ColumnCount = headers.Count;
			for (int index = 0; index < headers.Count; index++)
			{
				grid.Columns[index].Name = headers[index];
			}

			foreach (var item in data)
			{
				if (item == null || !item.Any())
				{
					continue;
				}

				grid.Rows.Add(item.Select(value => value?.ToString() ?? string.Empty).ToArray());
			}

			var closeButton = new Winforms.Button
			{
				Text = "Cerrar",
				Location = new WindowPoint(260, 350),
				Size = new Size(100, 30),
				DialogResult = Winforms.DialogResult.OK,
			};

			form.Controls.Add(grid);
			form.Controls.Add(closeButton);
			form.AcceptButton = closeButton;

			form.ShowDialog();
		}
	}
}
