using SecuTrack.Entities;

namespace SecuTrack.Forms;

public class FormIncidente : FormRegistroBase<Incidente>
{
    private readonly TextBox _txtTipo = new() { Location = new Point(0, 10), Width = 300 };
    private readonly TextBox _txtActivo = new() { Location = new Point(0, 50), Width = 300 };

    protected override void InicializarCamposExtra()
    {
        pnlCamposExtra.Controls.Add(new Label { Text = "Tipo incidente:", Location = new Point(0, -5) });
        pnlCamposExtra.Controls.Add(_txtTipo);
        pnlCamposExtra.Controls.Add(new Label { Text = "Activo afectado:", Location = new Point(0, 30) });
        pnlCamposExtra.Controls.Add(_txtActivo);
    }
    protected override void CargarCamposExtra(Incidente e)
    {
        _txtTipo.Text = e.TipoIncidente;
        _txtActivo.Text = e.ActivoAfectado;
    }
    public override Incidente CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.TipoIncidente = _txtTipo.Text.Trim();
        e.ActivoAfectado = _txtActivo.Text.Trim();
        return e;
    }
}