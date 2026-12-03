using SecuTrack.Entities;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormActivo : FormRegistroBase<Activo>
{
    private readonly ComboBox cmbTipoActivo = new() { Location = new Point(0, 20), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtIpHost = new() { Location = new Point(0, 70), Width = 300 };

    protected override void InicializarCamposExtra()
    {
        cmbTipoActivo.Items.AddRange(new object[] { "Servidor", "Computadora", "Router", "Base de Datos", "Software" });
        cmbTipoActivo.SelectedIndex = 0;

        pnlCamposExtra.Controls.Add(new Label { Text = "Tipo de Activo:", Location = new Point(0, 0) });
        pnlCamposExtra.Controls.Add(cmbTipoActivo);
        pnlCamposExtra.Controls.Add(new Label { Text = "IP / Host:", Location = new Point(0, 50) });
        pnlCamposExtra.Controls.Add(txtIpHost);
    }
    protected override void CargarCamposExtra(Activo e)
    {
        cmbTipoActivo.Text = e.TipoActivo;
        txtIpHost.Text = e.IpHost;
    }
    public override Activo CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.TipoActivo = cmbTipoActivo.SelectedItem?.ToString() ?? "";
        e.IpHost = txtIpHost.Text.Trim();
        return e;
    }
}