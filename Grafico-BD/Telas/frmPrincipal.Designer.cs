namespace Grafico_BD
{
    partial class frmPrincipal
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
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ToolStripMenuGraficos = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuBasico = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemBD1 = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemBDV = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Grafico_BD.Properties.Resources.grafico;
            this.pictureBox1.Location = new System.Drawing.Point(-1, 63);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(615, 463);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(185, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(209, 31);
            this.label1.TabIndex = 1;
            this.label1.Text = "Gráficos no C#";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuGraficos});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(613, 24);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ToolStripMenuGraficos
            // 
            this.ToolStripMenuGraficos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuBasico,
            this.ToolStripMenuItemBD1,
            this.ToolStripMenuItemBDV});
            this.ToolStripMenuGraficos.Name = "ToolStripMenuGraficos";
            this.ToolStripMenuGraficos.Size = new System.Drawing.Size(62, 20);
            this.ToolStripMenuGraficos.Text = "Gráficos";
            // 
            // ToolStripMenuBasico
            // 
            this.ToolStripMenuBasico.Name = "ToolStripMenuBasico";
            this.ToolStripMenuBasico.Size = new System.Drawing.Size(180, 22);
            this.ToolStripMenuBasico.Text = "Básico";
            this.ToolStripMenuBasico.Click += new System.EventHandler(this.ToolStripMenuBasico_Click);
            // 
            // ToolStripMenuItemBD1
            // 
            this.ToolStripMenuItemBD1.Name = "ToolStripMenuItemBD1";
            this.ToolStripMenuItemBD1.Size = new System.Drawing.Size(180, 22);
            this.ToolStripMenuItemBD1.Text = "BD - Uma coluna";
            this.ToolStripMenuItemBD1.Click += new System.EventHandler(this.ToolStripMenuItemBD1_Click);
            // 
            // ToolStripMenuItemBDV
            // 
            this.ToolStripMenuItemBDV.Name = "ToolStripMenuItemBDV";
            this.ToolStripMenuItemBDV.Size = new System.Drawing.Size(180, 22);
            this.ToolStripMenuItemBDV.Text = "BD - Várias colunas";
            this.ToolStripMenuItemBDV.Click += new System.EventHandler(this.ToolStripMenuItemBDV_Click);
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(613, 526);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gráficos no C#";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuGraficos;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuBasico;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemBD1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemBDV;
    }
}