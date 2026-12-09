using System.Globalization;

namespace LogisticsSystem.Forms;

/// <summary>Funciones auxiliares para construir filas, etiquetas y parseo en la interfaz.</summary>
internal static class Ui
{
    public static Label MakeLabel(string text, int x, int y, int width = 90) => new()
    {
        Text = text,
        Location = new Point(x, y + 3),
        Size = new Size(width, 20),
        AutoSize = false
    };

    public static TextBox MakeTextBox(int x, int y, int width, string text = "") => new()
    {
        Location = new Point(x, y),
        Width = width,
        Text = text
    };

    public static Button MakeButton(string text, int x, int y, int width, EventHandler onClick)
    {
        Button button = new()
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 28)
        };
        button.Click += onClick;
        return button;
    }

    public static ComboBox MakeCombo(int x, int y, int width, params string[] items)
    {
        ComboBox combo = new()
        {
            Location = new Point(x, y),
            Width = width,
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        combo.Items.AddRange(items);
        if (items.Length > 0)
        {
            combo.SelectedIndex = 0;
        }

        return combo;
    }

    public static ListView MakeTable(int x, int y, int width, int height, params (string Header, int Width)[] columns)
    {
        ListView table = new()
        {
            Location = new Point(x, y),
            Size = new Size(width, height),
            View = View.Details,
            FullRowSelect = true,
            GridLines = true,
            HideSelection = false,
            MultiSelect = false
        };

        foreach ((string header, int columnWidth) in columns)
        {
            table.Columns.Add(header, columnWidth);
        }

        return table;
    }

    public static GroupBox MakeGroup(string title, int x, int y, int width, int height) => new()
    {
        Text = title,
        Location = new Point(x, y),
        Size = new Size(width, height)
    };

    public static void Fill(ListView table, ListViewItem[] rows)
    {
        table.BeginUpdate();
        table.Items.Clear();
        table.Items.AddRange(rows);
        table.EndUpdate();
    }

    public static ListViewItem Row(object? tag, params string[] cells) => new(cells) { Tag = tag };

    public static bool TryParseDouble(string? text, out double value)
    {
        value = 0;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string trimmed = text.Trim();
        return double.TryParse(trimmed, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            || double.TryParse(trimmed, NumberStyles.Float, CultureInfo.CurrentCulture, out value);
    }
}
