using SecuTrack.Entities;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormLeccionCierre : FormRegistroBase<LeccionCierre>
{
    private readonly TextBox txtCausa = new() { Location = new Point(0, 20), Width = 300, Multiline = true, Height = 60 };

    protected override void InicializarCamposExtra()
    {
        pnlCamposExtra.Controls.Add(new Label { Text = "Causa raíz:", Location = new Point(0, 0) });
        pnlCamposExtra.Controls.Add(txtCausa);
    }
    protected override void CargarCamposExtra(LeccionCierre e)
    {
        txtCausa.Text = e.CausaRaiz;
    }

    public override LeccionCierre CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.CausaRaiz = txtCausa.Text.Trim();
        return e;
    }
}