using citasmedicas.PRESENTACION;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace citasmedicas
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void rEGISTROSToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void nUEVOSPACIENTESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmPaciente fp = new frmPaciente();
            fp.Mdiparent = this;
            fp.Show();
        }
    }
}
