using System.Text;

namespace Contactos;

public partial class Form1 : Form
{
    private readonly ListaEnlazadaSimple<Contacto> contactos = new();
    private Contacto? seleccionado;
    public Form1()
    {
        InitializeComponent();
        dgvContactos.Columns.Add("Nombre", "Nombre");
        dgvContactos.Columns.Add("Telefono", "Teléfono");
        ActualizarGrid();
    }
    private void btnAgregar_Click(object? sender, EventArgs e)
    {
        if (!LeerContacto(out var contacto)) return;
        contactos.Agregar(contacto); ActualizarGrid(); LimpiarFormulario();
    }
    private void btnEditar_Click(object? sender, EventArgs e)
    {
        if (seleccionado is null) { Aviso("Selecciona un contacto de la tabla para editarlo."); return; }
        if (!LeerContacto(out var actualizado)) return;
        seleccionado.Nombre = actualizado.Nombre; seleccionado.Telefono = actualizado.Telefono;
        ActualizarGrid(); LimpiarFormulario();
    }
    private void btnEliminar_Click(object? sender, EventArgs e)
    {
        if (seleccionado is null) { Aviso("Selecciona un contacto de la tabla para eliminarlo."); return; }
        if (MessageBox.Show($"¿Eliminar a {seleccionado.Nombre}?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
        contactos.Eliminar(seleccionado); ActualizarGrid(); LimpiarFormulario();
    }
    private void btnLimpiar_Click(object? sender, EventArgs e) => LimpiarFormulario();
    private void btnBuscar_Click(object? sender, EventArgs e) => ActualizarGrid(txtBuscar.Text);
    private void btnMostrarTodos_Click(object? sender, EventArgs e) { txtBuscar.Clear(); ActualizarGrid(); }
    private void txtBuscar_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter) { ActualizarGrid(txtBuscar.Text); e.SuppressKeyPress = true; }
    }
    private void dgvContactos_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvContactos.SelectedRows.Count == 0 || dgvContactos.SelectedRows[0].Tag is not Contacto contacto) return;
        seleccionado = contacto; txtNombre.Text = contacto.Nombre; txtTelefono.Text = contacto.Telefono;
    }
    private void btnImportar_Click(object? sender, EventArgs e)
    {
        using var dialogo = new OpenFileDialog { Filter = "Archivos CSV (*.csv)|*.csv|Todos los archivos (*.*)|*.*", Title = "Importar contactos" };
        if (dialogo.ShowDialog() != DialogResult.OK) return;
        var importados = 0;
        try
        {
            foreach (var linea in File.ReadLines(dialogo.FileName, Encoding.UTF8))
            {
                var datos = SepararCsv(linea);
                if (datos.Count < 2 || datos[0].Trim().Equals("Nombre", StringComparison.OrdinalIgnoreCase)) continue;
                if (string.IsNullOrWhiteSpace(datos[0]) || string.IsNullOrWhiteSpace(datos[1])) continue;
                contactos.Agregar(new Contacto(datos[0].Trim(), datos[1].Trim())); importados++;
            }
            ActualizarGrid(); Aviso($"Se importaron {importados} contacto(s).");
        }
        catch (Exception ex) { Error($"No se pudo importar el archivo.\n{ex.Message}"); }
    }
    private void btnExportar_Click(object? sender, EventArgs e)
    {
        if (contactos.Cantidad == 0) { Aviso("No hay contactos para exportar."); return; }
        using var dialogo = new SaveFileDialog { Filter = "Archivos CSV (*.csv)|*.csv", FileName = "contactos.csv", Title = "Exportar contactos" };
        if (dialogo.ShowDialog() != DialogResult.OK) return;
        try
        {
            using var archivo = new StreamWriter(dialogo.FileName, false, new UTF8Encoding(true));
            archivo.WriteLine("Nombre,Teléfono");
            foreach (var contacto in contactos) archivo.WriteLine($"{Csv(contacto.Nombre)},{Csv(contacto.Telefono)}");
            Aviso("Contactos exportados correctamente.");
        }
        catch (Exception ex) { Error($"No se pudo exportar el archivo.\n{ex.Message}"); }
    }
    private bool LeerContacto(out Contacto contacto)
    {
        contacto = null!;
        if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtTelefono.Text)) { Aviso("Captura el nombre y el teléfono."); return false; }
        contacto = new Contacto(txtNombre.Text.Trim(), txtTelefono.Text.Trim()); return true;
    }
    private void ActualizarGrid(string? filtro = null)
    {
        filtro ??= txtBuscar.Text; var porNombre = cboCriterio.SelectedIndex == 0;
        dgvContactos.Rows.Clear();
        foreach (var contacto in contactos)
        {
            var valor = porNombre ? contacto.Nombre : contacto.Telefono;
            if (!string.IsNullOrWhiteSpace(filtro) && !valor.Contains(filtro, StringComparison.OrdinalIgnoreCase)) continue;
            dgvContactos.Rows[dgvContactos.Rows.Add(contacto.Nombre, contacto.Telefono)].Tag = contacto;
        }
        lblTotal.Text = $"Total: {contactos.Cantidad}";
    }
    private void LimpiarFormulario() { seleccionado = null; txtNombre.Clear(); txtTelefono.Clear(); dgvContactos.ClearSelection(); txtNombre.Focus(); }
    private static void Aviso(string texto) => MessageBox.Show(texto, "Contactos", MessageBoxButtons.OK, MessageBoxIcon.Information);
    private static void Error(string texto) => MessageBox.Show(texto, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
    private static string Csv(string valor) => $"\"{valor.Replace("\"", "\"\"")}\"";
    private static List<string> SepararCsv(string linea)
    {
        var resultado = new List<string>(); var actual = new StringBuilder(); var comillas = false;
        for (var i = 0; i < linea.Length; i++)
            if (linea[i] == '"') { if (comillas && i + 1 < linea.Length && linea[i + 1] == '"') { actual.Append('"'); i++; } else comillas = !comillas; }
            else if (linea[i] == ',' && !comillas) { resultado.Add(actual.ToString()); actual.Clear(); }
            else actual.Append(linea[i]);
        resultado.Add(actual.ToString()); return resultado;
    }
}
