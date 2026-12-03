using SecuTrack.Entities;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormAccionContencion : FormRegistroBase<AccionContencion>
{
    private readonly TextBox txtMedida = new() { Location = new Point(0, 20), Width = 300, Multiline = true, Height = 60 };

    protected override void InicializarCamposExtra()
    {
        pnlCamposExtra.Controls.Add(new Label { Text = "Medida de contención:", Location = new Point(0, 0) });
        pnlCamposExtra.Controls.Add(txtMedida);
    }
    protected override void CargarCamposExtra(AccionContencion e)
    {
        txtMedida.Text = e.Medida;
    }
    public override AccionContencion CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.Medida = txtMedida.Text.Trim();
        return e;
    }
}