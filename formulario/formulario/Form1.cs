using System.ComponentModel;

namespace formulario;

public partial class Form1 : Form
{
    private readonly BindingList<Registro> registros = new();
    private int siguienteId = 1;

    public Form1() => InitializeComponent();

    private void Form1_Load(object? sender, EventArgs e)
    {
        cmbCategoria.SelectedIndex = 0;
        dgvRegistros.AutoGenerateColumns = false;
        dgvRegistros.DataSource = registros;
        ActualizarEstado("Listo para registrar información.");
    }

    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        if (!DatosValidos()) return;
        registros.Add(new Registro { Id = siguienteId++, Nombre = txtNombre.Text.Trim(), Categoria = cmbCategoria.Text, Fecha = dtpFecha.Value.Date, Estado = "Activo" });
        LimpiarCampos();
        ActualizarEstado("Registro agregado correctamente.");
    }

    private void btnActualizar_Click(object? sender, EventArgs e)
    {
        if (dgvRegistros.CurrentRow?.DataBoundItem is not Registro registro || !DatosValidos()) return;
        registro.Nombre = txtNombre.Text.Trim();
        registro.Categoria = cmbCategoria.Text;
        registro.Fecha = dtpFecha.Value.Date;
        dgvRegistros.Refresh();
        ActualizarEstado("Registro actualizado correctamente.");
    }

    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (dgvRegistros.CurrentRow?.DataBoundItem is not Registro registro) return;
        registros.Remove(registro);
        LimpiarCampos();
        ActualizarEstado("Registro eliminado correctamente.");
    }

    private void btnLimpiar_Click(object? sender, EventArgs e)
    {
        LimpiarCampos();
        dgvRegistros.ClearSelection();
        ActualizarEstado("Campos limpios. Puedes crear un nuevo registro.");
    }

    private void btnDemostracion_Click(object? sender, EventArgs e)
    {
        registros.Clear();
        siguienteId = 1;
        AgregarEjemplo("Baraja", "Módulo", DateTime.Today.AddDays(-2), "Verificado");
        AgregarEjemplo("Cartón de juego", "Función", DateTime.Today.AddDays(-1), "Verificado");
        AgregarEjemplo("DataGridView", "Interfaz", DateTime.Today, "Activo");
        LimpiarCampos();
        ActualizarEstado("Demostración ejecutada: se cargaron 3 registros de ejemplo.");
    }

    private void dgvRegistros_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvRegistros.CurrentRow?.DataBoundItem is not Registro registro) return;
        txtNombre.Text = registro.Nombre;
        cmbCategoria.Text = registro.Categoria;
        dtpFecha.Value = registro.Fecha;
        btnActualizar.Enabled = true;
        btnEliminar.Enabled = true;
    }

    private bool DatosValidos()
    {
        if (!String.IsNullOrWhiteSpace(txtNombre.Text)) return true;
        errorProvider.SetError(txtNombre, "Escribe un nombre o descripción.");
        txtNombre.Focus();
        return false;
    }

    private void LimpiarCampos()
    {
        txtNombre.Clear();
        cmbCategoria.SelectedIndex = 0;
        dtpFecha.Value = DateTime.Today;
        errorProvider.SetError(txtNombre, String.Empty);
        btnActualizar.Enabled = false;
        btnEliminar.Enabled = false;
        txtNombre.Focus();
    }

    private void AgregarEjemplo(string nombre, string categoria, DateTime fecha, string estado) => registros.Add(new Registro { Id = siguienteId++, Nombre = nombre, Categoria = categoria, Fecha = fecha, Estado = estado });

    private void ActualizarEstado(string mensaje)
    {
        lblEstado.Text = mensaje;
        lblContador.Text = registros.Count + (registros.Count == 1 ? " registro" : " registros");
    }

    private sealed class Registro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = String.Empty;
        public string Categoria { get; set; } = String.Empty;
        public DateTime Fecha { get; set; }
        public string Estado { get; set; } = String.Empty;
    }
}
