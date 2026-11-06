namespace Contactos;

partial class Form1
{
    private System.ComponentModel.IContainer? components;
    private TextBox txtNombre = null!;
    private TextBox txtTelefono = null!;
    private TextBox txtBuscar = null!;
    private ComboBox cboCriterio = null!;
    private DataGridView dgvContactos = null!;
    private Label lblTotal = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        var datos = new GroupBox();
        var busqueda = new GroupBox();
        var pie = new Panel();
        var lblNombre = new Label();
        var lblTelefono = new Label();
        var lblBuscar = new Label();
        var btnAgregar = new Button();
        var btnEditar = new Button();
        var btnEliminar = new Button();
        var btnLimpiar = new Button();
        var btnBuscar = new Button();
        var btnMostrarTodos = new Button();
        var btnImportar = new Button();
        var btnExportar = new Button();
        txtNombre = new TextBox();
        txtTelefono = new TextBox();
        txtBuscar = new TextBox();
        cboCriterio = new ComboBox();
        dgvContactos = new DataGridView();
        lblTotal = new Label();
        datos.SuspendLayout();
        busqueda.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvContactos).BeginInit();
        pie.SuspendLayout();
        SuspendLayout();

        datos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        datos.Controls.AddRange(new Control[] { lblNombre, txtNombre, lblTelefono, txtTelefono, btnAgregar, btnEditar, btnEliminar, btnLimpiar });
        datos.Location = new Point(12, 12);
        datos.Size = new Size(760, 108);
        datos.Text = "Datos del contacto";
        lblNombre.AutoSize = true;
        lblNombre.Location = new Point(17, 31);
        lblNombre.Text = "Nombre:";
        txtNombre.Location = new Point(79, 28);
        txtNombre.Size = new Size(280, 23);
        lblTelefono.AutoSize = true;
        lblTelefono.Location = new Point(381, 31);
        lblTelefono.Text = "Teléfono:";
        txtTelefono.Location = new Point(442, 28);
        txtTelefono.Size = new Size(293, 23);
        btnAgregar.Location = new Point(79, 65);
        btnAgregar.Size = new Size(100, 27);
        btnAgregar.Text = "Agregar";
        btnAgregar.Click += btnAgregar_Click;
        btnEditar.Location = new Point(185, 65);
        btnEditar.Size = new Size(100, 27);
        btnEditar.Text = "Editar";
        btnEditar.Click += btnEditar_Click;
        btnEliminar.Location = new Point(291, 65);
        btnEliminar.Size = new Size(100, 27);
        btnEliminar.Text = "Eliminar";
        btnEliminar.Click += btnEliminar_Click;
        btnLimpiar.Location = new Point(397, 65);
        btnLimpiar.Size = new Size(100, 27);
        btnLimpiar.Text = "Limpiar";
        btnLimpiar.Click += btnLimpiar_Click;

        busqueda.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        busqueda.Controls.AddRange(new Control[] { lblBuscar, cboCriterio, txtBuscar, btnBuscar, btnMostrarTodos });
        busqueda.Location = new Point(12, 128);
        busqueda.Size = new Size(760, 69);
        busqueda.Text = "Buscar / filtrar";
        lblBuscar.AutoSize = true;
        lblBuscar.Location = new Point(17, 30);
        lblBuscar.Text = "Buscar por:";
        cboCriterio.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCriterio.Items.AddRange(new object[] { "Nombre", "Teléfono" });
        cboCriterio.Location = new Point(84, 27);
        cboCriterio.SelectedIndex = 0;
        cboCriterio.Size = new Size(110, 23);
        txtBuscar.Location = new Point(204, 27);
        txtBuscar.Size = new Size(245, 23);
        txtBuscar.KeyDown += txtBuscar_KeyDown;
        btnBuscar.Location = new Point(459, 25);
        btnBuscar.Size = new Size(85, 27);
        btnBuscar.Text = "Buscar";
        btnBuscar.Click += btnBuscar_Click;
        btnMostrarTodos.Location = new Point(551, 25);
        btnMostrarTodos.Size = new Size(112, 27);
        btnMostrarTodos.Text = "Mostrar todos";
        btnMostrarTodos.Click += btnMostrarTodos_Click;

        dgvContactos.AllowUserToAddRows = false;
        dgvContactos.AllowUserToDeleteRows = false;
        dgvContactos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgvContactos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvContactos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvContactos.Location = new Point(12, 207);
        dgvContactos.MultiSelect = false;
        dgvContactos.ReadOnly = true;
        dgvContactos.RowHeadersVisible = false;
        dgvContactos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvContactos.Size = new Size(760, 282);
        dgvContactos.SelectionChanged += dgvContactos_SelectionChanged;

        pie.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        pie.Controls.AddRange(new Control[] { btnImportar, btnExportar, lblTotal });
        pie.Location = new Point(12, 499);
        pie.Size = new Size(760, 40);
        btnImportar.Location = new Point(0, 6);
        btnImportar.Size = new Size(110, 27);
        btnImportar.Text = "Importar CSV";
        btnImportar.Click += btnImportar_Click;
        btnExportar.Location = new Point(116, 6);
        btnExportar.Size = new Size(110, 27);
        btnExportar.Text = "Exportar CSV";
        btnExportar.Click += btnExportar_Click;
        lblTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblTotal.AutoSize = true;
        lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblTotal.Location = new Point(634, 12);
        lblTotal.Text = "Total: 0";

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(784, 551);
        Controls.AddRange(new Control[] { datos, busqueda, dgvContactos, pie });
        MinimumSize = new Size(650, 450);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Contactos - Lista enlazada simple";
        datos.ResumeLayout(false);
        datos.PerformLayout();
        busqueda.ResumeLayout(false);
        busqueda.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvContactos).EndInit();
        pie.ResumeLayout(false);
        pie.PerformLayout();
        ResumeLayout(false);
    }
}
