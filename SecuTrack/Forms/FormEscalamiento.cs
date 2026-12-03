using SecuTrack.Entities;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormEscalamiento : FormRegistroBase<Escalamiento>
{
    private readonly TextBox txtDestino = new() { Location = new Point(0, 20), Width = 300 };

    protected override void InicializarCamposExtra()
    {
        pnlCamposExtra.Controls.Add(new Label { Text = "Destino del escalamiento:", Location = new Point(0, 0) });
        pnlCamposExtra.Controls.Add(txtDestino);
    }
    protected override void CargarCamposExtra(Escalamiento e)
    {
         txtDestino.Text = e.Destino;
    }
    public override Escalamiento CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.Destino = txtDestino.Text.Trim();
        return e;
    }
}