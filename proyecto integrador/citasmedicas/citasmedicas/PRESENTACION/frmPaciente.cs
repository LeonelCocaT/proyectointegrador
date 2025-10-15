using citasmedicas.NEGOCIOS;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace citasmedicas.PRESENTACION
{
    public partial class frmPaciente : Form
    {
        public Form1 Mdiparent { get; internal set; }

        public frmPaciente()
        {
            InitializeComponent();
        }
        private void Listar()
        {
            try
            {
                dglistado.DataSource = Npaciente.Listar();
                lbltotal.Text = "TOTAL REGISTROS: " + Convert.ToString(dglistado.Rows.Count);

            }
            catch (Exception ex)
            { 
             MessageBox.Show (ex.Message + ex.StackTrace);
            }
        }
        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            tabGeneral.SelectedIndex = 1;
            limpiar();

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
        private void formato() 
        {
            dglistado.Columns[0].Visible = false;
            dglistado.Columns[1].Visible = false;
            dglistado.Columns[2].Width = 100;
            dglistado.Columns[3].Width = 150;
            dglistado.Columns[4].Width = 150;
            dglistado.Columns[5].Width = 100;
            dglistado.Columns[6].Width = 100;
            dglistado.Columns[7].Width = 100;
            dglistado.Columns[8].Width = 100;
            


        }

        private void Buscar()
        {
            try
            {
                dglistado.DataSource = Npaciente.Buscar(txtbuscar.Text);
                this.formato();
                lbltotal.Text = "TOTAL REGISTROS: " + Convert.ToString(dglistado.Rows.Count);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }

        private void frmPaciente_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.formato();
            txtid.Visible = false;

            grupoexamen.Visible = false;

        }
       

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                String rpta = "";
                if (txtnombre.Text == string.Empty || txtapellido.Text == string.Empty)
                {
                    this.MensajeError("falta ingresar datos");
                    errorProvider1.SetError(txtnombre, "ingrese el nombre del paciente");
                    errorProvider1.SetError(txtapellido, "ingrese el apellido del paciente");
                }
                else
                {
                    DateTime fecha = dtfecha.Value;
                    rpta = Npaciente.Insertar(fecha, txtnombre.Text.Trim(), txtapellido.Text.Trim(),
                        txtdireccion.Text.Trim(), txtedad.Text.Trim(), txtPA.Text.Trim(), txttemp.Text.Trim(), txtpeso.Text.Trim());
                    if (rpta.Equals("OK"))
                    {
                        this.MensajeOK("se inserto el registro correctamente");
                        this.limpiar();
                        this.Listar();
                        tabGeneral.SelectedIndex = 0;
                    }
                    else 
                    {
                        this.MensajeError(rpta);
                        txtnombre.Clear();
                        txtnombre.Focus();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + ex.StackTrace);
            }
        }

        private void btnexamenes_Click(object sender, EventArgs e)
        {

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        private void MensajeError(String mensaje)
        {
            MessageBox.Show(mensaje, "citasmedicas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void MensajeOK(String mensaje)
        {
            MessageBox.Show(mensaje, "citasmedicas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void limpiar()
        {
            txtbuscar.Clear();
            txtid.Clear();
            txtnombre.Clear();
            txtapellido.Clear();
            txtdireccion.Clear();
            txtPA.Clear();
            txtedad.Clear();
            txtpeso.Clear();
            dtfecha.Value = DateTime.Now;
            btneliminar.Enabled = false;
            chkseleccionar.Checked = false;


        }

        private void btncancelar_Click(object sender, EventArgs e)
        {
            tabGeneral.SelectedIndex = 0;
            this.limpiar();
        }
    }
}
