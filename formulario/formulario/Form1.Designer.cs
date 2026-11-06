namespace formulario;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;
    private Panel pnlEncabezado = null!; private Label lblTitulo = null!, lblSubtitulo = null!, lblNombre = null!, lblCategoria = null!, lblFecha = null!, lblEstado = null!, lblContador = null!;
    private GroupBox grpDatos = null!; private TextBox txtNombre = null!; private ComboBox cmbCategoria = null!; private DateTimePicker dtpFecha = null!;
    private Button btnAgregar = null!, btnActualizar = null!, btnEliminar = null!, btnLimpiar = null!, btnDemostracion = null!;
    private DataGridView dgvRegistros = null!; private ErrorProvider errorProvider = null!;

    protected override void Dispose(bool disposing) { if (disposing && components != null) components.Dispose(); base.Dispose(disposing); }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlEncabezado = new Panel(); lblTitulo = new Label(); lblSubtitulo = new Label(); grpDatos = new GroupBox();
        lblNombre = new Label(); txtNombre = new TextBox(); lblCategoria = new Label(); cmbCategoria = new ComboBox(); lblFecha = new Label(); dtpFecha = new DateTimePicker();
        btnAgregar = new Button(); btnActualizar = new Button(); btnEliminar = new Button(); btnLimpiar = new Button(); btnDemostracion = new Button();
        dgvRegistros = new DataGridView(); lblEstado = new Label(); lblContador = new Label(); errorProvider = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)dgvRegistros).BeginInit(); ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit(); SuspendLayout();
        pnlEncabezado.BackColor = Color.FromArgb(103, 26, 43); pnlEncabezado.Dock = DockStyle.Top; pnlEncabezado.Height = 110; pnlEncabezado.Controls.AddRange(new Control[] { lblTitulo, lblSubtitulo });
        lblTitulo.AutoSize = true; lblTitulo.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitulo.ForeColor = Color.White; lblTitulo.Location = new Point(27, 18); lblTitulo.Text = "Panel de demostración";
        lblSubtitulo.AutoSize = true; lblSubtitulo.Font = new Font("Segoe UI", 10F); lblSubtitulo.ForeColor = Color.FromArgb(247, 224, 198); lblSubtitulo.Location = new Point(30, 64); lblSubtitulo.Text = "Gestiona registros y comprueba que cada botón funciona.";
        grpDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right; grpDatos.Font = new Font("Segoe UI", 9F, FontStyle.Bold); grpDatos.ForeColor = Color.FromArgb(103, 26, 43); grpDatos.Location = new Point(22, 128); grpDatos.Size = new Size(936, 150); grpDatos.Text = "Datos del registro";
        lblNombre.AutoSize = true; lblNombre.Location = new Point(20, 34); lblNombre.Text = "Nombre o descripción";
        txtNombre.Font = new Font("Segoe UI", 10F); txtNombre.Location = new Point(20, 57); txtNombre.Size = new Size(300, 25);
        lblCategoria.AutoSize = true; lblCategoria.Location = new Point(340, 34); lblCategoria.Text = "Categoría";
        cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList; cmbCategoria.Font = new Font("Segoe UI", 10F); cmbCategoria.Items.AddRange(new object[] { "Módulo", "Función", "Interfaz", "Prueba" }); cmbCategoria.Location = new Point(340, 57); cmbCategoria.Size = new Size(165, 25);
        lblFecha.AutoSize = true; lblFecha.Location = new Point(525, 34); lblFecha.Text = "Fecha";
        dtpFecha.Font = new Font("Segoe UI", 10F); dtpFecha.Format = DateTimePickerFormat.Short; dtpFecha.Location = new Point(525, 57); dtpFecha.Size = new Size(130, 25);
        ConfigurarBoton(btnAgregar, "Agregar", Color.FromArgb(37, 122, 73), new Point(20, 101)); btnAgregar.Click += btnAgregar_Click;
        ConfigurarBoton(btnActualizar, "Actualizar", Color.FromArgb(39, 102, 153), new Point(126, 101)); btnActualizar.Click += btnActualizar_Click;
        ConfigurarBoton(btnEliminar, "Eliminar", Color.FromArgb(174, 53, 53), new Point(232, 101)); btnEliminar.Click += btnEliminar_Click;
        ConfigurarBoton(btnLimpiar, "Limpiar", Color.FromArgb(100, 100, 100), new Point(338, 101)); btnLimpiar.Click += btnLimpiar_Click;
        ConfigurarBoton(btnDemostracion, "▶ Ejecutar demostración", Color.FromArgb(202, 132, 35), new Point(670, 54)); btnDemostracion.Size = new Size(235, 38); btnDemostracion.Click += btnDemostracion_Click;
        grpDatos.Controls.AddRange(new Control[] { lblNombre, txtNombre, lblCategoria, cmbCategoria, lblFecha, dtpFecha, btnAgregar, btnActualizar, btnEliminar, btnLimpiar, btnDemostracion });
        dgvRegistros.AllowUserToAddRows = false; dgvRegistros.AllowUserToDeleteRows = false; dgvRegistros.AllowUserToResizeRows = false; dgvRegistros.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgvRegistros.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgvRegistros.BackgroundColor = Color.White; dgvRegistros.BorderStyle = BorderStyle.None; dgvRegistros.EnableHeadersVisualStyles = false; dgvRegistros.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(103, 26, 43), ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold), SelectionBackColor = Color.FromArgb(103, 26, 43) }; dgvRegistros.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.FromArgb(249, 246, 241) }; dgvRegistros.Location = new Point(22, 296); dgvRegistros.MultiSelect = false; dgvRegistros.ReadOnly = true; dgvRegistros.RowHeadersVisible = false; dgvRegistros.RowTemplate.Height = 30; dgvRegistros.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvRegistros.Size = new Size(936, 220); dgvRegistros.SelectionChanged += dgvRegistros_SelectionChanged;
        dgvRegistros.Columns.Add(CrearColumna("Id", "ID", 12)); dgvRegistros.Columns.Add(CrearColumna("Nombre", "NOMBRE / DESCRIPCIÓN", 36)); dgvRegistros.Columns.Add(CrearColumna("Categoria", "CATEGORÍA", 20)); var fecha = CrearColumna("Fecha", "FECHA", 18); fecha.DefaultCellStyle.Format = "dd/MM/yyyy"; dgvRegistros.Columns.Add(fecha); dgvRegistros.Columns.Add(CrearColumna("Estado", "ESTADO", 18));
        lblEstado.Anchor = AnchorStyles.Bottom | AnchorStyles.Left; lblEstado.AutoSize = true; lblEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblEstado.ForeColor = Color.FromArgb(40, 103, 62); lblEstado.Location = new Point(23, 535);
        lblContador.Anchor = AnchorStyles.Bottom | AnchorStyles.Right; lblContador.AutoSize = true; lblContador.Font = new Font("Segoe UI", 9F, FontStyle.Bold); lblContador.ForeColor = Color.DimGray; lblContador.Location = new Point(875, 538);
        AutoScaleMode = AutoScaleMode.Font; BackColor = Color.FromArgb(247, 244, 237); ClientSize = new Size(980, 570); Controls.AddRange(new Control[] { lblContador, lblEstado, dgvRegistros, grpDatos, pnlEncabezado }); MinimumSize = new Size(800, 600); Name = "Form1"; StartPosition = FormStartPosition.CenterScreen; Text = "Demostración - DataGridView"; Load += Form1_Load;
        ((System.ComponentModel.ISupportInitialize)dgvRegistros).EndInit(); ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit(); ResumeLayout(false); PerformLayout();
    }
    private static DataGridViewTextBoxColumn CrearColumna(string propiedad, string texto, float ancho) => new() { DataPropertyName = propiedad, HeaderText = texto, FillWeight = ancho };
    private static void ConfigurarBoton(Button boton, string texto, Color color, Point ubicacion) { boton.BackColor = color; boton.Cursor = Cursors.Hand; boton.FlatAppearance.BorderSize = 0; boton.FlatStyle = FlatStyle.Flat; boton.ForeColor = Color.White; boton.Location = ubicacion; boton.Size = new Size(96, 30); boton.Text = texto; boton.UseVisualStyleBackColor = false; }
}
