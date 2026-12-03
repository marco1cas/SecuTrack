using SecuTrack.Entities;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormIoc : FormRegistroBase<Ioc>
{
    private readonly ComboBox cmbTipoIoc = new() { Location = new Point(0, 20), Width = 300, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox txtValor = new() { Location = new Point(0, 70), Width = 300 };

    protected override void InicializarCamposExtra()
    {
        cmbTipoIoc.Items.AddRange(new object[] { "Dirección IP", "Dominio", "Hash MD5", "Hash SHA256", "URL Maliciosa" });
        cmbTipoIoc.SelectedIndex = 0;

        pnlCamposExtra.Controls.Add(new Label { Text = "Tipo de IoC:", Location = new Point(0, 0) });
        pnlCamposExtra.Controls.Add(cmbTipoIoc);
        pnlCamposExtra.Controls.Add(new Label { Text = "Valor del Indicador:", Location = new Point(0, 50) });
        pnlCamposExtra.Controls.Add(txtValor);
    }
    protected override void CargarCamposExtra(Ioc e)
    {
        txtTitulo.Text = e.TipoIoc;
        cmbTipoIoc.Text = e.Valor;
    }

    public override Ioc CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.TipoIoc = cmbTipoIoc.SelectedItem?.ToString() ?? "";
        e.Valor = txtValor.Text.Trim();
        return e;
    }
}