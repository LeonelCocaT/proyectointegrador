namespace citasmedicas
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.rEGISTROSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.nUEVOSPACIENTESToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.sALIRToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iNFORMESToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.iNFORMEPACIENTEToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.rEGISTROSToolStripMenuItem,
            this.iNFORMESToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // rEGISTROSToolStripMenuItem
            // 
            this.rEGISTROSToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nUEVOSPACIENTESToolStripMenuItem,
            this.toolStripSeparator1,
            this.sALIRToolStripMenuItem});
            this.rEGISTROSToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("rEGISTROSToolStripMenuItem.Image")));
            this.rEGISTROSToolStripMenuItem.Name = "rEGISTROSToolStripMenuItem";
            this.rEGISTROSToolStripMenuItem.Size = new System.Drawing.Size(93, 20);
            this.rEGISTROSToolStripMenuItem.Text = "REGISTROS";
            this.rEGISTROSToolStripMenuItem.Click += new System.EventHandler(this.rEGISTROSToolStripMenuItem_Click);
            // 
            // nUEVOSPACIENTESToolStripMenuItem
            // 
            this.nUEVOSPACIENTESToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("nUEVOSPACIENTESToolStripMenuItem.Image")));
            this.nUEVOSPACIENTESToolStripMenuItem.Name = "nUEVOSPACIENTESToolStripMenuItem";
            this.nUEVOSPACIENTESToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.nUEVOSPACIENTESToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.nUEVOSPACIENTESToolStripMenuItem.Text = "NUEVOS PACIENTES";
            this.nUEVOSPACIENTESToolStripMenuItem.Click += new System.EventHandler(this.nUEVOSPACIENTESToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(218, 6);
            // 
            // sALIRToolStripMenuItem
            // 
            this.sALIRToolStripMenuItem.Name = "sALIRToolStripMenuItem";
            this.sALIRToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.sALIRToolStripMenuItem.Size = new System.Drawing.Size(221, 22);
            this.sALIRToolStripMenuItem.Text = "SALIR";
            // 
            // iNFORMESToolStripMenuItem
            // 
            this.iNFORMESToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.iNFORMEPACIENTEToolStripMenuItem});
            this.iNFORMESToolStripMenuItem.Image = ((System.Drawing.Image)(resources.GetObject("iNFORMESToolStripMenuItem.Image")));
            this.iNFORMESToolStripMenuItem.Name = "iNFORMESToolStripMenuItem";
            this.iNFORMESToolStripMenuItem.Size = new System.Drawing.Size(92, 20);
            this.iNFORMESToolStripMenuItem.Text = "INFORMES";
            // 
            // iNFORMEPACIENTEToolStripMenuItem
            // 
            this.iNFORMEPACIENTEToolStripMenuItem.Name = "iNFORMEPACIENTEToolStripMenuItem";
            this.iNFORMEPACIENTEToolStripMenuItem.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.I)));
            this.iNFORMEPACIENTEToolStripMenuItem.Size = new System.Drawing.Size(217, 22);
            this.iNFORMEPACIENTEToolStripMenuItem.Text = "INFORME PACIENTE";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Citas medicas";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem rEGISTROSToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem nUEVOSPACIENTESToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem sALIRToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iNFORMESToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem iNFORMEPACIENTEToolStripMenuItem;
    }
}

