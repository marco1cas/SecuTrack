using SecuTrack.Entities;
using SecuTrack.Enums;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormRegistroBase<T> : Form
    where T : RegistroSeguridad, new()
{
    protected TextBox txtTitulo = new() { Dock = DockStyle.Fill };
    protected ComboBox cmbSeveridad = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    protected ComboBox cmbEstado = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
    protected DateTimePicker dtpFecha = new() { Dock = DockStyle.Fill };
    protected TextBox txtObservaciones = new() { Dock = DockStyle.Fill, Multiline = true, Height = 50 };
    protected Panel pnlCamposExtra = new() { Dock = DockStyle.Top, Height = 160 };
    protected Button btnGuardar = new() { Text = "Guardar", Width = 100 };
    protected Button btnCancelar = new() { Text = "Cancelar", Width = 100 };

    protected FormRegistroBase()
    {
        Text = $"Registro de {typeof(T).Name}";
        ClientSize = new Size(420, 520);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;

        var tabla = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            Padding = new Padding(10)
        };
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        tabla.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AgregarFila(tabla, "Título:", txtTitulo);
        AgregarFila(tabla, "Severidad:", cmbSeveridad);
        AgregarFila(tabla, "Estado:", cmbEstado);
        AgregarFila(tabla, "Fecha:", dtpFecha);
        AgregarFila(tabla, "Observaciones:", txtObservaciones);

        cmbSeveridad.DataSource = Enum.GetValues(typeof(Severidad));
        cmbEstado.DataSource = Enum.GetValues(typeof(EstadoRegistro));

        var pnlBotones = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(10)
        };
        pnlBotones.Controls.Add(btnCancelar);
        pnlBotones.Controls.Add(btnGuardar);

        // Orden de agregado: el último queda arriba del todo
        Controls.Add(pnlBotones);
        Controls.Add(pnlCamposExtra);
        Controls.Add(tabla);

        btnGuardar.Click += (s, e) =>
        {
            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                MessageBox.Show("El título es obligatorio.", "Validación");
                return;
            }
            DialogResult = DialogResult.OK;
        };
        btnCancelar.Click += (s, e) => DialogResult = DialogResult.Cancel;

        InicializarCamposExtra();
    }

    private static void AgregarFila(TableLayoutPanel tabla, string texto, Control control)
    {
        var etiqueta = new Label
        {
            Text = texto,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(3, 8, 3, 8)
        };
        tabla.Controls.Add(etiqueta);
        tabla.Controls.Add(control);
    }
    public void Cargar(T e)
    {
        Text = $"Editar {typeof(T).Name}";
        txtTitulo.Text = e.Titulo;
        cmbSeveridad.SelectedItem = e.Severidad;
        cmbEstado.SelectedItem = e.Estado;
        dtpFecha.Value = e.FechaRegistro;
        txtObservaciones.Text = e.Observaciones;
        CargarCamposExtra(e);

    }
    protected virtual void CargarCamposExtra(T e) { }
    protected virtual void InicializarCamposExtra() { }

    public virtual T CrearEntidad() => new T
    {
        Titulo = txtTitulo.Text.Trim(),
        Severidad = (Severidad)cmbSeveridad.SelectedItem!,
        Estado = (EstadoRegistro)cmbEstado.SelectedItem!,
        FechaRegistro = dtpFecha.Value,
        Observaciones = txtObservaciones.Text.Trim()
    };
}