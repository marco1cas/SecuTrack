using SecuTrack.Entities;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormAlerta : FormRegistroBase<Alerta>
{
    private readonly TextBox txtFuente = new() { Location = new Point(0, 20), Width = 300 };

    protected override void InicializarCamposExtra()
    {
        pnlCamposExtra.Controls.Add(new Label { Text = "Fuente de la alerta:", Location = new Point(0, 0) });
        pnlCamposExtra.Controls.Add(txtFuente);
    }
    protected override void CargarCamposExtra(Alerta e)
    {
        txtFuente.Text = e.Fuente;
    }
    public override Alerta CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.Fuente = txtFuente.Text.Trim();
        return e;
    }
}