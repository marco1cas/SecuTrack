using SecuTrack.Entities;

namespace SecuTrack.Forms;

[System.ComponentModel.DesignerCategory("")]
public class FormEvidencia : FormRegistroBase<Evidencia>
{
    private readonly TextBox txtHashSha256 = new() { Location = new Point(0, 20), Width = 300 };
    private readonly TextBox txtRutaArchivo = new() { Location = new Point(0, 70), Width = 220, ReadOnly = true };
    private readonly Button btnBuscar = new() { Text = "Examinar...", Location = new Point(230, 68), Width = 70 };

    protected override void InicializarCamposExtra()
    {
        btnBuscar.Click += (s, e) =>
        {
            using var dialog = new OpenFileDialog { Title = "Seleccione la evidencia" };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtRutaArchivo.Text = dialog.FileName;
            }
        };

        pnlCamposExtra.Controls.Add(new Label { Text = "Hash SHA-256:", Location = new Point(0, 0) });
        pnlCamposExtra.Controls.Add(txtHashSha256);
        pnlCamposExtra.Controls.Add(new Label { Text = "Archivo de Evidencia:", Location = new Point(0, 50) });
        pnlCamposExtra.Controls.Add(txtRutaArchivo);
        pnlCamposExtra.Controls.Add(btnBuscar);
    }
    protected override void CargarCamposExtra(Evidencia e)
    {
        txtHashSha256.Text = e.HashSha256;
        txtObservaciones.Text = e.RutaArchivo;
    }
    public override Evidencia CrearEntidad()
    {
        var e = base.CrearEntidad();
        e.HashSha256 = txtHashSha256.Text.Trim();
        e.RutaArchivo = txtRutaArchivo.Text.Trim();
        return e;
    }
}