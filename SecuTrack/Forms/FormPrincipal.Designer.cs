namespace SecuTrack.Forms
{
    partial class FormPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            inicioToolStripMenuItem = new ToolStripMenuItem();
            incidentesToolStripMenuItem = new ToolStripMenuItem();
            alertasToolStripMenuItem = new ToolStripMenuItem();
            activosToolStripMenuItem = new ToolStripMenuItem();
            iocToolStripMenuItem = new ToolStripMenuItem();
            evidenciasToolStripMenuItem = new ToolStripMenuItem();
            contencionToolStripMenuItem = new ToolStripMenuItem();
            vulnerabilidadesToolStripMenuItem = new ToolStripMenuItem();
            cuentasToolStripMenuItem = new ToolStripMenuItem();
            escalamientosToolStripMenuItem = new ToolStripMenuItem();
            leccionesToolStripMenuItem = new ToolStripMenuItem();
            perfilToolStripMenuItem = new ToolStripMenuItem();
            salirToolStripMenuItem = new ToolStripMenuItem();
            label1 = new Label();
            dataGridView1 = new DataGridView();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { inicioToolStripMenuItem, incidentesToolStripMenuItem, alertasToolStripMenuItem, activosToolStripMenuItem, iocToolStripMenuItem, evidenciasToolStripMenuItem, contencionToolStripMenuItem, vulnerabilidadesToolStripMenuItem, cuentasToolStripMenuItem, escalamientosToolStripMenuItem, leccionesToolStripMenuItem, perfilToolStripMenuItem, salirToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1184, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // inicioToolStripMenuItem
            // 
            inicioToolStripMenuItem.Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            inicioToolStripMenuItem.Name = "inicioToolStripMenuItem";
            inicioToolStripMenuItem.Size = new Size(61, 20);
            inicioToolStripMenuItem.Text = "Inicio";
            // 
            // incidentesToolStripMenuItem
            // 
            incidentesToolStripMenuItem.Name = "incidentesToolStripMenuItem";
            incidentesToolStripMenuItem.Size = new Size(73, 20);
            incidentesToolStripMenuItem.Text = "Incidentes";
            // 
            // alertasToolStripMenuItem
            // 
            alertasToolStripMenuItem.Name = "alertasToolStripMenuItem";
            alertasToolStripMenuItem.Size = new Size(55, 20);
            alertasToolStripMenuItem.Text = "Alertas";
            // 
            // activosToolStripMenuItem
            // 
            activosToolStripMenuItem.Name = "activosToolStripMenuItem";
            activosToolStripMenuItem.Size = new Size(58, 20);
            activosToolStripMenuItem.Text = "Activos";
            // 
            // iocToolStripMenuItem
            // 
            iocToolStripMenuItem.Name = "iocToolStripMenuItem";
            iocToolStripMenuItem.Size = new Size(35, 20);
            iocToolStripMenuItem.Text = "Ioc";
            // 
            // evidenciasToolStripMenuItem
            // 
            evidenciasToolStripMenuItem.Name = "evidenciasToolStripMenuItem";
            evidenciasToolStripMenuItem.Size = new Size(74, 20);
            evidenciasToolStripMenuItem.Text = "Evidencias";
            // 
            // contencionToolStripMenuItem
            // 
            contencionToolStripMenuItem.Name = "contencionToolStripMenuItem";
            contencionToolStripMenuItem.Size = new Size(81, 20);
            contencionToolStripMenuItem.Text = "Contencion";
            // 
            // vulnerabilidadesToolStripMenuItem
            // 
            vulnerabilidadesToolStripMenuItem.Name = "vulnerabilidadesToolStripMenuItem";
            vulnerabilidadesToolStripMenuItem.Size = new Size(109, 20);
            vulnerabilidadesToolStripMenuItem.Text = "Vulnerabilidades ";
            // 
            // cuentasToolStripMenuItem
            // 
            cuentasToolStripMenuItem.Name = "cuentasToolStripMenuItem";
            cuentasToolStripMenuItem.Size = new Size(65, 20);
            cuentasToolStripMenuItem.Text = "Cuentas ";
            // 
            // escalamientosToolStripMenuItem
            // 
            escalamientosToolStripMenuItem.Name = "escalamientosToolStripMenuItem";
            escalamientosToolStripMenuItem.Size = new Size(97, 20);
            escalamientosToolStripMenuItem.Text = "Escalamientos ";
            // 
            // leccionesToolStripMenuItem
            // 
            leccionesToolStripMenuItem.Name = "leccionesToolStripMenuItem";
            leccionesToolStripMenuItem.Size = new Size(74, 20);
            leccionesToolStripMenuItem.Text = "Lecciones ";
            // 
            // perfilToolStripMenuItem
            // 
            perfilToolStripMenuItem.Name = "perfilToolStripMenuItem";
            perfilToolStripMenuItem.Size = new Size(49, 20);
            perfilToolStripMenuItem.Text = "Perfil ";
            // 
            // salirToolStripMenuItem
            // 
            salirToolStripMenuItem.Name = "salirToolStripMenuItem";
            salirToolStripMenuItem.Size = new Size(41, 20);
            salirToolStripMenuItem.Text = "Salir";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(1028, 24);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 1;
            label1.Text = "label1";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 0);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(1184, 507);
            dataGridView1.TabIndex = 2;
            // 
            // FormPrincipal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 507);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Controls.Add(dataGridView1);
            MainMenuStrip = menuStrip1;
            Name = "FormPrincipal";
            Text = "FormPrincipal";
            Load += FormPrincipal_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem inicioToolStripMenuItem;
        private ToolStripMenuItem incidentesToolStripMenuItem;
        private ToolStripMenuItem alertasToolStripMenuItem;
        private ToolStripMenuItem activosToolStripMenuItem;
        private ToolStripMenuItem iocToolStripMenuItem;
        private ToolStripMenuItem evidenciasToolStripMenuItem;
        private ToolStripMenuItem contencionToolStripMenuItem;
        private ToolStripMenuItem vulnerabilidadesToolStripMenuItem;
        private ToolStripMenuItem cuentasToolStripMenuItem;
        private ToolStripMenuItem escalamientosToolStripMenuItem;
        private ToolStripMenuItem leccionesToolStripMenuItem;
        private ToolStripMenuItem perfilToolStripMenuItem;
        private ToolStripMenuItem salirToolStripMenuItem;
        private Label label1;
        private DataGridView dataGridView1;
    }
}