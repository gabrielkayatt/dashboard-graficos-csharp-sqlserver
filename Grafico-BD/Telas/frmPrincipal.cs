using Grafico_BD.Telas;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Grafico_BD
{
    public partial class frmPrincipal: Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void ToolStripMenuBasico_Click(object sender, EventArgs e)
        {
            frmGraficoBasico GB = new frmGraficoBasico();
            GB.ShowDialog();
        }

        private void ToolStripMenuItemBD1_Click(object sender, EventArgs e)
        {
            frmGraficoBD1 BD1 = new frmGraficoBD1();
            BD1.ShowDialog();
        }

        private void ToolStripMenuItemBDV_Click(object sender, EventArgs e)
        {
            frmGraficoBD2 BD2 = new frmGraficoBD2();
            BD2.ShowDialog();
        }
    }
}
