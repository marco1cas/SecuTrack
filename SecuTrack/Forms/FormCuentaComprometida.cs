using SecuTrack.Entities;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormCuentaComprometida : FormRegistroBase<CuentaComprometida>
{
    private readonly TextBox txtCuenta = new() { Location = new Point(0, 20), Width = 300 };

    protected override void InicializarCamposExtra()
    {
        pnlCamposExtra.Controls.Add(new Label { Text = "Cuenta afectada:", Location = new Point(0, 0) });
        pnlCamposExtra.Controls.Add(txtCuenta);
    }
    protected override void CargarCamposExtra(CuentaComprometida e)
    {
        txtCuenta.Text = e.CuentaAfectada;
    }
    public override CuentaComprometida CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.CuentaAfectada = txtCuenta.Text.Trim();
        return e;
    }
}