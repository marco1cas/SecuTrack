using SecuTrack.Entities;
using SecuTrack.Enums;
using SecuTrack.Services;
using SecuTrack.Utils;

namespace SecuTrack.Forms;

public partial class FormPrincipal : Form
{
    private readonly Dictionary<string, (Action<int> Editar, Action<int> Eliminar)> _modulos = new();
    private readonly AppServices _svc;
    public FormPrincipal(AppServices svc)
    {
        InitializeComponent();
        _svc = svc;
    }

    private void FormPrincipal_Load(object sender, EventArgs e)
    {
        label1.Text = $"{Sesion.UsuarioActual!.Nombre} ({Sesion.UsuarioActual.Rol})";

        var acciones = new Dictionary<string, Action>
        {
            ["Inicio"] = RefrescarGrilla,
            ["Incidentes"] = () => Abrir(_svc.Incidentes, new FormIncidente()),
            ["Alertas"] = () => Abrir(_svc.Alertas, new FormAlerta()),
            ["Activos"] = () => Abrir(_svc.Activos, new FormActivo()),
            ["Ioc"] = () => Abrir(_svc.Iocs, new FormIoc()),
            ["Evidencias"] = () => Abrir(_svc.Evidencias, new FormEvidencia()),
            ["Contencion"] = () => Abrir(_svc.Contenciones, new FormAccionContencion()),
            ["Vulnerabilidades"] = () => Abrir(_svc.Vulnerabilidades, new FormVulnerabilidad()),
            ["Cuentas"] = () => Abrir(_svc.Cuentas, new FormCuentaComprometida()),
            ["Escalamientos"] = () => Abrir(_svc.Escalamientos, new FormEscalamiento()),
            ["Lecciones"] = () => Abrir(_svc.Lecciones, new FormLeccionCierre()),
            ["Perfil"] = () => MessageBox.Show(
                                        $"Usuario: {Sesion.UsuarioActual!.Username}\nRol: {Sesion.UsuarioActual.Rol}",
                                        "Perfil"),
            ["Salir"] = Close
        };

        foreach (var item in menuStrip1.Items.OfType<ToolStripMenuItem>())
        {
            var texto = item.Text.Replace("&", "").Trim();
            if (acciones.TryGetValue(texto, out var accion))
                item.Click += (s, a) => accion();
        }

        // Editar y eliminar: una entrada por tipo de registro
        _modulos["Incidente"] = (id => Editar(_svc.Incidentes, new FormIncidente(), id), id => Eliminar(_svc.Incidentes, id));
        _modulos["Alerta"] = (id => Editar(_svc.Alertas, new FormAlerta(), id), id => Eliminar(_svc.Alertas, id));
        _modulos["Activo"] = (id => Editar(_svc.Activos, new FormActivo(), id), id => Eliminar(_svc.Activos, id));
        _modulos["Ioc"] = (id => Editar(_svc.Iocs, new FormIoc(), id), id => Eliminar(_svc.Iocs, id));
        _modulos["Evidencia"] = (id => Editar(_svc.Evidencias, new FormEvidencia(), id), id => Eliminar(_svc.Evidencias, id));
        _modulos["AccionContencion"] = (id => Editar(_svc.Contenciones, new FormAccionContencion(), id), id => Eliminar(_svc.Contenciones, id));
        _modulos["Vulnerabilidad"] = (id => Editar(_svc.Vulnerabilidades, new FormVulnerabilidad(), id), id => Eliminar(_svc.Vulnerabilidades, id));
        _modulos["CuentaComprometida"] = (id => Editar(_svc.Cuentas, new FormCuentaComprometida(), id), id => Eliminar(_svc.Cuentas, id));
        _modulos["Escalamiento"] = (id => Editar(_svc.Escalamientos, new FormEscalamiento(), id), id => Eliminar(_svc.Escalamientos, id));
        _modulos["LeccionCierre"] = (id => Editar(_svc.Lecciones, new FormLeccionCierre(), id), id => Eliminar(_svc.Lecciones, id));


        dataGridView1.CellDoubleClick += (s, a) => { if (a.RowIndex >= 0) EditarSeleccionado(); };
        dataGridView1.AllowUserToDeleteRows = false;

        var menuContextual = new ContextMenuStrip();
        menuContextual.Items.Add("Editar", null, (s, a) => EditarSeleccionado());
        menuContextual.Items.Add("Eliminar", null, (s, a) => EliminarSeleccionado());
        dataGridView1.ContextMenuStrip = menuContextual;

        // El clic derecho selecciona la fila sobre la que se hizo clic
        dataGridView1.CellMouseDown += (s, a) =>
        {
            if (a.Button == MouseButtons.Right && a.RowIndex >= 0)
            {
                dataGridView1.ClearSelection();
                dataGridView1.Rows[a.RowIndex].Selected = true;
                dataGridView1.CurrentCell = dataGridView1.Rows[a.RowIndex].Cells[0];
            }
        };

        // Tecla Supr también elimina
        dataGridView1.KeyDown += (s, a) =>
        {
            if (a.KeyCode == Keys.Delete) EliminarSeleccionado();
        };
        label1.Visible = false; 
        menuStrip1.Items.Add(new ToolStripLabel(label1.Text)
        {
            Alignment = ToolStripItemAlignment.Right
        });

        AplicarTemaOscuro();
        RefrescarGrilla();
    }
    private (string Tipo, int Id)? FilaSeleccionada()
    {
        var fila = dataGridView1.CurrentRow;
        var tipo = fila?.Cells["Tipo"].Value?.ToString();
        var id = fila?.Cells["Id"].Value;
        if (tipo is null || id is null) return null;
        return (tipo, Convert.ToInt32(id));
    }

    private void EditarSeleccionado()
    {
        var f = FilaSeleccionada();
        if (f is null)
        {
            MessageBox.Show("Selecciona un registro en la tabla.", "Editar");
            return;
        }
        if (_modulos.TryGetValue(f.Value.Tipo, out var m)) m.Editar(f.Value.Id);
    }

    private void EliminarSeleccionado()
    {
        if (!Sesion.EsAdministrador)
        {
            MessageBox.Show("Solo el administrador puede eliminar.", "Permiso denegado");
            return;
        }
        var f = FilaSeleccionada();
        if (f is null)
        {
            MessageBox.Show("Selecciona un registro en la tabla.", "Eliminar");
            return;
        }
        if (MessageBox.Show("¿Eliminar este registro?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

        if (_modulos.TryGetValue(f.Value.Tipo, out var m)) m.Eliminar(f.Value.Id);
    }

    private void Editar<T>(IRegistroService<T> servicio, FormRegistroBase<T> form, int id)
        where T : RegistroSeguridad, new()
    {
        var original = servicio.ObtenerPorId(id);
        if (original is null) return;

        using (form)
        {
            form.Cargar(original);
            if (form.ShowDialog(this) != DialogResult.OK) return;

            var nuevo = form.CrearEntidad();
            nuevo.Id = original.Id;
            nuevo.RegistradoPor = original.RegistradoPor;
            servicio.Actualizar(nuevo);
            RefrescarGrilla();
        }
    }

    private void Eliminar<T>(IRegistroService<T> servicio, int id)
        where T : RegistroSeguridad
    {
        servicio.Eliminar(id);
        RefrescarGrilla();
    }
    private void AplicarTemaOscuro()
    {
        this.BackColor = Color.FromArgb(30, 30, 30);
        label1.ForeColor = Color.White;

        menuStrip1.BackColor = Color.FromArgb(20, 20, 20);
        menuStrip1.ForeColor = Color.White;
        menuStrip1.Renderer = new ToolStripProfessionalRenderer(new DarkColorTable());

        dataGridView1.BackgroundColor = Color.FromArgb(30, 30, 30);
        dataGridView1.GridColor = Color.FromArgb(60, 60, 60);
        dataGridView1.EnableHeadersVisualStyles = false;


        dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 20, 20);
        dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);


        dataGridView1.DefaultCellStyle.BackColor = Color.FromArgb(40, 40, 40);
        dataGridView1.DefaultCellStyle.ForeColor = Color.White;
        dataGridView1.DefaultCellStyle.SelectionBackColor = Color.FromArgb(0, 120, 215); // Azul Windows
        dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;

        dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(35, 35, 35);
    }
    private class DarkColorTable : ProfessionalColorTable
    {
        public override Color MenuItemSelected => Color.FromArgb(50, 50, 50);
        public override Color MenuItemBorder => Color.FromArgb(50, 50, 50);
        public override Color MenuBorder => Color.FromArgb(20, 20, 20);
        public override Color MenuItemSelectedGradientBegin => Color.FromArgb(50, 50, 50);
        public override Color MenuItemSelectedGradientEnd => Color.FromArgb(50, 50, 50);
        public override Color MenuItemPressedGradientBegin => Color.FromArgb(20, 20, 20);
        public override Color MenuItemPressedGradientEnd => Color.FromArgb(20, 20, 20);
        public override Color ToolStripDropDownBackground => Color.FromArgb(40, 40, 40);
        public override Color ImageMarginGradientBegin => Color.FromArgb(40, 40, 40);
        public override Color ImageMarginGradientMiddle => Color.FromArgb(40, 40, 40);
        public override Color ImageMarginGradientEnd => Color.FromArgb(40, 40, 40);
    }

    private void Abrir<T>(IRegistroService<T> servicio, FormRegistroBase<T> form)
        where T : RegistroSeguridad, new()
    {
        using (form)
        {
            if (form.ShowDialog(this) != DialogResult.OK) return;

            var entidad = form.CrearEntidad();
            entidad.RegistradoPor = Sesion.UsuarioActual!.Username;
            servicio.Registrar(entidad);
            RefrescarGrilla();
        }
    }

    public void RefrescarGrilla()
    {
        var datos = _svc.Consolidado.ObtenerConsolidado()
            .Select(r => new
            {
                Tipo = r.GetType().Name,
                r.Id,
                r.Titulo,
                Severidad = r.Severidad.ToString(),
                Estado = r.Estado.ToString(),
                r.FechaRegistro,
                r.RegistradoPor
            })
            .ToList();

        dataGridView1.DataSource = datos;
    }

}