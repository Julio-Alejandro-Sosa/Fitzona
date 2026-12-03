using System;
using System.Windows.Forms;

namespace fitzona
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InicializarFormulario();
        }

        private void InicializarFormulario()
        {
            nudEdad.Minimum = 14;
            nudEdad.Maximum = 80;
            nudEdad.Value = 18;

            grpServicios.Enabled = false;
            pnlResumen.Visible = false;
        }

        private void SeleccionPlan_CheckedChanged(object sender, EventArgs e)
        {
            grpServicios.Enabled = rbBasico.Checked || rbEstandar.Checked || rbPremium.Checked;
        }

        private bool ValidarEntradas()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Debe ingresar el nombre completo del cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                MessageBox.Show("Debe ingresar el teléfono del cliente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTelefono.Focus();
                return false;
            }

            if (!rbBasico.Checked && !rbEstandar.Checked && !rbPremium.Checked)
            {
                MessageBox.Show("Seleccione un plan mensual antes de calcular.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!rbEfectivo.Checked && !rbTarjeta.Checked && !rbTransferencia.Checked)
            {
                MessageBox.Show("Seleccione una forma de pago.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            if (!ValidarEntradas()) return;

            decimal montoPlan = rbBasico.Checked ? 1200m : (rbEstandar.Checked ? 1800m : 2500m);

            decimal montoServicios = 0m;
            if (chkEntrenador.Checked) montoServicios += 1000m;
            if (chkCasillero.Checked) montoServicios += 300m;
            if (chkSpinning.Checked) montoServicios += 500m;

            decimal subtotal = montoPlan + montoServicios;
            decimal descuento = 0m;
            decimal recargo = 0m;

            if (rbEfectivo.Checked)
            {
                descuento = subtotal * 0.05m;
            }
            else if (rbTarjeta.Checked)
            {
                recargo = subtotal * 0.03m;
            }

            decimal totalFinal = subtotal - descuento + recargo;

            lblSubtotal.Text = string.Format("RD$ {0:N2}", subtotal);
            lblDescuento.Text = string.Format("RD$ {0:N2}", descuento);
            lblRecargo.Text = string.Format("RD$ {0:N2}", recargo);
            lblTotal.Text = string.Format("RD$ {0:N2}", totalFinal);

            pnlResumen.Visible = true;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtTelefono.Clear();

            RadioButton[] radios = { rbBasico, rbEstandar, rbPremium, rbEfectivo, rbTarjeta, rbTransferencia };
            foreach (RadioButton rb in radios)
            {
                rb.Checked = false;
            }

            CheckBox[] checks = { chkEntrenador, chkCasillero, chkSpinning };
            foreach (CheckBox chk in checks)
            {
                chk.Checked = false;
            }

            InicializarFormulario();
            txtNombre.Focus();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult opcion = MessageBox.Show(
                "¿Está seguro de que desea salir de la aplicación?",
                "Confirmación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (opcion == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}