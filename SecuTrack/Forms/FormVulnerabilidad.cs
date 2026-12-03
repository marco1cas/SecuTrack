using SecuTrack.Entities;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormVulnerabilidad : FormRegistroBase<Vulnerabilidad>
{
    private readonly TextBox txtCve = new() { Location = new Point(0, 20), Width = 300 };

    protected override void InicializarCamposExtra()
    {
        pnlCamposExtra.Controls.Add(new Label { Text = "Código CVE:", Location = new Point(0, 0) });
        pnlCamposExtra.Controls.Add(txtCve);
    }
    protected override void CargarCamposExtra(Vulnerabilidad e)
    {
        txtCve.Text = e.CodigoCve;
    }

    public override Vulnerabilidad CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.CodigoCve = txtCve.Text.Trim();
        return e;
    }
}