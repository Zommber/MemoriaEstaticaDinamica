using System.Diagnostics;

namespace Tarea1_2_MemoriaEstaticaDinamica;

public sealed partial class MainForm : Form
{
    private readonly StaticMemoryDemo _fixed = new();
    private readonly DynamicMemoryDemo _dynamic = new();
    private readonly ListBox _fixedItems = new();
    private readonly ListBox _dynamicItems = new();
    private readonly TextBox _value = new();
    private readonly TextBox _capacity = new();
    private readonly TextBox _output = new();

    public MainForm()
    {
        Text = "Memoria estática y dinámica | Práctica 1.2";
        MinimumSize = new Size(820, 620);
        Size = new Size(1000, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);

        BuildInterface();
        RefreshCollections();
        Write("Aplicación lista. El arreglo fijo inicia con capacidad 5; la lista dinámica puede crecer.");
    }

    private void BuildInterface()
    {
        var root = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(18), ColumnCount = 1, RowCount = 4 };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 126));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        Controls.Add(root);

        root.Controls.Add(new Label
        {
            Text = "Arreglos de longitud fija y memoria dinámica",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI Semibold", 18),
            TextAlign = ContentAlignment.MiddleLeft
        }, 0, 0);

        var collections = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        collections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        collections.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        collections.Controls.Add(CreateCollectionPanel("Arreglo fijo", _fixedItems), 0, 0);
        collections.Controls.Add(CreateCollectionPanel("Lista dinámica (List<int>)", _dynamicItems), 1, 0);
        root.Controls.Add(collections, 0, 1);

        var actions = new FlowLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0), WrapContents = true };
        actions.Controls.Add(new Label { Text = "Valor:", AutoSize = true, Margin = new Padding(0, 8, 4, 0) });
        _value.Width = 90;
        _value.Text = "60";
        actions.Controls.Add(_value);
        actions.Controls.Add(Button("Agregar al arreglo", (_, _) => AddFixed()));
        actions.Controls.Add(Button("Agregar a la lista", (_, _) => AddDynamic()));
        actions.Controls.Add(Button("Quitar último del arreglo", (_, _) => RemoveFixed()));
        actions.Controls.Add(Button("Quitar valor de la lista", (_, _) => RemoveDynamic()));
        actions.Controls.Add(new Label { Text = "Nueva capacidad:", AutoSize = true, Margin = new Padding(8, 8, 4, 0) });
        _capacity.Width = 70;
        _capacity.Text = "8";
        actions.Controls.Add(_capacity);
        actions.Controls.Add(Button("Redimensionar", (_, _) => ResizeArray()));
        actions.Controls.Add(Button("Demostrar", (_, _) => Demonstrate()));
        actions.Controls.Add(Button("Comparar", (_, _) => Compare()));
        actions.Controls.Add(Button("Conclusión", (_, _) => ShowConclusion()));
        root.Controls.Add(actions, 0, 2);

        _output.Dock = DockStyle.Fill;
        _output.Multiline = true;
        _output.ReadOnly = true;
        _output.ScrollBars = ScrollBars.Vertical;
        _output.Font = new Font("Consolas", 10);
        root.Controls.Add(_output, 0, 3);
    }

    private static Control CreateCollectionPanel(string title, ListBox list)
    {
        var panel = new GroupBox { Text = title, Dock = DockStyle.Fill, Padding = new Padding(10) };
        list.Dock = DockStyle.Fill;
        list.IntegralHeight = false;
        panel.Controls.Add(list);
        return panel;
    }

    private static Button Button(string text, EventHandler click)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 34, Margin = new Padding(4) };
        button.Click += click;
        return button;
    }

    private bool TryReadValue(out int value)
    {
        if (int.TryParse(_value.Text, out value)) return true;
        MessageBox.Show(this, "Escribe un número entero válido.", "Dato no válido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        return false;
    }

    private void RefreshCollections()
    {
        _fixedItems.Items.Clear();
        int[] array = _fixed.GetCurrentArray();
        for (int i = 0; i < array.Length; i++)
            _fixedItems.Items.Add($"[{i}]  {(i < _fixed.UsedSlots ? array[i].ToString() : "(vacío)")}");
        _dynamicItems.Items.Clear();
        foreach (int item in _dynamic.GetCurrentList()) _dynamicItems.Items.Add(item);
        Text = $"Memoria estática y dinámica | Arreglo: {_fixed.UsedSlots}/{_fixed.Capacity} | Lista: {_dynamic.Count}";
    }

    private void Write(string message)
    {
        _output.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}{Environment.NewLine}");
    }
}

